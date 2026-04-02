using System.Text;
using System.Threading.Tasks;
using Tomlyn.Model;

namespace Snowflake.SnowConvert.Jobs.Services.Credentials.Models;

public class SnowflakePatCredentials : BaseSnowflakeCredentials
{
	public override SnowflakeAuthMethod AuthMethod => SnowflakeAuthMethod.ProgrammaticAccessToken;

	protected override string AuthenticatorForConnectionString => SnowflakeAuthMethod.ProgrammaticAccessToken.GetEnumMemberValue();

	[Secret]
	public required string Pat { get; set; }

	public override Task<string> ToConnectionString()
	{
		string value = Pat.Trim();
		StringBuilder stringBuilder = BuildBaseConnectionString();
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(7, 1, stringBuilder);
		handler.AppendLiteral("token=");
		handler.AppendFormatted(value);
		handler.AppendLiteral(";");
		return Task.FromResult(stringBuilder.Append(ref handler).ToString());
	}

	public override TomlTable ToToml()
	{
		TomlTable tomlTable = BuildBaseToml();
		tomlTable["authenticator"] = SnowflakeAuthMethod.ProgrammaticAccessToken.GetEnumMemberValue();
		tomlTable["token"] = Pat;
		return tomlTable;
	}
}
