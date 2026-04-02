using System;
using Microsoft.Data.SqlClient;

namespace Snowflake.DataMigrator.Core.Connectors.ConnectionStringBuilders;

public class SqlServerConnectionStringBuilder : IConnectionStringBuilder
{
	private readonly string _connectionString;

	public SqlServerConnectionStringBuilder(string connectionString)
	{
		if (string.IsNullOrWhiteSpace(connectionString))
		{
			throw new ArgumentException("Connection string cannot be null or empty.", "connectionString");
		}
		try
		{
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(connectionString);
			_connectionString = sqlConnectionStringBuilder.ConnectionString;
		}
		catch (Exception innerException)
		{
			throw new ArgumentException("The provided SQL Server connection string is invalid", innerException);
		}
	}

	public string Build()
	{
		return _connectionString;
	}
}
