using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Databases.Abstractions.Operations;
using Snowflake.SnowConvert.Databases.Abstractions.Queries;
using Snowflake.SnowConvert.Databases.Core.Operations;
using Snowflake.SnowConvert.Databases.Factory;
using Snowflake.SnowConvert.Databases.Redshift.Operations;
using Snowflake.SnowConvert.Databases.Redshift.Queries;
using Snowflake.SnowConvert.Databases.Snowflake.Operations;
using Snowflake.SnowConvert.Databases.Snowflake.Queries;
using Snowflake.SnowConvert.Databases.SqlServer.Operations;
using Snowflake.SnowConvert.Databases.SqlServer.Queries;

namespace Snowflake.SnowConvert.Databases.Core;

public static class ServiceRegistration
{
	public static IServiceCollection AddDatabaseOperations(this IServiceCollection serviceCollection)
	{
		serviceCollection.AddKeyedSingleton((object?)DbType.SqlServer, (Func<IServiceProvider, object?, IQueryProvider>)((IServiceProvider _, object _) => new SqlServerQueryProvider()));
		serviceCollection.AddKeyedSingleton((object?)DbType.Redshift, (Func<IServiceProvider, object?, IQueryProvider>)((IServiceProvider _, object _) => new RedshiftQueryProvider()));
		serviceCollection.AddKeyedSingleton((object?)DbType.Snowflake, (Func<IServiceProvider, object?, IQueryProvider>)((IServiceProvider _, object _) => new SnowflakeQueryProvider()));
		serviceCollection.AddKeyedSingleton((object?)DbType.SqlServer, (Func<IServiceProvider, object?, IExecutorProvider>)((IServiceProvider sp, object _) => new ExecutorProvider(DbType.SqlServer, sp.GetRequiredService<ILoggerFactory>())));
		serviceCollection.AddKeyedSingleton((object?)DbType.Redshift, (Func<IServiceProvider, object?, IExecutorProvider>)((IServiceProvider sp, object _) => new ExecutorProvider(DbType.Redshift, sp.GetRequiredService<ILoggerFactory>())));
		serviceCollection.AddKeyedSingleton((object?)DbType.Snowflake, (Func<IServiceProvider, object?, IExecutorProvider>)((IServiceProvider sp, object _) => new ExecutorProvider(DbType.Snowflake, sp.GetRequiredService<ILoggerFactory>())));
		serviceCollection.AddKeyedTransient((object?)DbType.SqlServer, (Func<IServiceProvider, object?, IMetadataOperations>)((IServiceProvider sp, object _) => new SqlServerMetadataOperations(sp.GetRequiredKeyedService<IQueryProvider>(DbType.SqlServer), sp.GetRequiredKeyedService<IExecutorProvider>(DbType.SqlServer), sp.GetRequiredService<ILogger<SqlServerMetadataOperations>>())));
		serviceCollection.AddKeyedTransient((object?)DbType.Redshift, (Func<IServiceProvider, object?, IMetadataOperations>)((IServiceProvider sp, object _) => new RedshiftMetadataOperations(sp.GetRequiredKeyedService<IQueryProvider>(DbType.Redshift), sp.GetRequiredKeyedService<IExecutorProvider>(DbType.Redshift), sp.GetRequiredService<ILogger<RedshiftMetadataOperations>>())));
		serviceCollection.AddKeyedTransient((object?)DbType.Snowflake, (Func<IServiceProvider, object?, IMetadataOperations>)((IServiceProvider sp, object _) => new SnowflakeMetadataOperations(sp.GetRequiredKeyedService<IQueryProvider>(DbType.Snowflake), sp.GetRequiredKeyedService<IExecutorProvider>(DbType.Snowflake), sp.GetRequiredService<ILogger<SnowflakeMetadataOperations>>())));
		serviceCollection.AddKeyedTransient((object?)DbType.SqlServer, (Func<IServiceProvider, object?, IDataMigrationOperations>)((IServiceProvider sp, object _) => new DefaultDataMigrationOperations()));
		serviceCollection.AddKeyedTransient((object?)DbType.Redshift, (Func<IServiceProvider, object?, IDataMigrationOperations>)((IServiceProvider sp, object _) => new DefaultDataMigrationOperations()));
		serviceCollection.AddKeyedTransient((object?)DbType.Snowflake, (Func<IServiceProvider, object?, IDataMigrationOperations>)((IServiceProvider sp, object _) => new DefaultDataMigrationOperations()));
		serviceCollection.AddKeyedTransient((object?)DbType.SqlServer, (Func<IServiceProvider, object?, IObjectDefinitionOperations>)((IServiceProvider sp, object _) => new SqlServerObjectDefinitionOperations(sp.GetRequiredKeyedService<IQueryProvider>(DbType.SqlServer), sp.GetRequiredKeyedService<IExecutorProvider>(DbType.SqlServer), sp.GetRequiredService<ILogger<SqlServerObjectDefinitionOperations>>())));
		serviceCollection.AddKeyedTransient((object?)DbType.Redshift, (Func<IServiceProvider, object?, IObjectDefinitionOperations>)((IServiceProvider sp, object _) => new RedshiftObjectDefinitionOperations(sp.GetRequiredKeyedService<IQueryProvider>(DbType.Redshift), sp.GetRequiredKeyedService<IExecutorProvider>(DbType.Redshift), sp.GetRequiredService<ILogger<RedshiftObjectDefinitionOperations>>())));
		serviceCollection.AddKeyedTransient((object?)DbType.Snowflake, (Func<IServiceProvider, object?, IObjectDefinitionOperations>)((IServiceProvider sp, object _) => new SnowflakeObjectDefinitionOperations(sp.GetRequiredKeyedService<IQueryProvider>(DbType.Snowflake), sp.GetRequiredKeyedService<IExecutorProvider>(DbType.Snowflake), sp.GetRequiredService<ILogger<SnowflakeObjectDefinitionOperations>>())));
		serviceCollection.AddKeyedTransient((object?)DbType.Snowflake, (Func<IServiceProvider, object?, IDeploymentOperations>)((IServiceProvider sp, object _) => new SnowflakeDeploymentOperations(sp.GetRequiredKeyedService<IQueryProvider>(DbType.Snowflake), sp.GetRequiredKeyedService<IExecutorProvider>(DbType.Snowflake), sp.GetRequiredService<ILogger<SnowflakeDeploymentOperations>>())));
		serviceCollection.AddKeyedTransient((object?)DbType.Snowflake, (Func<IServiceProvider, object?, ICloudDataMigrationOperations>)((IServiceProvider sp, object _) => new SnowflakeCloudDataMigrationOperations(sp.GetRequiredKeyedService<IExecutorProvider>(DbType.Snowflake), sp.GetRequiredService<ILogger<SnowflakeCloudDataMigrationOperations>>())));
		serviceCollection.AddKeyedTransient((object?)DbType.SqlServer, (Func<IServiceProvider, object?, ISourceDatabaseOperations>)((IServiceProvider sp, object o) => new SqlServerDatabaseOperations(sp.GetRequiredKeyedService<IQueryProvider>(DbType.SqlServer), sp.GetRequiredKeyedService<IExecutorProvider>(DbType.SqlServer), sp.GetRequiredKeyedService<IMetadataOperations>(DbType.SqlServer), sp.GetRequiredKeyedService<IDataMigrationOperations>(DbType.SqlServer), sp.GetRequiredKeyedService<IObjectDefinitionOperations>(DbType.SqlServer))));
		serviceCollection.AddKeyedTransient((object?)DbType.Redshift, (Func<IServiceProvider, object?, ISourceDatabaseOperations>)((IServiceProvider sp, object o) => new RedshiftDatabaseOperations(sp.GetRequiredKeyedService<IQueryProvider>(DbType.Redshift), sp.GetRequiredKeyedService<IExecutorProvider>(DbType.Redshift), sp.GetRequiredKeyedService<IMetadataOperations>(DbType.Redshift), sp.GetRequiredKeyedService<IDataMigrationOperations>(DbType.Redshift), sp.GetRequiredKeyedService<IObjectDefinitionOperations>(DbType.Redshift))));
		serviceCollection.AddKeyedTransient((object?)DbType.Snowflake, (Func<IServiceProvider, object?, ISourceDatabaseOperations>)((IServiceProvider sp, object o) => new SnowflakeSourceDatabaseOperations(sp.GetRequiredKeyedService<IQueryProvider>(DbType.Snowflake), sp.GetRequiredKeyedService<IExecutorProvider>(DbType.Snowflake), sp.GetRequiredKeyedService<IMetadataOperations>(DbType.Snowflake), sp.GetRequiredKeyedService<IDataMigrationOperations>(DbType.Snowflake), sp.GetRequiredKeyedService<IObjectDefinitionOperations>(DbType.Snowflake))));
		serviceCollection.AddKeyedTransient((object?)DbType.Snowflake, (Func<IServiceProvider, object?, ITargetDatabaseOperations>)((IServiceProvider sp, object o) => new SnowflakeDatabaseOperations(sp.GetRequiredKeyedService<IQueryProvider>(DbType.Snowflake), sp.GetRequiredKeyedService<IExecutorProvider>(DbType.Snowflake), sp.GetRequiredKeyedService<IDeploymentOperations>(DbType.Snowflake), sp.GetRequiredKeyedService<ICloudDataMigrationOperations>(DbType.Snowflake))));
		serviceCollection.AddSingleton<IDatabaseOperationsFactory, DatabaseOperationsFactory>();
		return serviceCollection;
	}
}
