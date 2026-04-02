using System.Collections.Generic;
using Tomlyn.Model;

namespace Snowflake.SnowConvert.Jobs.Services.Credentials.Models;

public class ConnectionsTomlModel : IConnectionsTomlBaseModel, ITomlModel
{
	public TomlTable Connections { get; set; } = new TomlTable();

	public void FromTomlTable(TomlTable root)
	{
		TomlTable tomlTable = new TomlTable();
		foreach (KeyValuePair<string, object> item in root)
		{
			if (item.Value is TomlTable value)
			{
				tomlTable[item.Key] = value;
			}
		}
		Connections = tomlTable;
	}

	public TomlTable ToTomlTable()
	{
		return Connections;
	}
}
