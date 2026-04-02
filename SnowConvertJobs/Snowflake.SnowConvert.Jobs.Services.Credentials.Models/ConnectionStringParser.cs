using System;
using System.Data.Common;

namespace Snowflake.SnowConvert.Jobs.Services.Credentials.Models;

public static class ConnectionStringParser
{
	public static BaseSqlServerCredentials ParseSqlServerConnectionString(string connectionString)
	{
		if (string.IsNullOrWhiteSpace(connectionString))
		{
			throw new ArgumentException("Connection string cannot be null or empty.", "connectionString");
		}
		DbConnectionStringBuilder dbConnectionStringBuilder = new DbConnectionStringBuilder
		{
			ConnectionString = connectionString
		};
		string text = GetRequiredValue(dbConnectionStringBuilder, "Server", "Data Source");
		string requiredValue = GetRequiredValue(dbConnectionStringBuilder, "Database", "Initial Catalog");
		string value = GetValue(dbConnectionStringBuilder, "User ID", "UID");
		string port = null;
		if (text.Contains(','))
		{
			string[] array = text.Split(',');
			text = array[0];
			if (array.Length > 1 && !string.IsNullOrWhiteSpace(array[1]))
			{
				port = array[1].Trim();
			}
		}
		if (dbConnectionStringBuilder.ContainsKey("Integrated Security") || dbConnectionStringBuilder.ContainsKey("Trusted_Connection"))
		{
			return new WindowsSqlServerCredentials
			{
				ServerUrl = text,
				Database = requiredValue,
				Username = (value ?? Environment.UserName),
				Port = port,
				TrustServerCertificate = GetBoolValue(dbConnectionStringBuilder, "TrustServerCertificate"),
				Encrypt = GetBoolValue(dbConnectionStringBuilder, "Encrypt")
			};
		}
		return new StandardSqlServerCredentials
		{
			ServerUrl = text,
			Database = requiredValue,
			Username = (value ?? throw new ArgumentException("User ID is required for SQL Server authentication.")),
			Password = GetRequiredValue(dbConnectionStringBuilder, "Password", "PWD"),
			Port = port,
			TrustServerCertificate = GetBoolValue(dbConnectionStringBuilder, "TrustServerCertificate"),
			Encrypt = GetBoolValue(dbConnectionStringBuilder, "Encrypt")
		};
	}

	public static BaseRedshiftCredentials ParseRedshiftConnectionString(string connectionString)
	{
		if (string.IsNullOrWhiteSpace(connectionString))
		{
			throw new ArgumentException("Connection string cannot be null or empty.", "connectionString");
		}
		DbConnectionStringBuilder dbConnectionStringBuilder = new DbConnectionStringBuilder
		{
			ConnectionString = connectionString
		};
		if (dbConnectionStringBuilder.ContainsKey("ClusterId") || dbConnectionStringBuilder.ContainsKey("Workgroup") || dbConnectionStringBuilder.ContainsKey("AccessKeyId") || dbConnectionStringBuilder.ContainsKey("SecretAccessKey"))
		{
			throw new NotSupportedException("IAM authentication methods (Provisioned Cluster and Serverless) are not currently supported. Only Standard authentication (Host, Port, Database, Username, Password) is supported.");
		}
		string requiredValue = GetRequiredValue(dbConnectionStringBuilder, "Host", "Server");
		string requiredValue2 = GetRequiredValue(dbConnectionStringBuilder, "Port", "PortNumber");
		string requiredValue3 = GetRequiredValue(dbConnectionStringBuilder, "Database", "Initial Catalog");
		string requiredValue4 = GetRequiredValue(dbConnectionStringBuilder, "Username", "User ID");
		string requiredValue5 = GetRequiredValue(dbConnectionStringBuilder, "Password", "PWD");
		return new RedshiftStandardCredentials
		{
			Host = requiredValue,
			Port = requiredValue2,
			Database = requiredValue3,
			Username = requiredValue4,
			Password = requiredValue5
		};
	}

	private static string GetRequiredValue(DbConnectionStringBuilder builder, string key1, string key2)
	{
		return GetValue(builder, key1, key2) ?? throw new ArgumentException($"Connection string must contain '{key1}' or '{key2}'");
	}

	private static string? GetValue(DbConnectionStringBuilder builder, string key1, string key2)
	{
		if (builder.TryGetValue(key1, out object value) || builder.TryGetValue(key2, out value))
		{
			return value.ToString();
		}
		return null;
	}

	private static bool? GetBoolValue(DbConnectionStringBuilder builder, string key)
	{
		if (!builder.TryGetValue(key, out object value) || !bool.TryParse(value.ToString(), out var result))
		{
			return null;
		}
		return result;
	}
}
