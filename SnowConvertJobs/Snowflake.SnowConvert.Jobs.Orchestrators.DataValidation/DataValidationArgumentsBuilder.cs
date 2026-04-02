using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Jobs.Orchestrators.DataValidation.Models;
using Snowflake.SnowConvert.Jobs.Services.Credentials;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.DataValidation;

public class DataValidationArgumentsBuilder(ICredentialsManager credentialsManager)
{
	private const string RunValidationCommand = "run-validation-ipc";

	public virtual async Task<List<string>> BuildArguments(string configFilePath, DataValidationOptions options)
	{
		DbCredentials sourceCredentials = await credentialsManager.LoadCredentialsAsync(options.SourceCredentialsId);
		if (sourceCredentials == null)
		{
			throw new ArgumentException("Data Validation Options do not reference valid source credentials", "SourceCredentialsId");
		}
		if (!(await credentialsManager.LoadCredentialsAsync(options.TargetCredentialsId) is BaseSnowflakeCredentials snowflakeCredentials))
		{
			throw new ArgumentException("Data Validation Options do not reference valid target credentials", "TargetCredentialsId");
		}
		string item = MapSourcePlatform(sourceCredentials.DbType);
		List<string> args = new List<string>(2) { item, "run-validation-ipc" };
		Dictionary<string, string> namedArgs = new Dictionary<string, string> { ["data-validation-config-file"] = configFilePath };
		await AppendSourceArgumentsAsync(sourceCredentials, namedArgs);
		AppendSnowflakeArguments(snowflakeCredentials, options.TargetDatabase, ref namedArgs);
		foreach (var (text3, item2) in namedArgs)
		{
			args.Add("--" + text3);
			args.Add(item2);
		}
		return args;
	}

	private static async Task AppendSourceArgumentsAsync(DbCredentials credentials, Dictionary<string, string> namedArgs)
	{
		switch (credentials.DbType)
		{
		case DbType.SqlServer:
			AppendSqlServerArguments((credentials as BaseSqlServerCredentials) ?? throw BuildExceptionForInvalidCredentials(credentials), ref namedArgs);
			break;
		case DbType.Redshift:
			await AppendRedshiftArgumentsAsync((credentials as BaseRedshiftCredentials) ?? throw BuildExceptionForInvalidCredentials(credentials), namedArgs);
			break;
		default:
			throw new ArgumentOutOfRangeException("credentials", credentials.DbType, null);
		case DbType.Snowflake:
			break;
		}
	}

	private static void AppendSqlServerArguments(BaseSqlServerCredentials credentials, ref Dictionary<string, string> namedArgs)
	{
		namedArgs["source-host"] = credentials.ServerUrl;
		if (credentials.Port != null && credentials.Port.Length > 0)
		{
			namedArgs["source-port"] = credentials.Port;
		}
		else
		{
			namedArgs["source-port"] = "1433";
		}
		namedArgs["source-database"] = credentials.Database;
		namedArgs["source-trust-server-certificate"] = ((credentials.TrustServerCertificate == true) ? "yes" : "no");
		namedArgs["source-username"] = credentials.Username;
		if (!(credentials is StandardSqlServerCredentials standardSqlServerCredentials))
		{
			if (credentials is WindowsSqlServerCredentials)
			{
				namedArgs["source-auth-method"] = "windows";
			}
		}
		else
		{
			namedArgs["source-password"] = standardSqlServerCredentials.Password;
		}
	}

