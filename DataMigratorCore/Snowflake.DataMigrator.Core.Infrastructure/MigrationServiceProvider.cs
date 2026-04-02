using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Mobilize.Common.TelemetryMonitor.Interfaces;
using Snowflake.DataMigrator.Core.Connectors;
using Snowflake.DataMigrator.Core.Connectors.ConnectionStringBuilders;
using Snowflake.DataMigrator.Core.DbExecutors;
using Snowflake.DataMigrator.Core.Infrastructure.Configuration;
using Snowflake.DataMigrator.Core.Infrastructure.Dtos;
using Snowflake.DataMigrator.Core.Infrastructure.Extensions;
using Snowflake.DataMigrator.Core.Infrastructure.FileSystem;
using Snowflake.DataMigrator.Core.Infrastructure.IO;
using Snowflake.DataMigrator.Core.Infrastructure.Progress;
using Snowflake.DataMigrator.Core.Infrastructure.Telemetry;

namespace Snowflake.DataMigrator.Core.Infrastructure;

[ExcludeFromCodeCoverage]
public static class MigrationServiceProvider
{
	public static ServiceProvider ConfigureServices(MigrationSettings settings, IProgressReporter<PreMigrationTaskProgressDto>? preMigrationProgressReporter, IProgressReporter<TableDataMigrationProgressDto>? migrationProgressReporter, ITelemetryService? telemetryService)
	{
		ServiceCollection services = new ServiceCollection();
		services.AddSingleton<IOperatingSystemService, OperatingSystemService>();
		services.AddTransient<IFileSystemService, FileSystemService>();
		services.AddSingleton<IMigrationConfigurationProvider, MigrationConfigurationProvider>();
		services.AddLoggingConfiguration();
		services.AddSingleton(settings);
		services.AddSingleton<TimeoutConfiguration>();
		((IServiceCollection)services).AddKeyedSingleton((object?)"snowflake", (IConnectionStringBuilder)new SnowflakeConnectionStringBuilder(settings.SnowflakeSettings.ConnectionString));
		((IServiceCollection)services).AddKeyedSingleton((object?)"snowflake", (Func<IServiceProvider, object?, IDbExecutionConfiguration>)((IServiceProvider provider, object? _) => new DbExecutionConfiguration(provider.GetService<TimeoutConfiguration>().DefaultSnowflakeTimeoutSeconds, enableMultiStatementCount: true)));
		services.AddKeyedSingleton<IDbConnector, SnowflakeDbConnector>("snowflake", (IServiceProvider provider, object? _) => new SnowflakeDbConnector(provider.GetKeyedService<IConnectionStringBuilder>("snowflake"), provider.GetKeyedService<IDbExecutionConfiguration>("snowflake")));
		services.AddKeyedSingleton<IDbExecutor, SnowflakeDbExecutor>("snowflake", (IServiceProvider provider, object? _) => new SnowflakeDbExecutor(provider.GetKeyedService<IDbConnector>("snowflake"), provider.GetRequiredService<ILogger<SnowflakeDbExecutor>>(), provider.GetKeyedService<IDbExecutionConfiguration>("snowflake")));
		services.AddSingleton<IStandardInputOutputService, StandardInputOutputService>();
		services.AddSingleton((IServiceProvider provider) => migrationProgressReporter ?? new TableDataMigrationProgressReporter(provider.GetRequiredService<IStandardInputOutputService>()));
		services.AddSingleton((IServiceProvider provider) => preMigrationProgressReporter ?? new PreMigrationTasksProgressReporter(provider.GetRequiredService<IStandardInputOutputService>()));
		services.AddTelemetryServices(telemetryService ?? new NullTelemetryClient());
		services.AddPlatformSpecificServices(settings);
		services.AddSingleton<IMigrationOrchestrator, MigrationOrchestrator>();
		return services.BuildServiceProvider();
	}
}
