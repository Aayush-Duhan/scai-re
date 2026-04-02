using Microsoft.Extensions.DependencyInjection;
using Snowflake.SnowConvert.CodeUnitRegistry;
using Snowflake.SnowConvert.Databases.Core;
using Snowflake.SnowConvert.Jobs.Infrastructure;
using Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Services;
using Snowflake.SnowConvert.Jobs.Orchestrators.CodeConversion;
using Snowflake.SnowConvert.Jobs.Orchestrators.CodeDeployment;
using Snowflake.SnowConvert.Jobs.Orchestrators.CodeExtraction;
using Snowflake.SnowConvert.Jobs.Orchestrators.DataMigration;
using Snowflake.SnowConvert.Jobs.Orchestrators.DataMigration.Cloud;
using Snowflake.SnowConvert.Jobs.Orchestrators.DataValidation;
using Snowflake.SnowConvert.Jobs.Orchestrators.DataValidation.Interfaces;
using Snowflake.SnowConvert.Jobs.Orchestrators.MetadataExtraction;
using Snowflake.SnowConvert.Jobs.Orchestrators.SmaConversion;
using Snowflake.SnowConvert.Jobs.Services;
using Snowflake.SnowConvert.Jobs.Services.Configuration;
using Snowflake.SnowConvert.Jobs.Services.ConversionSettings;
using Snowflake.SnowConvert.Jobs.Services.Credentials;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Checkers;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Infrastructure;
using Snowflake.SnowConvert.Jobs.Services.Credentials.TomlManagers;
using Snowflake.SnowConvert.Jobs.Services.FileManagement;
using Snowflake.SnowConvert.Jobs.Services.Git;
using Snowflake.SnowConvert.Jobs.Services.PathValidation;
using Snowflake.SnowConvert.Jobs.Services.Project;
using Snowflake.SnowConvert.Jobs.Services.Telemetry;
using Snowflake.SnowConvert.Jobs.Services.Writers;
using Snowflake.SnowConvert.Jobs.Services.YamlReader;
using Snowflake.SnowConvert.Results.Extensions;

namespace Snowflake.SnowConvert.Jobs;

public static class DependencyInjection
{
	public static IServiceCollection AddApplicationCoreServices(this IServiceCollection services)
	{
		services.AddDatabaseOperations();
		services.AddCoreServices();
		services.AddJobServices();
		services.AddErrorsLocalization();
		return services;
	}

	private static IServiceCollection AddCoreServices(this IServiceCollection services)
	{
		services.AddSingleton<AppConfigurationService>();
		services.AddSingleton<YamlWriterService>();
		services.AddSingleton<YamlReaderService>();
		services.AddSingleton<IProjectService, ProjectService>();
		services.AddScoped<IGitOperations, GitOperations>();
		services.AddScoped<IGitService, GitService>();
		services.AddSingleton<IAiVerificationAvailabilityChecker, AiVerificationAvailabilityChecker>();
		services.AddSingleton<IHomeDirectoryProvider, HomeDirectoryProvider>();
		services.AddSingleton<TomlReaderService>();
		services.AddSingleton<TomlWriterService>();
		services.AddSingleton<SnowflakeConnectionsTomlManager>();
		services.AddSingleton<SnowflakeConfigTomlManager>();
		services.AddSingleton<SourceConnectionsProvider>();
		services.AddSingleton<SnowflakeConnectionsProvider>();
		services.AddSingleton<InMemoryCredentialsManager>();
		services.AddSingleton<ICredentialsManager, TomlCredentialsManager>();
		services.AddSingleton<CredentialsServer>();
		services.AddSingleton<ConversionSettingsService>();
		services.AddSingleton<ConversionSettingsServer>();
		services.AddSingleton<IObjectDefinitionFileManager, ObjectDefinitionFileManager>();
		services.AddSingleton<IFileSystemService, FileSystemService>();
		services.AddSingleton<FileOperationsServer>();
		services.AddSingleton<TelemetryServer>();
		services.AddSingleton<PathValidationServer>();
		services.AddCodeUnitRegistryNoOp();
		return services;
	}

	private static IServiceCollection AddJobServices(this IServiceCollection services)
	{
		services.AddSingleton(typeof(IJobManager<, >), typeof(JobManager<, >));
		services.AddSingleton<ICodeExtractionOrchestrator, CodeExtractionOrchestrator>();
		services.AddSingleton<CodeExtractionServer>();
		services.AddSingleton<IMetadataExtractionOrchestrator, MetadataExtractionOrchestrator>();
		services.AddSingleton<MetadataExtractionServer>();
		services.AddSingleton<ICodeConversionOrchestrator, CodeConversionOrchestrator>();
		services.AddSingleton<CodeConversionServer>();
		services.AddSingleton<ICodeDeploymentOrchestrator, CodeDeploymentOrchestrator>();
		services.AddSingleton<CodeDeploymentServer>();
		services.AddSingleton<IDataMigrationOrchestrator, DataMigrationOrchestrator>();
		services.AddSingleton<DataMigrationServer>();
		services.AddSingleton<CloudDataMigrationOrchestrator>();
		services.AddSingleton<IDataValidationEnvironmentManager, DataValidationEnvironmentManager>();
		services.AddSingleton<DataValidationConfigWriter>();
		services.AddSingleton<DataValidationArgumentsBuilder>();
		services.AddSingleton<IDataValidationOrchestrator, DataValidationOrchestrator>();
		services.AddSingleton<DataValidationServer>();
		services.AddSingleton<ISnowflakeQueryExecutor, SnowflakeQueryExecutor>();
		services.AddSingleton<IAiVerificationOrchestrator, AiVerificationOrchestrator>();
		services.AddSingleton<AiVerificationServer>();
		services.AddSingleton<ISmaConversionOrchestrator, SmaConversionOrchestrator>();
		services.AddSingleton<SmaConversionServer>();
		return services;
	}
}
