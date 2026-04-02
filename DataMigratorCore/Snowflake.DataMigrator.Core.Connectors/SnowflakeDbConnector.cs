using System;
using System.Data.Common;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Snowflake.Data.Client;
using Snowflake.DataMigrator.Core.Connectors.ConnectionStringBuilders;
using Snowflake.DataMigrator.Core.DbExecutors;

namespace Snowflake.DataMigrator.Core.Connectors;

public class SnowflakeDbConnector : IDbConnector
{
	private readonly string _connectionString = connectionStringBuilder.Build();

	private readonly IDbExecutionConfiguration _dbExecutionConfiguration;

	public SnowflakeDbConnector([FromKeyedServices("snowflake")] IConnectionStringBuilder connectionStringBuilder, [FromKeyedServices("snowflake")] IDbExecutionConfiguration dbExecutionConfiguration)
	{
		_dbExecutionConfiguration = dbExecutionConfiguration;
		base._002Ector();
	}

	public virtual DbConnection CreateConnection()
	{
		return new SnowflakeDbConnection(_connectionString);
	}

	public async Task<DbConnection> OpenConnectionAsync()
	{
		try
		{
			DbConnection connection = CreateConnection();
			await connection.OpenAsync();
			if (_dbExecutionConfiguration.EnableMultiStatementCount)
			{
				DbCommand dbCommand = connection.CreateCommand();
				dbCommand.CommandText = "ALTER SESSION SET MULTI_STATEMENT_COUNT = 0";
				dbCommand.ExecuteNonQuery();
			}
			return connection;
		}
		catch (Exception innerException)
		{
			throw new ConnectorException("Failed to open Snowflake connection.", innerException);
		}
	}
}
