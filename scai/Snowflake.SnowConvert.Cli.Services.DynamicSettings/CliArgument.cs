using System.Collections.Generic;

namespace Snowflake.SnowConvert.Cli.Services.DynamicSettings;

public class CliArgument
{
	public string Name { get; set; } = string.Empty;

	public List<string> Values { get; set; } = new List<string>();
}
