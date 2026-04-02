using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Threading.Tasks;
using Tomlyn.Model;

namespace Snowflake.SnowConvert.Jobs.Services.Credentials.Models;

[ExcludeFromCodeCoverage]
public class RedshiftStandardCredentials : BaseRedshiftCredentials
{
	public override RedshiftAuthMethod AuthMethod => RedshiftAuthMethod.Standard;

	public required string Host { get; set; }

	public required string Database { get; set; }

	public required string Port { get; set; }

	[Secret]
	public required string Password { get; set; }

	public override Task<string> ToConnectionString()
	{
		StringBuilder stringBuilder2;
		StringBuilder stringBuilder = (stringBuilder2 = new StringBuilder());
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(6, 1, stringBuilder2);
		handler.AppendLiteral("Host=");
		handler.AppendFormatted(Host);
		handler.AppendLiteral(";");
		stringBuilder3.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(10, 1, stringBuilder2);
		handler.AppendLiteral("Database=");
		handler.AppendFormatted(Database);
		handler.AppendLiteral(";");
		stringBuilder4.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(10, 1, stringBuilder2);
		handler.AppendLiteral("Username=");
		handler.AppendFormatted(base.Username);
		handler.AppendLiteral(";");
		stringBuilder5.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(10, 1, stringBuilder2);
		handler.AppendLiteral("Password=");
		handler.AppendFormatted(Password);
		handler.AppendLiteral(";");
		stringBuilder6.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(6, 1, stringBuilder2);
		handler.AppendLiteral("Port=");
		handler.AppendFormatted(string.IsNullOrWhiteSpace(Port) ? "5439" : Port);
		handler.AppendLiteral(";");
		stringBuilder7.Append(ref handler);
		return Task.FromResult(stringBuilder.ToString());
	}

	public override TomlTable ToToml()
	{
		TomlTable tomlTable = BuildBaseToml();
		tomlTable["auth_method"] = RedshiftAuthMethod.Standard.GetEnumMemberValue();
		tomlTable["host"] = Host;
		tomlTable["port"] = (string.IsNullOrWhiteSpace(Port) ? "5439" : Port);
		tomlTable["database"] = Database;
		tomlTable["password"] = Password;
		return tomlTable;
	}
}
