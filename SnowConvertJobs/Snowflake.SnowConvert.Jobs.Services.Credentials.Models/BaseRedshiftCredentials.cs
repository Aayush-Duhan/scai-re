using System;
using System.Diagnostics.CodeAnalysis;
using Amazon;
using Amazon.Runtime;
using Newtonsoft.Json.Linq;
using Snowflake.SnowConvert.Databases.Abstractions;
using Tomlyn.Model;

namespace Snowflake.SnowConvert.Jobs.Services.Credentials.Models;

[ExcludeFromCodeCoverage]
public abstract class BaseRedshiftCredentials : DbCredentials
{
	protected const string RedshiftDefaultPort = "5439";

	public override DbType DbType => DbType.Redshift;

	public abstract RedshiftAuthMethod AuthMethod { get; }

	protected int GetTimeoutSeconds()
	{
		return base.ConnectionTimeout ?? 30;
	}

	public new static BaseRedshiftCredentials DeserializeSubclass(JObject json)
	{
		RedshiftAuthMethod redshiftAuthMethod = json["authMethod"].ToObject<RedshiftAuthMethod>();
		return redshiftAuthMethod switch
		{
			RedshiftAuthMethod.IamProvisionedCluster => json.ToObject<RedshiftIamProvisionedClusterCredentials>(), 
			RedshiftAuthMethod.IamServerless => json.ToObject<RedshiftIamServerlessCredentials>(), 
			RedshiftAuthMethod.Standard => json.ToObject<RedshiftStandardCredentials>(), 
			_ => throw new NotSupportedException($"Unsupported Redshift auth method: {redshiftAuthMethod}"), 
		};
	}

	protected (BasicAWSCredentials credentials, RegionEndpoint endpoint) CreateAwsCredentials(string accessKeyId, string secretAccessKey, string region)
	{
		BasicAWSCredentials item = new BasicAWSCredentials(accessKeyId, secretAccessKey);
		RegionEndpoint bySystemName = RegionEndpoint.GetBySystemName(region);
		if (bySystemName == null || bySystemName.DisplayName == "Unknown")
		{
			throw new InvalidOperationException("Invalid AWS region: '" + region + "'. Please provide a valid AWS region (e.g., 'us-west-2').");
		}
		return (credentials: item, endpoint: bySystemName);
	}

	protected static string BuildRedshiftIamConnectionString(string host, int port, string database, string username, string password)
	{
		return $"Server={host};Port={port};Database={database};User Id={username};Password={password};SslMode=Require;Trust Server Certificate=true;";
	}

	protected TomlTable BuildBaseToml()
	{
		TomlTable tomlTable = new TomlTable { ["user"] = base.Username };
		if (base.ConnectionTimeout.HasValue)
		{
			tomlTable["connection_timeout"] = base.ConnectionTimeout.Value;
		}
		return tomlTable;
	}

	public static BaseRedshiftCredentials? FromToml(TomlTable table)
	{
		try
		{
			string? value = table["auth_method"]?.ToString();
			string username = table["user"]?.ToString() ?? string.Empty;
			object value2;
			int? connectionTimeout = (table.TryGetValue("connection_timeout", out value2) ? new int?(Convert.ToInt32(value2)) : ((int?)null));
			if (!EnumMemberParser.TryParse<RedshiftAuthMethod>(value, ignoreCase: true, out var result))
			{
				return null;
			}
			return result switch
			{
				RedshiftAuthMethod.Standard => CreateRedshiftStandardCredentials(table, username, connectionTimeout), 
				RedshiftAuthMethod.IamProvisionedCluster => CreateRedshiftIamProvisionedClusterCredentials(table, username, connectionTimeout), 
				RedshiftAuthMethod.IamServerless => CreateRedshiftIamServerlessCredentials(table, username, connectionTimeout), 
				_ => null, 
			};
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static RedshiftStandardCredentials CreateRedshiftStandardCredentials(TomlTable table, string username, int? connectionTimeout)
	{
		object value;
		object value2;
		object value3;
		object value4;
		return new RedshiftStandardCredentials
		{
			Username = username,
			ConnectionTimeout = connectionTimeout,
			Host = ((!table.TryGetValue("host", out value)) ? string.Empty : (value?.ToString() ?? string.Empty)),
			Port = ((!table.TryGetValue("port", out value2)) ? "5439" : (value2?.ToString() ?? "5439")),
			Database = ((!table.TryGetValue("database", out value3)) ? string.Empty : (value3?.ToString() ?? string.Empty)),
			Password = ((!table.TryGetValue("password", out value4)) ? string.Empty : (value4?.ToString() ?? string.Empty))
		};
	}

	private static RedshiftIamProvisionedClusterCredentials CreateRedshiftIamProvisionedClusterCredentials(TomlTable table, string username, int? connectionTimeout)
	{
		object value;
		object value2;
		object value3;
		object value4;
		object value5;
		return new RedshiftIamProvisionedClusterCredentials
		{
			Username = username,
			ConnectionTimeout = connectionTimeout,
			ClusterId = ((!table.TryGetValue("cluster_id", out value)) ? string.Empty : (value?.ToString() ?? string.Empty)),
			Database = ((!table.TryGetValue("database", out value2)) ? string.Empty : (value2?.ToString() ?? string.Empty)),
			Region = ((!table.TryGetValue("region", out value3)) ? string.Empty : (value3?.ToString() ?? string.Empty)),
			AccessKeyId = ((!table.TryGetValue("access_key_id", out value4)) ? string.Empty : (value4?.ToString() ?? string.Empty)),
			SecretAccessKey = ((!table.TryGetValue("secret_access_key", out value5)) ? string.Empty : (value5?.ToString() ?? string.Empty))
		};
	}

	private static RedshiftIamServerlessCredentials CreateRedshiftIamServerlessCredentials(TomlTable table, string username, int? connectionTimeout)
	{
		object value;
		object value2;
		object value3;
		object value4;
		object value5;
		return new RedshiftIamServerlessCredentials
		{
			Username = username,
			ConnectionTimeout = connectionTimeout,
			Workgroup = ((!table.TryGetValue("workgroup", out value)) ? string.Empty : (value?.ToString() ?? string.Empty)),
			Database = ((!table.TryGetValue("database", out value2)) ? string.Empty : (value2?.ToString() ?? string.Empty)),
			Region = ((!table.TryGetValue("region", out value3)) ? string.Empty : (value3?.ToString() ?? string.Empty)),
			AccessKeyId = ((!table.TryGetValue("access_key_id", out value4)) ? string.Empty : (value4?.ToString() ?? string.Empty)),
			SecretAccessKey = ((!table.TryGetValue("secret_access_key", out value5)) ? string.Empty : (value5?.ToString() ?? string.Empty))
		};
	}
}
