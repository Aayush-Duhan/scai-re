using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Mobilize.Common.Contracts.Licensing;
using Mobilize.Common.TelemetryMonitor.Interfaces;
using Snowflake.SnowConvert.Cli.Console.Formatting;
using Snowflake.SnowConvert.Cli.Services.Connection;
using Snowflake.SnowConvert.Cli.Services.Connectivity;
using Snowflake.SnowConvert.Cli.Services.TermsConditions;
using Snowflake.SnowConvert.Jobs.Controller.Configuration;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;
using Snowflake.SnowConvert.Jobs.Services.Licensing;
using Snowflake.SnowConvert.Jobs.Services.Project;
using Snowflake.SnowConvert.Jobs.Services.Project.Models;
using Snowflake.SnowConvert.Results;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands;

public abstract class CommandBase<TSettings> : AsyncCommand<TSettings> where TSettings : CommandSettings
{
	protected readonly IAnsiConsole Console;

	protected readonly ILogger Logger;

	protected readonly ITelemetryService TelemetryService;

	protected readonly IProjectService ProjectService;

	protected readonly INetworkConnectivityChecker NetworkConnectivityChecker;

	protected readonly IConnectionResolver ConnectionResolver;

	protected readonly ILicensingService LicensingService;

	protected readonly ITermsConditionsService TermsConditionsService;

	protected readonly StartupOptions StartupOptions;

	private string? _resolvedSnowflakeConnectionId;

	private bool _useExplicitSnowflakeConnection;

	private bool _connectionResolutionCompleted;

	private BaseSnowflakeCredentials? _resolvedSnowflakeCredentials;

	protected abstract string CommandName { get; }

	protected virtual bool RequiresProject => true;

	protected virtual bool ShouldUseStrictParsing => true;

	protected virtual bool SupportsOfflineMode => false;

	protected virtual bool RequiresSnowflakeAuthentication => true;

	protected virtual bool RequiresTermsAcceptance => true;

	protected string? ProjectRoot { get; private set; }

	protected ProjectMetadata? ProjectMetadata { get; private set; }

	protected string ResolvedSnowflakeConnectionId
	{
		get
		{
			if (!_connectionResolutionCompleted)
			{
				throw new InvalidOperationException("ResolvedSnowflakeConnectionId accessed before ResolveSnowflakeConnectionAsync was called in " + GetType().Name + ". Ensure RequiresSnowflakeAuthentication is true or call ResolveSnowflakeConnectionAsync manually.");
			}
			return _resolvedSnowflakeConnectionId;
		}
	}

	protected BaseSnowflakeCredentials? ResolvedSnowflakeCredentials
	{
		get
		{
			if (!_connectionResolutionCompleted)
			{
				throw new InvalidOperationException("ResolvedSnowflakeCredentials accessed before ResolveSnowflakeConnectionAsync was called in " + GetType().Name + ". Ensure RequiresSnowflakeAuthentication is true or call ResolveSnowflakeConnectionAsync manually.");
			}
			return _resolvedSnowflakeCredentials;
		}
	}

	protected bool UseExplicitSnowflakeConnection
	{
		get
		{
			if (!_connectionResolutionCompleted)
			{
				throw new InvalidOperationException("UseExplicitSnowflakeConnection accessed before ResolveSnowflakeConnectionAsync was called in " + GetType().Name + ". Ensure RequiresSnowflakeAuthentication is true or call ResolveSnowflakeConnectionAsync manually.");
			}
			return _useExplicitSnowflakeConnection;
		}
	}

	protected CommandBase(CommandDependencies dependencies)
	{
		Console = dependencies.Console;
		string categoryName = GetType().FullName ?? GetType().Name;
		Logger = dependencies.LoggerFactory.CreateLogger(categoryName);
		TelemetryService = dependencies.TelemetryService;
		ProjectService = dependencies.ProjectService;
		NetworkConnectivityChecker = dependencies.NetworkConnectivityChecker;
		ConnectionResolver = dependencies.ConnectionResolver;
		LicensingService = dependencies.LicensingService;
		TermsConditionsService = dependencies.TermsConditionsService;
		StartupOptions = dependencies.StartupOptions;
	}

	protected void DisplayLogFileLocation()
	{
		Console.Spacing();
		string text = ProjectPathUtils.ResolveLogFilePath(StartupOptions);
		Console.DimLine("Log file created at: \n\"" + text + "\"");
		Console.Spacing();
	}

	protected void CleanupLogsAndDisplayLogFileLocation()
	{
		ProjectService.CleanOldLogs();
		DisplayLogFileLocation();
	}

	protected bool ValidateNoUnknownArguments(CommandContext context)
	{
		if (!ShouldUseStrictParsing)
		{
			return true;
		}
		IRemainingArguments remaining = context.Remaining;
		if (remaining.Raw.Count == 0 && remaining.Parsed.Count == 0)
		{
			return true;
		}
		IEnumerable<string> values = remaining.Parsed.Select(delegate(IGrouping<string, string> group)
		{
			List<string> list = group.ToList();
			return (list.Count <= 0) ? group.Key : (group.Key + " " + string.Join(" ", list));
		}).Concat(remaining.Raw);
		DisplayAndLogError(Result.CreateError("INT0003", ("options", string.Join(", ", values))), "Unknown options");
		return false;
	}

