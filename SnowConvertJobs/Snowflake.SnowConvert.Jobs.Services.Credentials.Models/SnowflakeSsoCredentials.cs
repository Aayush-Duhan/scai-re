using System.Text;
using System.Threading.Tasks;
using Tomlyn.Model;

namespace Snowflake.SnowConvert.Jobs.Services.Credentials.Models;

public class SnowflakeSsoCredentials : BaseSnowflakeCredentials
{
	public override SnowflakeAuthMethod AuthMethod => SnowflakeAuthMethod.SingleSignOn;

	protected override string AuthenticatorForConnectionString => SnowflakeAuthMethod.SingleSignOn.GetEnumMemberValue();

	public required string SsoUrl { get; set; }

	public override Task<string> ToConnectionString()
	{
		string value = SsoUrl.Trim();
		StringBuilder stringBuilder = BuildBaseConnectionString();
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder);
		handler.AppendLiteral("sso_url=");
		handler.AppendFormatted(value);
		handler.AppendLiteral(";");
		return Task.FromResult(stringBuilder.Append(ref handler).ToString());
	}

	public override TomlTable ToToml()
	{
		TomlTable tomlTable = BuildBaseToml();
		tomlTable["authenticator"] = SnowflakeAuthMethod.SingleSignOn.GetEnumMemberValue();
		tomlTable["sso_url"] = SsoUrl;
		return tomlTable;
	}
}
