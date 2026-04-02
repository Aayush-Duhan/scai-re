using System;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using Newtonsoft.Json.Linq;
using Snowflake.SnowConvert.Databases.Abstractions;
using Tomlyn.Model;

namespace Snowflake.SnowConvert.Jobs.Services.Credentials.Models;

public abstract class BaseSnowflakeCredentials : DbCredentials
{
	public override DbType DbType => DbType.Snowflake;

	public required string Account { get; set; }

	public string? Warehouse { get; set; }

	public string? Host { get; set; }

	public string? Port { get; set; }

	public string? Database { get; set; }

	public string? Schema { get; set; }

	public string? Role { get; set; }

	public abstract SnowflakeAuthMethod AuthMethod { get; }

	protected abstract string AuthenticatorForConnectionString { get; }

	[ExcludeFromCodeCoverage]
	public new static BaseSnowflakeCredentials DeserializeSubclass(JObject json)
	{
		SnowflakeAuthMethod snowflakeAuthMethod = json["authMethod"].ToObject<SnowflakeAuthMethod>();
		return snowflakeAuthMethod switch
		{
			SnowflakeAuthMethod.Standard => json.ToObject<SnowflakeStandardCredentials>(), 
			SnowflakeAuthMethod.ProgrammaticAccessToken => json.ToObject<SnowflakePatCredentials>(), 
			SnowflakeAuthMethod.KeyPair => json.ToObject<SnowflakeKeyPairCredentials>(), 
			SnowflakeAuthMethod.SingleSignOn => json.ToObject<SnowflakeSsoCredentials>(), 
			_ => throw new NotSupportedException($"Unsupported Snowflake auth method: {snowflakeAuthMethod}"), 
		};
	}

	protected StringBuilder BuildBaseConnectionString()
	{
		string value = Account.Trim();
		string text = Host?.Trim();
		string value2 = base.Username.Trim();
		string value3 = Port?.Trim();
		string value4 = Role?.Trim();
		string value5 = Database?.Trim();
		string text2 = Warehouse?.Trim();
		string value6 = Schema?.Trim();
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
		handler.AppendLiteral("account=");
		handler.AppendFormatted(value);
		handler.AppendLiteral(";");
		StringBuilder stringBuilder3 = stringBuilder2.Append(ref handler);
		StringBuilder stringBuilder4 = stringBuilder3;
		StringBuilder.AppendInterpolatedStringHandler handler2 = new StringBuilder.AppendInterpolatedStringHandler(15, 1, stringBuilder3);
		handler2.AppendLiteral("authenticator=");
		handler2.AppendFormatted(AuthenticatorForConnectionString);
		handler2.AppendLiteral(";");
		stringBuilder4.Append(ref handler2);
		if (!string.IsNullOrEmpty(text))
		{
			text = ((!Uri.TryCreate(text.Contains("://") ? text : ("https://" + text), UriKind.Absolute, out Uri result)) ? text.TrimEnd('/') : result.Host);
			stringBuilder3 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder3;
			handler = new StringBuilder.AppendInterpolatedStringHandler(6, 1, stringBuilder3);
			handler.AppendLiteral("host=");
			handler.AppendFormatted(text);
			handler.AppendLiteral(";");
			stringBuilder5.Append(ref handler);
		}
		if (!string.IsNullOrEmpty(value2))
		{
			stringBuilder3 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder3;
			handler = new StringBuilder.AppendInterpolatedStringHandler(6, 1, stringBuilder3);
			handler.AppendLiteral("user=");
			handler.AppendFormatted(value2);
			handler.AppendLiteral(";");
			stringBuilder6.Append(ref handler);
		}
		if (!string.IsNullOrEmpty(value3))
		{
			stringBuilder3 = stringBuilder;
			StringBuilder stringBuilder7 = stringBuilder3;
			handler = new StringBuilder.AppendInterpolatedStringHandler(6, 1, stringBuilder3);
			handler.AppendLiteral("port=");
			handler.AppendFormatted(value3);
			handler.AppendLiteral(";");
			stringBuilder7.Append(ref handler);
		}
		if (!string.IsNullOrEmpty(value4))
		{
			stringBuilder3 = stringBuilder;
			StringBuilder stringBuilder8 = stringBuilder3;
			handler = new StringBuilder.AppendInterpolatedStringHandler(6, 1, stringBuilder3);
			handler.AppendLiteral("role=");
			handler.AppendFormatted(value4);
			handler.AppendLiteral(";");
			stringBuilder8.Append(ref handler);
		}
		if (!string.IsNullOrEmpty(value5))
		{
			stringBuilder3 = stringBuilder;
			StringBuilder stringBuilder9 = stringBuilder3;
			handler = new StringBuilder.AppendInterpolatedStringHandler(10, 1, stringBuilder3);
			handler.AppendLiteral("database=");
			handler.AppendFormatted(value5);
			handler.AppendLiteral(";");
			stringBuilder9.Append(ref handler);
		}
		if (text2 != null)
		{
			stringBuilder3 = stringBuilder;
			StringBuilder stringBuilder10 = stringBuilder3;
			handler = new StringBuilder.AppendInterpolatedStringHandler(11, 1, stringBuilder3);
			handler.AppendLiteral("warehouse=");
			handler.AppendFormatted(text2);
			handler.AppendLiteral(";");
			stringBuilder10.Append(ref handler);
		}
		if (!string.IsNullOrEmpty(value6))
		{
			stringBuilder3 = stringBuilder;
			StringBuilder stringBuilder11 = stringBuilder3;
			handler = new StringBuilder.AppendInterpolatedStringHandler(8, 1, stringBuilder3);
			handler.AppendLiteral("schema=");
			handler.AppendFormatted(value6);
			handler.AppendLiteral(";");
			stringBuilder11.Append(ref handler);
		}
		return stringBuilder;
	}

