using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Mobilize.Common.Contracts.Controller;
using Mobilize.Common.Controller.Interfaces;
using Mobilize.Common.Controller.Model;
using Mobilize.Common.TelemetryMonitor;
using Mobilize.Common.TelemetryMonitor.Interfaces;
using Serilog;
using Serilog.Core;
using Serilog.Events;
using Snowflake.SnowConvert.Cli.Commands;
using Snowflake.SnowConvert.Cli.Commands.AiVerification;
using Snowflake.SnowConvert.Cli.Commands.Code;
using Snowflake.SnowConvert.Cli.Commands.Connection;
using Snowflake.SnowConvert.Cli.Commands.Connection.List;
using Snowflake.SnowConvert.Cli.Commands.Connection.SetDefault;
using Snowflake.SnowConvert.Cli.Commands.Connection.Test;
using Snowflake.SnowConvert.Cli.Commands.Data;
using Snowflake.SnowConvert.Cli.Commands.Data.CloudDataMigration;
using Snowflake.SnowConvert.Cli.Commands.Data.LocalDataMigration;
using Snowflake.SnowConvert.Cli.Commands.EtlVerification;
using Snowflake.SnowConvert.Cli.Commands.Git;
using Snowflake.SnowConvert.Cli.Commands.License;
using Snowflake.SnowConvert.Cli.Commands.Project;
using Snowflake.SnowConvert.Cli.Commands.Selector;
using Snowflake.SnowConvert.Cli.Commands.State;
using Snowflake.SnowConvert.Cli.Commands.Terms;
using Snowflake.SnowConvert.Cli.Console.Writers;
using Snowflake.SnowConvert.Cli.Services.AiVerification;
using Snowflake.SnowConvert.Cli.Services.Connection;
using Snowflake.SnowConvert.Cli.Services.Connectivity;
using Snowflake.SnowConvert.Cli.Services.Reports;
using Snowflake.SnowConvert.Cli.Services.Selectors;
using Snowflake.SnowConvert.Cli.Services.TermsConditions;
using Snowflake.SnowConvert.Cli.Services.Updates;
using Snowflake.SnowConvert.Jobs;
using Snowflake.SnowConvert.Jobs.Controller.Configuration;
using Snowflake.SnowConvert.Jobs.Controller.Utils;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Storage;
using Snowflake.SnowConvert.Jobs.Orchestrators.CodeConversion.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.CodeDeployment.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.CodeExtraction.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.DataMigration.Cloud.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.DataMigration.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.DataValidation.Models;
using Snowflake.SnowConvert.Jobs.Services;
using Snowflake.SnowConvert.Jobs.Services.Credentials;
using Snowflake.SnowConvert.Jobs.Services.FileManagement;
using Snowflake.SnowConvert.Jobs.Services.Licensing;
using Snowflake.SnowConvert.Jobs.Services.Project;
using Snowflake.SnowConvert.Jobs.Services.Writers;
using Snowflake.SnowConvert.Jobs.Services.YamlReader;
using Spectre.Console;

namespace Snowflake.SnowConvert.Cli.Infrastructure.Hosting;

[ExcludeFromCodeCoverage]
public static class DependencyInjection
{
	private const string DefaultLoggerCategory = "SnowConvertCli";

	private const string ProductName = "SnowConvert-AI";

	private const string AppType = "cli";

	private const string AppTypeTag = "appType";

	private const string AppVersionTag = "appVersion";

	private const string EngineVersionTag = "engineVersion";

	private const string LogOutputTemplate = "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {SourceContext}: {Message:lj}{NewLine}{Exception}";

