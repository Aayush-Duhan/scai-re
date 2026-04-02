using System.Text;
using System.Threading.Tasks;
using Tomlyn.Model;

namespace Snowflake.SnowConvert.Jobs.Services.Credentials.Models;

public class WindowsSqlServerCredentials : BaseSqlServerCredentials
{
	public override SqlServerAuthMethod AuthMethod => SqlServerAuthMethod.Windows;

	public override Task<string> ToConnectionString()
	{
		StringBuilder stringBuilder = BuildBaseConnectionString();
		stringBuilder.Append("Integrated Security=SSPI;");
		return Task.FromResult(stringBuilder.ToString());
	}

	public override TomlTable ToToml()
	{
		TomlTable tomlTable = BuildBaseToml();
		tomlTable["auth_method"] = SqlServerAuthMethod.Windows.GetEnumMemberValue();
		return tomlTable;
	}
}