	protected TomlTable BuildBaseToml()
	{
		TomlTable tomlTable = new TomlTable
		{
			["user"] = base.Username,
			["account"] = Account
		};
		if (base.ConnectionTimeout.HasValue)
		{
			tomlTable["connection_timeout"] = base.ConnectionTimeout.Value;
		}
		if (!string.IsNullOrEmpty(Warehouse))
		{
			tomlTable["warehouse"] = Warehouse;
		}
		if (!string.IsNullOrEmpty(Database))
		{
			tomlTable["database"] = Database;
		}
		if (!string.IsNullOrEmpty(Schema))
		{
			tomlTable["schema"] = Schema;
		}
		if (!string.IsNullOrEmpty(Role))
		{
			tomlTable["role"] = Role;
		}
		if (!string.IsNullOrEmpty(Host))
		{
			tomlTable["host"] = Host;
		}
		if (!string.IsNullOrEmpty(Port))
		{
			tomlTable["port"] = Port;
		}
		return tomlTable;
	}

	public static BaseSnowflakeCredentials? FromToml(TomlTable table)
	{
		if (!table.ContainsKey("user"))
		{
			throw new NotSupportedException("User is required for your Snowflake Connection.");
		}
		table.TryGetValue("authenticator", out object value);
		string username = table["user"]?.ToString() ?? string.Empty;
		object value2;
		int? connectionTimeout = (table.TryGetValue("connection_timeout", out value2) ? new int?(Convert.ToInt32(value2)) : ((int?)null));
		if (value == null)
		{
			return CreateSnowflakeStandardCredentials(table, username, connectionTimeout);
		}
		if (!EnumMemberParser.TryParse<SnowflakeAuthMethod>(value?.ToString(), ignoreCase: true, out var result))
		{
			throw new NotSupportedException($"Unable to parse Snowflake authenticator: {value}.");
		}
		switch (result)
		{
		case SnowflakeAuthMethod.Standard:
		case SnowflakeAuthMethod.Snowflake:
			return CreateSnowflakeStandardCredentials(table, username, connectionTimeout);
		case SnowflakeAuthMethod.ProgrammaticAccessToken:
			return CreateSnowflakePatCredentials(table, username, connectionTimeout);
		case SnowflakeAuthMethod.SingleSignOn:
			return CreateSnowflakeSsoCredentials(table, username, connectionTimeout);
		case SnowflakeAuthMethod.KeyPair:
			return CreateSnowflakeKeyPairCredentials(table, username, connectionTimeout);
		default:
			throw new InvalidOperationException("Invalid authenticator {authMethod}");
		}
	}

	private static string? GetPassKey()
	{
		return Environment.GetEnvironmentVariable("PRIVATE_KEY_PASSPHRASE");
	}

