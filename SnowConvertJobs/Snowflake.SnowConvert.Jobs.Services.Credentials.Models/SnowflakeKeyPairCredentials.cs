using System.Text;
using System.Threading.Tasks;
using Tomlyn.Model;

namespace Snowflake.SnowConvert.Jobs.Services.Credentials.Models;

public class SnowflakeKeyPairCredentials : BaseSnowflakeCredentials
{
	public override SnowflakeAuthMethod AuthMethod => SnowflakeAuthMethod.KeyPair;

	protected override string AuthenticatorForConnectionString => SnowflakeAuthMethod.KeyPair.GetEnumMemberValue();

	public required string PrivateKeyPath { get; set; }

	[Secret]
	public required string PrivateKeyPassphrase { get; set; }

	public override Task<string> ToConnectionString()
	{
		string value = PrivateKeyPath.Trim();
		string value2 = PrivateKeyPassphrase.Trim();
		StringBuilder stringBuilder = BuildBaseConnectionString();
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(18, 1, stringBuilder);
		handler.AppendLiteral("private_key_file=");
		handler.AppendFormatted(value);
		handler.AppendLiteral(";");
		StringBuilder stringBuilder2 = stringBuilder.Append(ref handler);
		StringBuilder.AppendInterpolatedStringHandler handler2 = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder2);
		handler2.AppendLiteral("private_key_passphrase=");
		handler2.AppendFormatted(value2);
		handler2.AppendLiteral(";");
		return Task.FromResult(stringBuilder2.Append(ref handler2).ToString());
	}

	public override TomlTable ToToml()
	{
		TomlTable tomlTable = BuildBaseToml();
		tomlTable["authenticator"] = SnowflakeAuthMethod.KeyPair.GetEnumMemberValue();
		tomlTable["private_key_file"] = PrivateKeyPath;
		tomlTable["private_key_passphrase"] = PrivateKeyPassphrase;
		return tomlTable;
	}
}
