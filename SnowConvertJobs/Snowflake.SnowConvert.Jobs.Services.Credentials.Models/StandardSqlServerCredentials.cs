using System.Text;
using System.Threading.Tasks;
using Tomlyn.Model;

namespace Snowflake.SnowConvert.Jobs.Services.Credentials.Models;

public class StandardSqlServerCredentials : BaseSqlServerCredentials
{
	public override SqlServerAuthMethod AuthMethod => SqlServerAuthMethod.Standard;

	[Secret]
	public required string Password { get; set; }

	public override Task<string> ToConnectionString()
	{
		StringBuilder stringBuilder2;
		StringBuilder stringBuilder = (stringBuilder2 = BuildBaseConnectionString());
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(19, 2, stringBuilder2);
		handler.AppendLiteral("User ID=");
		handler.AppendFormatted(base.Username);
		handler.AppendLiteral(";Password=");
		handler.AppendFormatted(Password);
		handler.AppendLiteral(";");
		stringBuilder2.Append(ref handler);
		return Task.FromResult(stringBuilder.ToString());
	}

	public override TomlTable ToToml()
	{
		TomlTable tomlTable = BuildBaseToml();
		tomlTable["auth_method"] = SqlServerAuthMethod.Standard.GetEnumMemberValue();
		tomlTable["password"] = Password;
		return tomlTable;
	}
}
