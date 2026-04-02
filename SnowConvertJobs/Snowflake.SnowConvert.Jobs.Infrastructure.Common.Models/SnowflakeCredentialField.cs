using System;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;

namespace Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;

public class SnowflakeCredentialField
{
	private readonly Func<BaseSnowflakeCredentials, string?> _selector;

	public static readonly SnowflakeCredentialField Account = new SnowflakeCredentialField("account", (BaseSnowflakeCredentials c) => c.Account);

	public static readonly SnowflakeCredentialField Username = new SnowflakeCredentialField("user", (BaseSnowflakeCredentials c) => c.Username);

	public static readonly SnowflakeCredentialField Warehouse = new SnowflakeCredentialField("warehouse", (BaseSnowflakeCredentials c) => c.Warehouse);

	public static readonly SnowflakeCredentialField Database = new SnowflakeCredentialField("database", (BaseSnowflakeCredentials c) => c.Database);

	public static readonly SnowflakeCredentialField Schema = new SnowflakeCredentialField("schema", (BaseSnowflakeCredentials c) => c.Schema);

	public static readonly SnowflakeCredentialField Role = new SnowflakeCredentialField("role", (BaseSnowflakeCredentials c) => c.Role);

	public static readonly SnowflakeCredentialField Host = new SnowflakeCredentialField("host", (BaseSnowflakeCredentials c) => c.Host);

	public static readonly SnowflakeCredentialField Password = new SnowflakeCredentialField("password", (BaseSnowflakeCredentials c) => (!(c is SnowflakeStandardCredentials snowflakeStandardCredentials)) ? null : snowflakeStandardCredentials.Password);

	public static readonly SnowflakeCredentialField Pat = new SnowflakeCredentialField("token", (BaseSnowflakeCredentials c) => (!(c is SnowflakePatCredentials snowflakePatCredentials)) ? null : snowflakePatCredentials.Pat);

	public static readonly SnowflakeCredentialField PrivateKeyPath = new SnowflakeCredentialField("private_key_file", (BaseSnowflakeCredentials c) => (!(c is SnowflakeKeyPairCredentials snowflakeKeyPairCredentials)) ? null : snowflakeKeyPairCredentials.PrivateKeyPath);

	public static readonly SnowflakeCredentialField PrivateKeyPassphrase = new SnowflakeCredentialField("private_key_passphrase", (BaseSnowflakeCredentials c) => (!(c is SnowflakeKeyPairCredentials snowflakeKeyPairCredentials)) ? null : snowflakeKeyPairCredentials.PrivateKeyPassphrase);

	public static readonly SnowflakeCredentialField SsoUrl = new SnowflakeCredentialField("sso_url", (BaseSnowflakeCredentials c) => (!(c is SnowflakeSsoCredentials snowflakeSsoCredentials)) ? null : snowflakeSsoCredentials.SsoUrl);

	public string Name { get; }

	private SnowflakeCredentialField(string tomlKey, Func<BaseSnowflakeCredentials, string?> selector)
	{
		Name = tomlKey;
		_selector = selector;
	}

	public string? GetValue(BaseSnowflakeCredentials credentials)
	{
		return _selector(credentials);
	}

	public override string ToString()
	{
		return Name;
	}
}
