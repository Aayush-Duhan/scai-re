using System;
using System.IO;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Cli.Services.TermsConditions.Models;
using Snowflake.SnowConvert.Cli.Services.Updates;
using Snowflake.SnowConvert.Jobs.Services;
using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Cli.Services.TermsConditions;

public class TermsConditionsService : ITermsConditionsService
{
	private const string CliFileName = "license-agreement.json";

	private const string UiAppName = "snowconvert-ai";

	private const string ScaiConfigDir = ".scai";

	private const string AcceptTermsEnvVar = "SCAI_ACCEPT_TERMS";

	private const string SourceEnvironmentVariable = "environment variable";

	private const string SourceUiStorage = "UI storage";

	private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
	{
		WriteIndented = true,
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase
	};

	private readonly ILogger _logger;

	private readonly IHomeDirectoryProvider _homeDirectoryProvider;

	private readonly IPlatformUtils _platformUtils;

	public TermsConditionsService(ILogger<TermsConditionsService> logger, IHomeDirectoryProvider homeDirectoryProvider, IPlatformUtils platformUtils)
	{
		_logger = logger;
		_homeDirectoryProvider = homeDirectoryProvider;
		_platformUtils = platformUtils;
	}

	public bool IsAccepted()
	{
		if (IsAcceptedViaEnvironmentVariable())
		{
			_logger.LogDebug("Terms and conditions accepted via {EnvVar} environment variable, syncing to CLI storage", "SCAI_ACCEPT_TERMS");
			SyncAcceptanceToCli("environment variable");
			return true;
		}
		if (IsValidAcceptance(ReadStatusFromFile(GetUiFilePath())))
		{
			_logger.LogDebug("Terms and conditions accepted (UI storage), syncing to CLI storage");
			SyncAcceptanceToCli("UI storage");
			return true;
		}
		if (IsValidAcceptance(ReadStatusFromFile(GetCliFilePath())))
		{
			_logger.LogDebug("Terms and conditions accepted (CLI storage)");
			return true;
		}
		return false;
	}

	private void SyncAcceptanceToCli(string source)
	{
		Result result = RecordAcceptance();
		if (!result.Ok)
		{
			_logger.LogWarning("Failed to sync terms acceptance from {Source} to CLI storage. Terms are still considered accepted from {Source}, but may need to be re-accepted if {Source} is no longer available. Error: {ErrorCode} - {ErrorMessage}", source, source, source, result.Error?.Code, result.Error?.Message);
		}
	}

	private static bool IsAcceptedViaEnvironmentVariable()
	{
		string environmentVariable = Environment.GetEnvironmentVariable("SCAI_ACCEPT_TERMS");
		if (string.IsNullOrEmpty(environmentVariable))
		{
			return false;
		}
		string a = environmentVariable.Trim('"', '\'');
		if (!string.Equals(a, "true", StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(a, "1", StringComparison.Ordinal);
		}
		return true;
	}

	public Result RecordAcceptance()
	{
		try
		{
			string cliFilePath = GetCliFilePath();
			string directoryName = Path.GetDirectoryName(cliFilePath);
			if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
			{
				DirectoryInfo directoryInfo = Directory.CreateDirectory(directoryName);
				if (_platformUtils.IsWindows())
				{
					directoryInfo.Attributes |= FileAttributes.Hidden;
				}
			}
			string contents = JsonSerializer.Serialize(new LicenseAgreementFile
			{
				Status = new LicenseAgreementStatus
				{
					Accepted = true,
					Version = "3.0.0"
				}
			}, JsonOptions);
			File.WriteAllText(cliFilePath, contents);
			_logger.LogDebug("Terms and conditions acceptance recorded");
			return Result.Success();
		}
		catch (UnauthorizedAccessException exception)
		{
			_logger.LogError(exception, "Access denied when recording terms and conditions acceptance");
			return Result.Failure(ScErrors.Terms.RecordingFailed("Access denied"));
		}
		catch (IOException ex)
		{
			_logger.LogError(ex, "IO error when recording terms and conditions acceptance");
			return Result.Failure(ScErrors.Terms.RecordingFailed(ex.Message));
		}
		catch (Exception ex2)
		{
			_logger.LogError(ex2, "Unexpected error when recording terms and conditions acceptance");
			return Result.Failure(ScErrors.Terms.RecordingFailed(ex2.Message));
		}
	}

	public string GetTermsContent()
	{
		return TermsConditionsContent.GetText();
	}

	private static bool IsValidAcceptance(LicenseAgreementStatus? status)
	{
		if (status != null && status.Accepted)
		{
			return status.Version == "3.0.0";
		}
		return false;
	}

	private string GetCliFilePath()
	{
		return Path.Combine(_homeDirectoryProvider.ResolveHomeDirectory() ?? Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".scai", "license-agreement.json");
	}

	private string GetUiFilePath()
	{
		string text = _homeDirectoryProvider.ResolveHomeDirectory() ?? Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
		if (_platformUtils.IsMacOS())
		{
			_003C_003Ey__InlineArray5<string> buffer = default(_003C_003Ey__InlineArray5<string>);
			global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<_003C_003Ey__InlineArray5<string>, string>(ref buffer, 0) = text;
			global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<_003C_003Ey__InlineArray5<string>, string>(ref buffer, 1) = "Library";
			global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<_003C_003Ey__InlineArray5<string>, string>(ref buffer, 2) = "Application Support";
			global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<_003C_003Ey__InlineArray5<string>, string>(ref buffer, 3) = "snowconvert-ai";
			global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<_003C_003Ey__InlineArray5<string>, string>(ref buffer, 4) = "license-agreement.json";
			return Path.Combine(global::_003CPrivateImplementationDetails_003E.InlineArrayAsReadOnlySpan<_003C_003Ey__InlineArray5<string>, string>(in buffer, 5));
		}
		if (_platformUtils.IsWindows())
		{
			return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "snowconvert-ai", "license-agreement.json");
		}
		return Path.Combine(text, ".config", "snowconvert-ai", "license-agreement.json");
	}

	private LicenseAgreementStatus? ReadStatusFromFile(string filePath)
	{
		if (!File.Exists(filePath))
		{
			return null;
		}
		try
		{
			return JsonSerializer.Deserialize<LicenseAgreementFile>(File.ReadAllText(filePath), JsonOptions)?.Status;
		}
		catch (JsonException exception)
		{
			_logger.LogDebug(exception, "Failed to parse license agreement JSON");
		}
		catch (IOException exception2)
		{
			_logger.LogDebug(exception2, "Failed to read license agreement file");
		}
		catch (UnauthorizedAccessException exception3)
		{
			_logger.LogDebug(exception3, "Access denied reading license agreement file");
		}
		return null;
	}
}
