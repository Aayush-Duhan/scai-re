using Tomlyn.Model;

namespace Snowflake.SnowConvert.Jobs.Services.Credentials.Models;

public class ConfigTomlModel : IConnectionsTomlBaseModel, ITomlModel
{
	private const string ConnectionsSectionKey = "connections";

	private const string DefaultConnectionNameKey = "default_connection_name";

	public string? DefaultConnectionName { get; set; }

	public TomlTable Connections { get; set; } = new TomlTable();

	public void FromTomlTable(TomlTable root)
	{
		if (root.TryGetValue("default_connection_name", out object value) && value is string defaultConnectionName)
		{
			DefaultConnectionName = defaultConnectionName;
		}
		else
		{
			DefaultConnectionName = null;
		}
		if (root.TryGetValue("connections", out object value2) && value2 is TomlTable connections)
		{
			Connections = connections;
		}
		else
		{
			Connections = new TomlTable();
		}
	}

	public TomlTable ToTomlTable()
	{
		TomlTable tomlTable = new TomlTable();
		if (!string.IsNullOrEmpty(DefaultConnectionName))
		{
			tomlTable["default_connection_name"] = DefaultConnectionName;
		}
		tomlTable["connections"] = Connections;
		return tomlTable;
	}
}
