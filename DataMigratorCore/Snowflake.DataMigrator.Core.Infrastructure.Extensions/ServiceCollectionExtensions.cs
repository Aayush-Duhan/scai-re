using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Mobilize.Common.TelemetryMonitor.Interfaces;
using Serilog;
using Serilog.Events;
using Snowflake.DataMigrator.Core.Analyzers;
using Snowflake.DataMigrator.Core.CompatibilityChecking.Interfaces;
using Snowflake.DataMigrator.Core.CompatibilityChecking.Redshift;
using Snowflake.DataMigrator.Core.CompatibilityChecking.Redshift.Checks.DataTypes;
using Snowflake.DataMigrator.Core.Connectors;
using Snowflake.DataMigrator.Core.Connectors.ConnectionStringBuilders;
using Snowflake.DataMigrator.Core.CopyIntoService;
using Snowflake.DataMigrator.Core.DataTypeMappers;
using Snowflake.DataMigrator.Core.DataWriters;
using Snowflake.DataMigrator.Core.DbExecutors;
using Snowflake.DataMigrator.Core.Extraction;
using Snowflake.DataMigrator.Core.Extraction.Redshift;
using Snowflake.DataMigrator.Core.Extraction.SqlServer;
using Snowflake.DataMigrator.Core.FileTransferServices;
using Snowflake.DataMigrator.Core.Infrastructure.Configuration;
using Snowflake.DataMigrator.Core.Infrastructure.FileSystem;
using Snowflake.DataMigrator.Core.Infrastructure.Telemetry;
using Snowflake.DataMigrator.Core.Migrators;
using Snowflake.DataMigrator.Core.PreMigration;
using Snowflake.DataMigrator.Core.PreMigration.Snowflake;
using Snowflake.DataMigrator.Core.PreMigration.SqlServer;

namespace Snowflake.DataMigrator.Core.Infrastructure.Extensions;

[ExcludeFromCodeCoverage]
public static class ServiceCollectionExtensions
{
	public static IServiceCollection AddPlatformSpecificServices(this IServiceCollection services, MigrationSettings settings)
	{
		string platform = settings.Platform;
		if (!(platform == "sqlserver"))
		{
			if (platform == "redshift")
			{
				return services.AddRedshiftServices(settings);
			}
			throw new NotSupportedException("The platform '" + settings.Platform + "' is not supported.");
		}
		return services.AddSqlServerServices(settings);
	}

	public static IServiceCollection AddLoggingConfiguration(this IServiceCollection services)
	{
		using ServiceProvider provider = services.BuildServiceProvider();
		IFileSystemService requiredService = provider.GetRequiredService<IFileSystemService>();
		string loggerPath = provider.GetRequiredService<IMigrationConfigurationProvider>().GetLoggerPath();
		requiredService.CreateDirectory(loggerPath);
		string text = DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");
		string path = Path.Combine(loggerPath, "migration-" + text + ".log");
		Log.Logger = new LoggerConfiguration().MinimumLevel.Information().Enrich.FromLogContext().WriteTo.File(path, LogEventLevel.Verbose, "[{Timestamp:yyyy-MM-dd HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}", null, 1073741824L, null, buffered: false, shared: true, null, RollingInterval.Infinite, rollOnFileSizeLimit: false, 31).CreateLogger();
		services.AddLogging(delegate(ILoggingBuilder loggingBuilder)
		{
			loggingBuilder.ClearProviders();
			loggingBuilder.AddSerilog(null, dispose: true);
		});
		return services;
	}

	private static IServiceCollection AddSqlServerServices(this IServiceCollection services, MigrationSettings settings)
	{
		services.AddKeyedSingleton((object?)"sqlserver", (IConnectionStringBuilder)new SqlServerConnectionStringBuilder(settings.SourceConnectionString));
		services.AddKeyedSingleton<IDbConnector, SqlServerDbConnector>("sqlserver");
		services.AddKeyedSingleton((object?)"sqlserver", (IDbExecutionConfiguration)new DbExecutionConfiguration());
		services.AddKeyedSingleton<IDbExecutor, SqlServerDbExecutor>("sqlserver", (IServiceProvider provider, object? _) => new SqlServerDbExecutor(provider.GetKeyedService<IDbConnector>("sqlserver"), provider.GetRequiredService<ILogger<SqlServerDbExecutor>>(), provider.GetKeyedService<IDbExecutionConfiguration>("sqlserver")));
		services.AddKeyedSingleton<IDbStreamExecutor, SqlServerDbExecutor>("sqlserver", (IServiceProvider provider, object? _) => new SqlServerDbExecutor(provider.GetKeyedService<IDbConnector>("sqlserver"), provider.GetRequiredService<ILogger<SqlServerDbExecutor>>(), provider.GetKeyedService<IDbExecutionConfiguration>("sqlserver")));
		services.AddTransient<IDataTypeMapper, SqlServerToParquetTypeMapper>();
		services.AddSingleton<ICompatibilityHelper, SqlServerCompatibilityHelper>((IServiceProvider provider) => new SqlServerCompatibilityHelper(provider.GetKeyedService<IDbExecutor>("sqlserver"), provider.GetRequiredService<ILogger<SqlServerCompatibilityHelper>>()));
		services.AddKeyedTransient<IQueryBuilder, SqlServerQueryBuilder>("sqlserver");
		services.AddSingleton<ITableAnalyzer, SqlServerTableAnalyzer>();
		services.AddTransient<IColumnCastingProvider, SqlServerColumnCastingProvider>();
		services.AddSqlServerPreMigrationHandlers();
		services.AddTransient<IPreMigrationService, PreMigrationService>();
		services.AddTransient<IFileTransferService, SnowflakeStageFileTransferService>();
		services.AddSqlServerExtractionStrategies();
		services.AddSingleton<IDataFileWriter, SqlServerParquetDataFileWriter>();
		services.AddTransient<IParquetFileSystemService, ParquetFileSystemService>();
		services.AddSingleton<IExtractionService, SqlServerExtractionService>();
		services.AddTransient<ICopyIntoService, SqlServerCopyIntoService>();
		services.AddSingleton<ISourceMigrator, SqlServerMigrator>();
		return services;
	}

