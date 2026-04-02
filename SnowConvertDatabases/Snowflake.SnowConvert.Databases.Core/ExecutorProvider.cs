using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.DataMigrator.Core.Connectors;
using Snowflake.DataMigrator.Core.Connectors.ConnectionStringBuilders;
using Snowflake.DataMigrator.Core.DbExecutors;
using Snowflake.SnowConvert.Databases.Abstractions;

namespace Snowflake.SnowConvert.Databases.Core;

public class ExecutorProvider : IExecutorProvider, IDisposable
{
	public DbType SupportedDatabaseType { get; }

	public ExecutorProvider(DbType dbType, ILoggerFactory loggerFactory)
	{
		_003CloggerFactory_003EP = loggerFactory;
		SupportedDatabaseType = dbType;
		base._002Ector();
	}

	public IDbExecutor GetOrCreateExecutorAsync(string connectionString, DbExecutionConfiguration? dbExecutionConfiguration)
	{
		if (dbExecutionConfiguration == null)
		{
			dbExecutionConfiguration = new DbExecutionConfiguration();
		}
		IDbConnector orCreateConnector = GetOrCreateConnector(connectionString, dbExecutionConfiguration);
		switch (SupportedDatabaseType)
		{
		case DbType.SqlServer:
		{
			ILogger<SqlServerDbExecutor> logger3 = _003CloggerFactory_003EP.CreateLogger<SqlServerDbExecutor>();
			return new SqlServerDbExecutor(orCreateConnector, logger3, dbExecutionConfiguration);
		}
		case DbType.Redshift:
		{
			ILogger<RedshiftDbExecutor> logger2 = _003CloggerFactory_003EP.CreateLogger<RedshiftDbExecutor>();
			return new RedshiftDbExecutor(orCreateConnector, logger2, dbExecutionConfiguration);
		}
		case DbType.Snowflake:
		{
			ILogger<SnowflakeDbExecutor> logger = _003CloggerFactory_003EP.CreateLogger<SnowflakeDbExecutor>();
			return new SnowflakeDbExecutor(orCreateConnector, logger, dbExecutionConfiguration);
		}
		default:
			throw new NotImplementedException($"ExecutorProvider does not support database type {SupportedDatabaseType}");
		}
	}

	public IDbConnector GetOrCreateConnector(string connectionString, DbExecutionConfiguration dbExecutionConfiguration)
	{
		return SupportedDatabaseType switch
		{
			DbType.SqlServer => new SqlServerDbConnector(new SqlServerConnectionStringBuilder(connectionString)), 
			DbType.Redshift => new RedshiftDbConnector(new RedshiftConnectionStringBuilder(connectionString)), 
			DbType.Snowflake => new SnowflakeDbConnector(new SnowflakeConnectionStringBuilder(connectionString), dbExecutionConfiguration), 
			_ => throw new NotImplementedException($"ExecutorProvider does not support database type {SupportedDatabaseType}"), 
		};
	}

	public Task CloseConnectionAsync(string connectionString)
	{
		throw new NotImplementedException();
	}

	public Task CloseAllConnectionsAsync()
	{
		throw new NotImplementedException();
	}

	public void Dispose()
	{
	}
}