	public static ServiceProvider BuildServiceProvider(IIsolationController controller, StartupOptions options, LicensingConfiguration configuration, IConfiguration appConfiguration)
	{
		ServiceCollection services = new ServiceCollection();
		services.AddSingleton(appConfiguration);
		services.AddSingleton(controller);
		services.AddSingleton(options);
		services.AddTelemetryServices(options, configuration);
		services.AddSerilogLogging(options);
		services.AddApplicationCoreServices();
		services.AddVersionInfoProvider();
		services.AddCliCommands();
		services.AddSingleton<IHomeDirectoryProvider, HomeDirectoryProvider>();
		services.AddSingleton<InMemoryCredentialsManager>();
		services.AddSingleton<ITomlCredentialsManager, TomlCredentialsManager>();
		services.AddSingleton<YamlWriterService>();
		services.AddSingleton<YamlReaderService>();
		services.AddSingleton<IPlatformUtils, PlatformUtils>();
		services.AddSingleton<IObjectSelectorReader, ObjectSelectorReader>();
		services.AddSingleton<ITableSelectorResolver, TableSelectorResolver>();
		services.AddSingleton<IAiVerificationSelectorResolver, AiVerificationSelectorResolver>();
		services.AddSingleton<IAiVerificationFileService, AiVerificationFileService>();
		services.AddHttpClient();
		services.AddUpdateServices();
		services.AddSingleton<IAiVerificationJobStorageService, AiVerificationJobStorageService>();
		services.AddSingleton<AiVerificationJobStorageHelper>();
		services.AddSingleton<ILicensingService, LicensingService>();
		return services.BuildServiceProvider();
	}

	private static IServiceCollection AddCliCommands(this IServiceCollection services)
	{
		services.AddSingleton(AnsiConsole.Console);
		services.AddTransient<CommandDependencies>();
		services.AddSingleton<INetworkConnectivityChecker, NetworkConnectivityChecker>();
		services.AddTransient<IResultWriter<CodeConversionOptions, ControllerExecutionResult>, CodeConversionWriter>();
		services.AddTransient<IResultWriter<CodeDeploymentOptions, CodeDeploymentResult>, CodeDeploymentWriter>();
		services.AddTransient<IResultWriter<CodeExtractionOptions, CodeExtractionResult>, CodeExtractionWriter>();
		services.AddTransient<IResultWriter<CloudDataMigrationOptions, CloudDataMigrationState>, CloudDataMigrationWriter>();
		services.AddTransient<IResultWriter<DataValidationOptions, DataValidationResult>, LocalDataValidationWriter>();
		services.AddTransient<AiVerificationWriter>();
		services.AddTransient<IResultWriter<DataMigrationOptions, DataMigrationResult>, LocalDataMigrationWriter>();
		services.AddTransient<IResultWriter<AiVerificationStartingOptions, AiVerificationStateData>, AiVerificationWriter>();
		services.AddTransient<IDisclaimerWriter, AiVerificationWriter>();
		services.AddSingleton<ITopLevelCodeUnitsReportReader, TopLevelCodeUnitsReportReader>();
		services.AddSingleton<IAssessmentReportReader, AssessmentReportReader>();
		services.AddSingleton<IDataValidationReportReader, DataValidationReportReader>();
		services.AddSingleton<IDataValidationConfigFileReader, DataValidationConfigFileReader>();
		services.AddSingleton<IConnectionResolver, ConnectionResolver>();
		services.AddSingleton<IFileSystemService, FileSystemService>();
		services.AddSingleton<ITermsConditionsService, TermsConditionsService>();
		services.AddTransient<CodeConversionCommand>();
		services.AddTransient<AddCommand>();
		services.AddTransient<CodeDeployCommand>();
		services.AddTransient<CodeExtractionCommand>();
		services.AddTransient<AiVerificationStartCommand>();
		services.AddTransient<AiVerificationStatusCommand>();
		services.AddTransient<AiVerificationCancelCommand>();
		services.AddTransient<AiVerificationListCommand>();
		services.AddTransient<AiVerificationAcceptCommand>();
		services.AddTransient<EtlVerificationStartCommand>();
		services.AddTransient<EtlVerificationStatusCommand>();
		services.AddTransient<EtlVerificationListCommand>();
		services.AddTransient<CloudDataMigrateCommand>();
		services.AddTransient<LocalDataValidationCommand>();
		services.AddTransient<CloudDataMigrationStatusCommand>();
		services.AddTransient<ProjectInitCommand>();
		services.AddTransient<ProjectInfoCommand>();
		services.AddTransient<ProjectSetDefaultConnectionCommand>();
		services.AddTransient<AddRedshiftConnectionCommand>();
		services.AddTransient<AddSqlServerConnectionCommand>();
		services.AddTransient<SetDefaultConnectionCommand>();
		services.AddTransient<ListConnectionCommand>();
		services.AddTransient<TestConnectionCommand>();
		services.AddTransient<RedshiftCredentialsHandler>();
		services.AddTransient<SqlServerCredentialsHandler>();
		services.AddTransient<GitEnableCommand>();
		services.AddTransient<StateEnableCommand>();
		services.AddTransient<StateDisableCommand>();
		services.AddTransient<LocalDataMigrationCommand>();
		services.AddTransient<InstallLicenseCommand>();
		services.AddTransient<ObjectSelectorCommand>();
		services.AddTransient<TermsShowCommand>();
		services.AddTransient<TermsAcceptCommand>();
		return services;
	}

