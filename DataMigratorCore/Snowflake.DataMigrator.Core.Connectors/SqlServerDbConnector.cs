using System;
using System.Data.Common;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using Snowflake.DataMigrator.Core.Connectors.ConnectionStringBuilders;

namespace Snowflake.DataMigrator.Core.Connectors;

public class SqlServerDbConnector : IDbConnector
{
	private readonly string _connectionString;

	public SqlServerDbConnector([FromKeyedServices("sqlserver")] IConnectionStringBuilder connectionStringBuilder)
	{
		_connectionString = connectionStringBuilder.Build();
	}

	public virtual DbConnection CreateConnection()
	{
		return new SqlConnection(_connectionString);
	}

	public async Task<DbConnection> OpenConnectionAsync()
	{
		try
		{
			SqlRetryLogicBaseProvider retryLogicProvider = SqlConfigurableRetryFactory.CreateExponentialRetryProvider(new SqlRetryLogicOption
			{
				NumberOfTries = 5,
				DeltaTime = TimeSpan.FromSeconds(5L),
				MaxTimeInterval = TimeSpan.FromSeconds(20L)
			});
			DbConnection connection = CreateConnection();
			if (connection is SqlConnection sqlConnection)
			{
				sqlConnection.RetryLogicProvider = retryLogicProvider;
			}
			await connection.OpenAsync();
			return connection;
		}
		catch (Exception innerException)
		{
			throw new ConnectorException("Failed to open SQL Server connection.", innerException);
		}
	}
}
