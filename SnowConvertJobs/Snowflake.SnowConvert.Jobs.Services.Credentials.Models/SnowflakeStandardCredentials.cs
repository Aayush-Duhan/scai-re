using System.Text;
using System.Threading.Tasks;
using Tomlyn.Model;

namespace Snowflake.SnowConvert.Jobs.Services.Credentials.Models;

public class SnowflakeStandardCredentials : BaseSnowflakeCredentials
{
	public override SnowflakeAuthMethod AuthMethod => SnowflakeAuthMethod.Standard;

	protected override string AuthenticatorForConnectionString => SnowflakeAuthMethod.Standard.GetEnumMemberValue();

	[Secret]
	public required string Password { get; set; }

	public override Task<string> ToConnectionString()
	{
		string value = Password.Trim();
		StringBuilder stringBuilder = BuildBaseConnectionString();
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(10, 1, stringBuilder);
		handler.AppendLiteral("password=");
		handler.AppendFormatted(value);
		handler.AppendLiteral(";");
		return Task.FromResult(stringBuilder.Append(ref handler).ToString());
	}

	public override TomlTable ToToml()
	{
		TomlTable tomlTable = BuildBaseToml();
		tomlTable["authenticator"] = SnowflakeAuthMethod.Standard.GetEnumMemberValue();
		tomlTable["password"] = Password;
		return tomlTable;
	}
}