	private static async Task AppendRedshiftArgumentsAsync(BaseRedshiftCredentials credentials, Dictionary<string, string> namedArgs)
	{
		if (!(credentials is RedshiftStandardCredentials redshiftStandardCredentials))
		{
			if (!(credentials is RedshiftIamProvisionedClusterCredentials iamClusterCredentials))
			{
				if (!(credentials is RedshiftIamServerlessCredentials iamServerlessCredentials))
				{
					throw new ArgumentException($"Unsupported Redshift auth method: {credentials.AuthMethod}", "credentials");
				}
				(string, int, string, string) obj = await iamServerlessCredentials.ResolveEndpointAndCredentialsAsync();
				string item = obj.Item1;
				int item2 = obj.Item2;
				string item3 = obj.Item3;
				string item4 = obj.Item4;
				namedArgs["source-host"] = item;
				namedArgs["source-port"] = item2.ToString();
				namedArgs["source-database"] = iamServerlessCredentials.Database;
				namedArgs["source-username"] = item3;
				namedArgs["source-password"] = item4;
			}
			else
			{
				(string, int, string, string) obj2 = await iamClusterCredentials.ResolveEndpointAndCredentialsAsync();
				string item5 = obj2.Item1;
				int item6 = obj2.Item2;
				string item7 = obj2.Item3;
				string item8 = obj2.Item4;
				namedArgs["source-host"] = item5;
				namedArgs["source-port"] = item6.ToString();
				namedArgs["source-database"] = iamClusterCredentials.Database;
				namedArgs["source-username"] = item7;
				namedArgs["source-password"] = item8;
			}
		}
		else
		{
			namedArgs["source-host"] = redshiftStandardCredentials.Host;
			namedArgs["source-port"] = (string.IsNullOrWhiteSpace(redshiftStandardCredentials.Port) ? "5439" : redshiftStandardCredentials.Port);
			namedArgs["source-database"] = redshiftStandardCredentials.Database;
			namedArgs["source-username"] = redshiftStandardCredentials.Username;
			namedArgs["source-password"] = redshiftStandardCredentials.Password;
		}
	}

	private static void AppendSnowflakeArguments(BaseSnowflakeCredentials credentials, string? targetDatabase, ref Dictionary<string, string> namedArgs)
	{
		namedArgs["snow-account"] = credentials.Account;
		namedArgs["snow_username"] = credentials.Username;
		string text = targetDatabase ?? credentials.Database;
		if (text != null && text.Length > 0)
		{
			namedArgs["snow_database"] = text;
		}
		if (credentials.Schema != null && credentials.Schema.Length > 0)
		{
			namedArgs["snow_schema"] = credentials.Schema;
		}
		if (credentials.Warehouse != null && credentials.Warehouse.Length > 0)
		{
			namedArgs["snow_warehouse"] = credentials.Warehouse;
		}
		if (credentials.Role != null && credentials.Role.Length > 0)
		{
			namedArgs["snow_role"] = credentials.Role;
		}
		namedArgs["snow_authenticator"] = MapSnowflakeAuth(credentials.AuthMethod);
		if (!(credentials is SnowflakeStandardCredentials snowflakeStandardCredentials))
		{
			if (!(credentials is SnowflakeKeyPairCredentials snowflakeKeyPairCredentials))
			{
				if (!(credentials is SnowflakeSsoCredentials) && credentials is SnowflakePatCredentials snowflakePatCredentials)
				{
					namedArgs["snow_password"] = snowflakePatCredentials.Pat;
				}
			}
			else
			{
				namedArgs["snow_private_key_file"] = snowflakeKeyPairCredentials.PrivateKeyPath;
				namedArgs["snow_private_key_passphrase"] = snowflakeKeyPairCredentials.PrivateKeyPassphrase;
			}
		}
		else
		{
			namedArgs["snow_password"] = snowflakeStandardCredentials.Password;
		}
	}

	private static string MapSnowflakeAuth(SnowflakeAuthMethod authMethod)
	{
		return authMethod switch
		{
			SnowflakeAuthMethod.KeyPair => "snowflake_jwt", 
			SnowflakeAuthMethod.SingleSignOn => "externalbrowser", 
			SnowflakeAuthMethod.Standard => "username_password_mfa", 
			SnowflakeAuthMethod.ProgrammaticAccessToken => "username_password_mfa", 
			_ => throw new ArgumentOutOfRangeException("authMethod", authMethod, "Unsupported Snowflake authentication method"), 
		};
	}

	private static string MapSourcePlatform(DbType dbType)
	{
		return dbType switch
		{
			DbType.SqlServer => "sqlserver", 
			DbType.Redshift => "redshift", 
			_ => throw new ArgumentOutOfRangeException("dbType", dbType, $"Unsupported source platform for data validation: {dbType}"), 
		};
	}

	private static Exception BuildExceptionForInvalidCredentials(DbCredentials credentials)
	{
		string text = credentials.DbType.ToString();
		return new ArgumentException("Invalid credentials type for " + text, "credentials");
	}
}