	private static SnowflakeStandardCredentials CreateSnowflakeStandardCredentials(TomlTable table, string username, int? connectionTimeout)
	{
		object value;
		object value2;
		object value3;
		object value4;
		object value5;
		object value6;
		object value7;
		object value8;
		return new SnowflakeStandardCredentials
		{
			Username = username,
			ConnectionTimeout = connectionTimeout,
			Account = ((!table.TryGetValue("account", out value)) ? string.Empty : (value?.ToString() ?? string.Empty)),
			Password = ((!table.TryGetValue("password", out value2)) ? string.Empty : (value2?.ToString() ?? string.Empty)),
			Warehouse = ((!table.TryGetValue("warehouse", out value3)) ? null : value3?.ToString()),
			Database = ((!table.TryGetValue("database", out value4)) ? null : value4?.ToString()),
			Schema = ((!table.TryGetValue("schema", out value5)) ? null : value5?.ToString()),
			Role = ((!table.TryGetValue("role", out value6)) ? null : value6?.ToString()),
			Host = ((!table.TryGetValue("host", out value7)) ? null : value7?.ToString()),
			Port = ((!table.TryGetValue("port", out value8)) ? null : value8?.ToString())
		};
	}

	private static SnowflakePatCredentials CreateSnowflakePatCredentials(TomlTable table, string username, int? connectionTimeout)
	{
		object value;
		object value2;
		object value3;
		object value4;
		object value5;
		object value6;
		object value7;
		object value8;
		return new SnowflakePatCredentials
		{
			Username = username,
			ConnectionTimeout = connectionTimeout,
			Account = ((!table.TryGetValue("account", out value)) ? string.Empty : (value?.ToString() ?? string.Empty)),
			Pat = ((!table.TryGetValue("token", out value2)) ? string.Empty : (value2?.ToString() ?? string.Empty)),
			Warehouse = ((!table.TryGetValue("warehouse", out value3)) ? null : value3?.ToString()),
			Database = ((!table.TryGetValue("database", out value4)) ? null : value4?.ToString()),
			Schema = ((!table.TryGetValue("schema", out value5)) ? null : value5?.ToString()),
			Role = ((!table.TryGetValue("role", out value6)) ? null : value6?.ToString()),
			Host = ((!table.TryGetValue("host", out value7)) ? null : value7?.ToString()),
			Port = ((!table.TryGetValue("port", out value8)) ? null : value8?.ToString())
		};
	}

	private static SnowflakeSsoCredentials CreateSnowflakeSsoCredentials(TomlTable table, string username, int? connectionTimeout)
	{
		object value;
		object value2;
		object value3;
		object value4;
		object value5;
		object value6;
		object value7;
		object value8;
		return new SnowflakeSsoCredentials
		{
			Username = username,
			ConnectionTimeout = connectionTimeout,
			Account = ((!table.TryGetValue("account", out value)) ? string.Empty : (value?.ToString() ?? string.Empty)),
			SsoUrl = ((!table.TryGetValue("sso_url", out value2)) ? string.Empty : (value2?.ToString() ?? string.Empty)),
			Warehouse = ((!table.TryGetValue("warehouse", out value3)) ? null : value3?.ToString()),
			Database = ((!table.TryGetValue("database", out value4)) ? null : value4?.ToString()),
			Schema = ((!table.TryGetValue("schema", out value5)) ? null : value5?.ToString()),
			Role = ((!table.TryGetValue("role", out value6)) ? null : value6?.ToString()),
			Host = ((!table.TryGetValue("host", out value7)) ? null : value7?.ToString()),
			Port = ((!table.TryGetValue("port", out value8)) ? null : value8?.ToString())
		};
	}

	private static SnowflakeKeyPairCredentials CreateSnowflakeKeyPairCredentials(TomlTable table, string username, int? connectionTimeout)
	{
		object value;
		string text = ((!table.TryGetValue("private_key_passphrase", out value)) ? GetPassKey() : value?.ToString());
		if (text == null)
		{
			text = string.Empty;
		}
		object value2;
		object value3;
		object value4;
		object value5;
		object value6;
		object value7;
		object value8;
		object value9;
		return new SnowflakeKeyPairCredentials
		{
			Username = username,
			ConnectionTimeout = connectionTimeout,
			Account = ((!table.TryGetValue("account", out value2)) ? string.Empty : (value2?.ToString() ?? string.Empty)),
			PrivateKeyPath = ((!table.TryGetValue("private_key_file", out value3)) ? string.Empty : (value3?.ToString() ?? string.Empty)),
			PrivateKeyPassphrase = text,
			Warehouse = ((!table.TryGetValue("warehouse", out value4)) ? null : value4?.ToString()),
			Database = ((!table.TryGetValue("database", out value5)) ? null : value5?.ToString()),
			Schema = ((!table.TryGetValue("schema", out value6)) ? null : value6?.ToString()),
			Role = ((!table.TryGetValue("role", out value7)) ? null : value7?.ToString()),
			Host = ((!table.TryGetValue("host", out value8)) ? null : value8?.ToString()),
			Port = ((!table.TryGetValue("port", out value9)) ? null : value9?.ToString())
		};
	}
}