	private static IServiceCollection AddVersionInfoProvider(this IServiceCollection services)
	{
		services.AddSingleton<IVersionInfoProvider, VersionInfoProvider>();
		return services;
	}

	private static IServiceCollection AddSerilogLogging(this IServiceCollection services, StartupOptions options)
	{
		LogEventLevel minimumLevel = ((options.Environment == "dev") ? LogEventLevel.Debug : LogEventLevel.Information);
		string path = ProjectPathUtils.ResolveLogFilePath(options);
		string directoryName = Path.GetDirectoryName(path);
		if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
		{
			DirectoryInfo directoryInfo = Directory.CreateDirectory(directoryName);
			if (OperatingSystem.IsWindows())
			{
				directoryInfo.Attributes |= FileAttributes.Hidden;
			}
		}
		Logger logger = new LoggerConfiguration().MinimumLevel.Is(minimumLevel).Enrich.FromLogContext().WriteTo.File(path, LogEventLevel.Verbose, "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {SourceContext}: {Message:lj}{NewLine}{Exception}", null, 1073741824L, null, buffered: false, shared: false, null, RollingInterval.Infinite, rollOnFileSizeLimit: false, 31).CreateLogger();
		services.AddLogging(delegate(ILoggingBuilder loggingBuilder)
		{
			loggingBuilder.AddSerilog(logger, dispose: true);
		});
		services.AddSingleton((IServiceProvider serviceProvider) => serviceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("SnowConvertCli"));
		return services;
	}

	private static IServiceCollection AddTelemetryServices(this IServiceCollection services, StartupOptions options, LicensingConfiguration configuration)
	{
		services.AddSingleton((Func<IServiceProvider, ITelemetryClient>)((IServiceProvider p) => new TelemetryClient(options.SessionId, new TelemetryConfiguration("SnowConvert-AI", options.InstrumentationKey, configuration.TelemetryApiUrl)
		{
			IsTelemetryEnabled = options.HasPermissionToReportTelemetryData
		})));
		AppVersionInfo versionInfo = new VersionInfoProvider().GetVersionInfo();
		Dictionary<string, string> commonTags = new Dictionary<string, string>
		{
			["appType"] = "cli",
			["appVersion"] = versionInfo.AppVersion,
			["engineVersion"] = versionInfo.SqlConversionCoreVersion
		};
		services.AddTransient<ITelemetryService, TelemetryService>((IServiceProvider p) => new TelemetryService(options.SessionId, p.GetService<ITelemetryClient>(), commonTags));
		return services;
	}

	private static IServiceCollection AddUpdateServices(this IServiceCollection services)
	{
		services.AddSingleton<IApplicationUpdateService, ApplicationUpdateService>();
		services.AddSingleton<IUpdateNotificationWriter, UpdateNotificationWriter>();
		return services;
	}
}
