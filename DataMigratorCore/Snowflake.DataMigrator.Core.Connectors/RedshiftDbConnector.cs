using System.Data.Common;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Snowflake.DataMigrator.Core.Connectors.ConnectionStringBuilders;

namespace Snowflake.DataMigrator.Core.Connectors;

public class RedshiftDbConnector : IDbConnector
{
	private readonly string _connectionString;

	public RedshiftDbConnector([FromKeyedServices("redshift")] IConnectionStringBuilder connectionStringBuilder)
	{
		_connectionString = connectionStringBuilder.Build();
	}

	public virtual DbConnection CreateConnection()
	{
		return new NpgsqlConnection(_connectionString);
	}

	public async Task<DbConnection> OpenConnectionAsync()
	{
		DbConnection connection = CreateConnection();
		int maxRetries = 5;
		int retryCount = 0;
		while (true)
		{
			try
			{
				await connection.OpenAsync();
				return connection;
			}
			catch (NpgsqlException ex) when (ex.IsTransient)
			{
				retryCount++;
				if (retryCount >= maxRetries)
				{
					throw new ConnectorException($"Failed to open Redshift connection after {maxRetries} retries.", ex);
				}
				await Task.Delay(1000);
			}
		}
	}
}
