using System;
using Npgsql;

namespace Snowflake.DataMigrator.Core.Connectors.ConnectionStringBuilders;

public class RedshiftConnectionStringBuilder : IConnectionStringBuilder
{
	private readonly string _connectionString;

	public RedshiftConnectionStringBuilder(string connectionString)
	{
		if (string.IsNullOrWhiteSpace(connectionString))
		{
			throw new ArgumentException("Connection string cannot be null or empty.", "connectionString");
		}
		try
		{
			NpgsqlConnectionStringBuilder npgsqlConnectionStringBuilder = new NpgsqlConnectionStringBuilder(connectionString);
			_connectionString = npgsqlConnectionStringBuilder.ConnectionString;
		}
		catch (Exception innerException)
		{
			throw new ArgumentException("The provided Redshift connection string is invalid", innerException);
		}
	}

	public string Build()
	{
		return _connectionString;
	}
}
