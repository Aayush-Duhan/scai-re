using Microsoft.Extensions.Logging;
using Mobilize.Common.TelemetryMonitor.Interfaces;
using Snowflake.SnowConvert.Cli.Services.Connection;
using Snowflake.SnowConvert.Cli.Services.Connectivity;
using Snowflake.SnowConvert.Cli.Services.TermsConditions;
using Snowflake.SnowConvert.Jobs.Controller.Configuration;
using Snowflake.SnowConvert.Jobs.Infrastructure;
using Snowflake.SnowConvert.Jobs.Services.Credentials;
using Snowflake.SnowConvert.Jobs.Services.Licensing;
using Snowflake.SnowConvert.Jobs.Services.Project;
using Spectre.Console;

namespace Snowflake.SnowConvert.Cli.Commands;

public sealed class CommandDependencies
{
	public IAnsiConsole Console { get; }

	public ILoggerFactory LoggerFactory { get; }

	public ITelemetryService TelemetryService { get; }

	public IProjectService ProjectService { get; }

	public IGitService GitService { get; }

	public INetworkConnectivityChecker NetworkConnectivityChecker { get; }

	public IConnectionResolver ConnectionResolver { get; }

	public ILicensingService LicensingService { get; }

	public ITomlCredentialsManager CredentialsManager { get; }

	public ITermsConditionsService TermsConditionsService { get; }

	public StartupOptions StartupOptions { get; }

	public CommandDependencies(IAnsiConsole console, ILoggerFactory loggerFactory, ITelemetryService telemetryService, IProjectService projectService, IGitService gitService, INetworkConnectivityChecker networkConnectivityChecker, IConnectionResolver connectionResolver, ILicensingService licensingService, ITomlCredentialsManager credentialsManager, ITermsConditionsService termsConditionsService, StartupOptions startupOptions)
	{
		Console = console;
		LoggerFactory = loggerFactory;
		TelemetryService = telemetryService;
		ProjectService = projectService;
		GitService = gitService;
		NetworkConnectivityChecker = networkConnectivityChecker;
		ConnectionResolver = connectionResolver;
		LicensingService = licensingService;
		CredentialsManager = credentialsManager;
		TermsConditionsService = termsConditionsService;
		StartupOptions = startupOptions;
	}
}
