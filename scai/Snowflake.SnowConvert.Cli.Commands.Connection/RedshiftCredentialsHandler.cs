using System.Collections.Generic;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Jobs.Services.Credentials;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;
using Spectre.Console;

namespace Snowflake.SnowConvert.Cli.Commands.Connection;

public class RedshiftCredentialsHandler : CliCredentialsHandlerBase<AddRedshiftConnectionSettings>
{
	protected override string HeaderTitle => "Add Redshift Connection";

	protected override IReadOnlyDictionary<string, AuthDefinition<AddRedshiftConnectionSettings>> Auths { get; } = new Dictionary<string, AuthDefinition<AddRedshiftConnectionSettings>>
	{
		["iam-serverless"] = new AuthDefinition<AddRedshiftConnectionSettings>("IAM Serverless", new FieldDescriptor[7]
		{
			new FieldDescriptor("User", Required: true, "--user <USER>"),
			new FieldDescriptor("Workgroup", Required: true, "--workgroup <WORKGROUP>"),
			new FieldDescriptor("Database", Required: true, "--database <DATABASE>"),
			new FieldDescriptor("Region", Required: true, "--region <REGION>"),
			new FieldDescriptor("AccessKeyId", Required: true, "--access-key-id <ACCESS_KEY_ID>", null, Secret: true),
			new FieldDescriptor("SecretAccessKey", Required: true, "--secret-access-key <SECRET_ACCESS_KEY>", null, Secret: true),
			new FieldDescriptor("ConnectionTimeout", Required: false, "--connection-timeout <CONNECTION_TIMEOUT>", "30")
		}, (AddRedshiftConnectionSettings s) => new RedshiftIamServerlessCredentials
		{
			Username = s.User,
			Workgroup = s.Workgroup,
			Database = s.Database,
			Region = s.Region,
			AccessKeyId = s.AccessKeyId,
			SecretAccessKey = s.SecretAccessKey,
			ConnectionTimeout = CliCredentialsHandlerBase<AddRedshiftConnectionSettings>.ParseIntOrDefault(s.ConnectionTimeout, 30)
		}),
		["iam-provisioned-cluster"] = new AuthDefinition<AddRedshiftConnectionSettings>("IAM Provisioned Cluster", new FieldDescriptor[7]
		{
			new FieldDescriptor("User", Required: true, "--user <USER>"),
			new FieldDescriptor("ClusterId", Required: true, "--cluster-id <CLUSTER_ID>"),
			new FieldDescriptor("Database", Required: true, "--database <DATABASE>"),
			new FieldDescriptor("Region", Required: true, "--region"),
			new FieldDescriptor("AccessKeyId", Required: true, "--access-key-id <ACCESS_KEY_ID>", null, Secret: true),
			new FieldDescriptor("SecretAccessKey", Required: true, "--secret-access-key <SECRET_ACCESS_KEY>", null, Secret: true),
			new FieldDescriptor("ConnectionTimeout", Required: false, "--connection-timeout <CONNECTION_TIMEOUT>", "30")
		}, (AddRedshiftConnectionSettings s) => new RedshiftIamProvisionedClusterCredentials
		{
			Username = s.User,
			ClusterId = s.ClusterId,
			Database = s.Database,
			Region = s.Region,
			AccessKeyId = s.AccessKeyId,
			SecretAccessKey = s.SecretAccessKey,
			ConnectionTimeout = CliCredentialsHandlerBase<AddRedshiftConnectionSettings>.ParseIntOrDefault(s.ConnectionTimeout, 30)
		}),
		["standard"] = new AuthDefinition<AddRedshiftConnectionSettings>("Standard (Username/Password)", new FieldDescriptor[6]
		{
			new FieldDescriptor("User", Required: true, "--user <USER>"),
			new FieldDescriptor("Host", Required: true, "--host <HOST>"),
			new FieldDescriptor("Port", Required: false, "--port <PORT>", "5439"),
			new FieldDescriptor("Database", Required: true, "--database <DATABASE>"),
			new FieldDescriptor("Password", Required: true, "--password <PASSWORD>", null, Secret: true),
			new FieldDescriptor("ConnectionTimeout", Required: false, "--connection-timeout <CONNECTION_TIMEOUT>", "30")
		}, (AddRedshiftConnectionSettings s) => new RedshiftStandardCredentials
		{
			Username = s.User,
			Host = s.Host,
			Port = (s.Port ?? "5439"),
			Database = s.Database,
			Password = s.Password,
			ConnectionTimeout = CliCredentialsHandlerBase<AddRedshiftConnectionSettings>.ParseIntOrDefault(s.ConnectionTimeout, 30)
		})
	};

	public RedshiftCredentialsHandler(IAnsiConsole console, ITomlCredentialsManager credentialsManager)
		: base(console, credentialsManager, DbType.Redshift)
	{
	}

	protected override string? Get(AddRedshiftConnectionSettings s, string name)
	{
		return name switch
		{
			"User" => s.User, 
			"Workgroup" => s.Workgroup, 
			"Database" => s.Database, 
			"Region" => s.Region, 
			"AccessKeyId" => s.AccessKeyId, 
			"SecretAccessKey" => s.SecretAccessKey, 
			"ConnectionTimeout" => s.ConnectionTimeout.ToString(), 
			"ClusterId" => s.ClusterId, 
			"Host" => s.Host, 
			"Port" => s.Port, 
			"Password" => s.Password, 
			_ => null, 
		};
	}

	protected override void Set(AddRedshiftConnectionSettings s, string name, string? value)
	{
		if (name == null)
		{
			return;
		}
		switch (name.Length)
		{
		case 4:
			switch (name[0])
			{
			case 'U':
				if (name == "User")
				{
					s.User = value;
				}
				break;
			case 'H':
				if (name == "Host")
				{
					s.Host = value;
				}
				break;
			case 'P':
				if (name == "Port")
				{
					s.Port = (string.IsNullOrEmpty(value) ? null : value);
				}
				break;
			}
			break;
		case 9:
			switch (name[0])
			{
			case 'W':
				if (name == "Workgroup")
				{
					s.Workgroup = value;
				}
				break;
			case 'C':
				if (name == "ClusterId")
				{
					s.ClusterId = value;
				}
				break;
			}
			break;
		case 8:
			switch (name[0])
			{
			case 'D':
				if (name == "Database")
				{
					s.Database = value;
				}
				break;
			case 'P':
				if (name == "Password")
				{
					s.Password = value;
				}
				break;
			}
			break;
		case 6:
			if (name == "Region")
			{
				s.Region = value;
			}
			break;
		case 11:
			if (name == "AccessKeyId")
			{
				s.AccessKeyId = value;
			}
			break;
		case 15:
			if (name == "SecretAccessKey")
			{
				s.SecretAccessKey = value;
			}
			break;
		case 17:
			if (name == "ConnectionTimeout")
			{
				s.ConnectionTimeout = CliCredentialsHandlerBase<AddRedshiftConnectionSettings>.ParseIntOrDefault(value, 30);
			}
			break;
		}
	}

	protected override string? GetConnectionName(AddRedshiftConnectionSettings settings)
	{
		return settings.ConnectionName;
	}

	protected override void SetConnectionName(AddRedshiftConnectionSettings settings, string value)
	{
		settings.ConnectionName = value;
	}

	protected override string? GetAuthMethod(AddRedshiftConnectionSettings settings)
	{
		return settings.Auth;
	}
}
