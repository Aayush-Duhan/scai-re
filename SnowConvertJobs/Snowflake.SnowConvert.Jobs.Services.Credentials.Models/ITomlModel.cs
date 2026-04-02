using Tomlyn.Model;

namespace Snowflake.SnowConvert.Jobs.Services.Credentials.Models;

public interface ITomlModel
{
	void FromTomlTable(TomlTable root);

	TomlTable ToTomlTable();
}