	protected virtual bool HandleOfflineMode()
	{
		Console.MarkupLine(ConsoleFormatters.BoldColored("Network connection could not be established", AnsiColor.Yellow));
		Console.MarkupLine(ConsoleFormatters.Bold("Attempting to use offline mode"));
		Result<ILicenseModel> activeLicense = LicensingService.GetActiveLicense();
		if (!activeLicense.Ok || activeLicense.Data == null)
		{
			DisplayAndLogError(activeLicense.Error);
			return false;
		}
		Logger.LogInformation("Active license found: {License}", activeLicense.Data?.ToString());
		Console.Success("Using offline license " + activeLicense.Data?.GUID);
		Console.Spacing();
		Console.DisplayLicenseInformation(activeLicense.Data);
		return true;
	}

	protected bool ValidateProjectIfRequired()
	{
		if (!RequiresProject)
		{
			return true;
		}
		ProjectRoot = ProjectService.FindProjectRoot();
		if (ProjectRoot == null)
		{
			DisplayAndLogError(Result.CreateError("PRJ0003"), "Project validation");
			return false;
		}
		Result<ProjectMetadata> result = ProjectService.LoadProjectMetadata(ProjectRoot);
		if (!result.Ok)
		{
			DisplayAndLogError(result.Error, "Project validation");
			return false;
		}
		ProjectMetadata = result.Data;
		return true;
	}

	protected virtual async Task<bool> ResolveSnowflakeConnectionAsync(TSettings settings)
	{
		string explicitConnectionName = GetConnectionNameFromSettings(settings);
		Result<SnowflakeConnectionInfo> result = await ConnectionResolver.ResolveAndTestSnowflakeConnectionAsync(settings, ProjectMetadata);
		if (!result.Ok)
		{
			DisplayAndLogError(result.Error, "Connection authentication failed");
			return false;
		}
		_resolvedSnowflakeConnectionId = result.Data.CredentialsId;
		_useExplicitSnowflakeConnection = !string.IsNullOrEmpty(explicitConnectionName);
		_connectionResolutionCompleted = true;
		SetSnowflakeAccountTelemetry(result.Data.AccountId, result.Data.Username);
		return true;
	}

	protected static string? GetConnectionNameFromSettings(TSettings settings)
	{
		if (!(settings is ISnowflakeConnectionSettings snowflakeConnectionSettings) || string.IsNullOrEmpty(snowflakeConnectionSettings.Connection))
		{
			if (settings is ITargetConnectionSettings targetConnectionSettings && !string.IsNullOrEmpty(targetConnectionSettings.TargetConnection))
			{
				return targetConnectionSettings.TargetConnection;
			}
			return null;
		}
		return snowflakeConnectionSettings.Connection;
	}

	protected void SetResolvedSnowflakeConnection(string credentialsId, bool useExplicitSnowflakeConnection, BaseSnowflakeCredentials credentials)
	{
		_resolvedSnowflakeConnectionId = credentialsId;
		_useExplicitSnowflakeConnection = useExplicitSnowflakeConnection;
		_connectionResolutionCompleted = true;
		_resolvedSnowflakeCredentials = credentials;
		SetSnowflakeAccountTelemetry(credentials.Account, credentials.Username);
	}

	protected void SetSnowflakeAccountTelemetry(string? accountId, string? username)
	{
		if (!string.IsNullOrEmpty(accountId))
		{
			TelemetryService.CommonTags["snowflakeAccountId"] = accountId;
		}
		if (!string.IsNullOrEmpty(username))
		{
			TelemetryService.CommonTags["snowflakeUser"] = username;
		}
	}

	protected bool HandleResult(Result result, string? context = null)
	{
		if (result.Ok)
		{
			return true;
		}
		DisplayAndLogError(result.Error, context);
		return false;
	}

	protected T? HandleResult<T>(Result<T> result, string? context = null) where T : class
	{
		if (result.Ok)
		{
			return result.Data;
		}
		DisplayAndLogError(result.Error, context);
		return null;
	}

	protected void DisplayAndLogError(Error error, string? context = null)
	{
		Logger.LogError(error);
		Console.ErrorPanel(error, context);
	}

	protected void DisplayAndLogError(string message, string? context = null)
	{
		Logger.LogError("{Context}: {Message}", context ?? CommandName, message);
		Console.ErrorPanel(message, context);
	}

	protected void DisplayAndLogError(Exception ex, string? context = null)
	{
		Logger.LogError(ex, "{Context}: {Message}", context ?? CommandName, ex.Message);
		Console.ErrorPanel(ex.Message, context);
	}

	protected bool ValidateTermsAndConditionsIfRequired()
	{
		if (!RequiresTermsAcceptance)
		{
			return true;
		}
		if (TermsConditionsService.IsAccepted())
		{
			return true;
		}
		Logger.LogWarning("Terms and conditions not accepted, command execution blocked");
		DisplayAndLogError(Result.CreateError("TRM0001"), "Terms and conditions");
		return false;
	}
}
