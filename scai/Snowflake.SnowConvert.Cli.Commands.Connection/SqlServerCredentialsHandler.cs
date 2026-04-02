using System;
using System.Collections.Generic;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Jobs.Services.Credentials;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;
using Spectre.Console;

namespace Snowflake.SnowConvert.Cli.Commands.Connection;

public class SqlServerCredentialsHandler : CliCredentialsHandlerBase<AddSqlServerConnectionSettings>
{
	protected override string HeaderTitle => "Add SQL Server Connection";

	protected override IReadOnlyDictionary<string, AuthDefinition<AddSqlServerConnectionSettings>> Auths { get; } = new Dictionary<string, AuthDefinition<AddSqlServerConnectionSettings>>
	{
		["windows"] = new AuthDefinition<AddSqlServerConnectionSettings>("Windows Authentication", new FieldDescriptor[5]
		{
			new FieldDescriptor("ServerUrl", Required: true, "--server-url <SERVER_URL>"),
			new FieldDescriptor("Database", Required: true, "--database <DATABASE>"),
			new FieldDescriptor("TrustServerCertificate", Required: false, "--trust-server-certificate <TRUST_SERVER_CERTIFICATE>", "false"),
			new FieldDescriptor("Encrypt", Required: false, "--encrypt <ENCRYPT>", "false"),
			new FieldDescriptor("ConnectionTimeout", Required: false, "--connection-timeout <CONNECTION_TIMEOUT>", "30")
		}, (AddSqlServerConnectionSettings s) => new WindowsSqlServerCredentials
		{
			ServerUrl = s.ServerUrl,
			Port = (string.IsNullOrEmpty(s.Port) ? null : s.Port),
			Database = s.Database,
			Username = (s.User ?? Environment.UserName),
			TrustServerCertificate = (s.TrustServerCertificate == true),
			Encrypt = (s.Encrypt == true),
			ConnectionTimeout = CliCredentialsHandlerBase<AddSqlServerConnectionSettings>.ParseIntOrDefault(s.ConnectionTimeout, 30)
		}),
		["standard"] = new AuthDefinition<AddSqlServerConnectionSettings>("SQL Server Authentication", new FieldDescriptor[8]
		{
			new FieldDescriptor("ServerUrl", Required: true, "--server-url <SERVER_URL>"),
			new FieldDescriptor("Port", Required: false, "--port <PORT>", "1433"),
			new FieldDescriptor("Database", Required: true, "--database <DATABASE>"),
			new FieldDescriptor("User", Required: true, "--user <USER>"),
			new FieldDescriptor("Password", Required: true, "--password <PASSWORD>", null, Secret: true),
			new FieldDescriptor("TrustServerCertificate", Required: false, "--trust-server-certificate <TRUST_SERVER_CERTIFICATE>", "false"),
			new FieldDescriptor("Encrypt", Required: false, "--encrypt <ENCRYPT>", "false"),
			new FieldDescriptor("ConnectionTimeout", Required: false, "--connection-timeout <CONNECTION_TIMEOUT>", "30")
		}, (AddSqlServerConnectionSettings s) => new StandardSqlServerCredentials
		{
			ServerUrl = s.ServerUrl,
			Port = (string.IsNullOrEmpty(s.Port) ? null : s.Port),
			Database = s.Database,
			Username = s.User,
			Password = s.Password,
			TrustServerCertificate = (s.TrustServerCertificate == true),
			Encrypt = (s.Encrypt == true),
			ConnectionTimeout = CliCredentialsHandlerBase<AddSqlServerConnectionSettings>.ParseIntOrDefault(s.ConnectionTimeout, 30)
		})
	};

	public SqlServerCredentialsHandler(IAnsiConsole console, ITomlCredentialsManager credentialsManager)
		: base(console, credentialsManager, DbType.SqlServer)
	{
	}

	protected override string? Get(AddSqlServerConnectionSettings s, string name)
	{
		return name switch
		{
			"User" => s.User, 
			"ServerUrl" => s.ServerUrl, 
			"Port" => s.Port, 
			"Database" => s.Database, 
			"Password" => s.Password, 
			"TrustServerCertificate" => s.TrustServerCertificate?.ToString(), 
			"Encrypt" => s.Encrypt?.ToString(), 
			"ConnectionTimeout" => s.ConnectionTimeout.ToString(), 
			_ => null, 
		};
	}

	protected override void Set(AddSqlServerConnectionSettings s, string name, string? value)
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
			case 'P':
				if (name == "Port")
				{
					s.Port = (string.IsNullOrEmpty(value) ? null : value);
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
		case 9:
			if (name == "ServerUrl")
			{
				s.ServerUrl = value;
			}
			break;
		case 22:
			if (name == "TrustServerCertificate")
			{
				s.TrustServerCertificate = ParseBool(value);
			}
			break;
		case 7:
			if (name == "Encrypt")
			{
				s.Encrypt = ParseBool(value);
			}
			break;
		case 17:
			if (name == "ConnectionTimeout")
			{
				s.ConnectionTimeout = CliCredentialsHandlerBase<AddSqlServerConnectionSettings>.ParseIntOrDefault(value, 30);
			}
			break;
		}
	}

	protected override string? GetConnectionName(AddSqlServerConnectionSettings settings)
	{
		return settings.ConnectionName;
	}

	protected override void SetConnectionName(AddSqlServerConnectionSettings settings, string value)
	{
		settings.ConnectionName = value;
	}

	protected override string? GetAuthMethod(AddSqlServerConnectionSettings settings)
	{
		return settings.Auth;
	}

	private static bool? ParseBool(string? v)
	{
		if (!bool.TryParse(v, out var result))
		{
			return null;
		}
		return result;
	}
}