	private static IServiceCollection AddSqlServerPreMigrationHandlers(this IServiceCollection services)
	{
		services.AddTransient<IPreMigrationHandler, EnvironmentSetupHandler>();
		services.AddTransient<IPreMigrationHandler, SnowflakeConnectivityValidator>();
		services.AddTransient<IPreMigrationHandler, SnowflakeTablesValidator>();
		services.AddTransient<IPreMigrationHandler, SnowflakeStageValidator>();
		services.AddTransient<IPreMigrationHandler, SqlServerPermissionsValidator>();
		services.AddTransient<IPreMigrationHandler, SqlServerTablesValidator>();
		services.AddTransient<IPreMigrationHandler, AnalyzeTablesHandler>();
		return services;
	}

	private static IServiceCollection AddSqlServerExtractionStrategies(this IServiceCollection services)
	{
		services.AddTransient<IExtractionStrategy, SqlServerStreamingExtraction>();
		return services;
	}

	private static IServiceCollection AddRedshiftServices(this IServiceCollection services, MigrationSettings settings)
	{
		services.AddKeyedSingleton((object?)"redshift", (IConnectionStringBuilder)new RedshiftConnectionStringBuilder(settings.SourceConnectionString));
		services.AddKeyedSingleton<IDbConnector, RedshiftDbConnector>("redshift");
		services.AddKeyedSingleton((object?)"redshift", (IDbExecutionConfiguration)new DbExecutionConfiguration());
		services.AddKeyedSingleton<IDbExecutor, RedshiftDbExecutor>("redshift");
		services.AddSingleton<ITableAnalyzer, RedshiftTableAnalyzer>();
		services.AddRedshiftPreMigration();
		services.AddKeyedTransient<IColumnCastingProvider, RedshiftLoadColumnCastingProvider>("LOAD");
		services.AddKeyedTransient<IColumnCastingProvider, RedshiftUnloadColumnCastingProvider>("UNLOAD");
		services.AddRedshiftTableExtraction();
		services.AddTransient<ICopyIntoService, RedshiftCopyIntoService>();
		services.AddSingleton<ISourceMigrator, RedshiftMigrator>();
		return services;
	}

	public static IServiceCollection AddRedshiftPreMigration(this IServiceCollection services)
	{
		services.AddRedshiftCompatibilityChecking();
		services.AddTransient<IPreMigrationHandler, SnowflakeConnectivityValidator>();
		services.AddTransient<IPreMigrationHandler, SnowflakeTablesValidator>();
		services.AddTransient<IPreMigrationHandler, SnowflakeStageValidator>();
		services.AddTransient<IPreMigrationHandler, AnalyzeTablesHandler>();
		services.AddTransient<IPreMigrationService, PreMigrationService>();
		return services;
	}

	public static IServiceCollection AddRedshiftCompatibilityChecking(this IServiceCollection services)
	{
		services.AddKeyedSingleton<ICheck, RsGeometryDataTypeCheck>("redshift", delegate(IServiceProvider provider, object? _)
		{
			ILoggerFactory requiredService = provider.GetRequiredService<ILoggerFactory>();
			return new RsGeometryDataTypeCheck(provider.GetKeyedService<IDbExecutor>("redshift"), requiredService.CreateLogger<RsGeometryDataTypeCheck>());
		});
		services.AddSingleton<ICompatibilityChecker, RedshiftCompatibilityChecker>();
		return services;
	}

	private static IServiceCollection AddRedshiftTableExtraction(this IServiceCollection services)
	{
		services.AddTransient<IExtractionStrategy, RedshiftDefaultExtraction>();
		services.AddSingleton<IExtractionService, RedshiftExtractionService>();
		return services;
	}

	public static IServiceCollection AddTelemetryServices(this IServiceCollection services, ITelemetryService telemetryService)
	{
		services.AddSingleton(telemetryService);
		services.AddSingleton((Func<IServiceProvider, IDataMigrationTelemetryService>)((IServiceProvider provider) => new MigrationTelemetryService(provider.GetRequiredService<ITelemetryService>())));
		return services;
	}
}
