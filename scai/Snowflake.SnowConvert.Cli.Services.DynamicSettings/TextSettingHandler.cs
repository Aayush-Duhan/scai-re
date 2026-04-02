using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using Snowflake.SnowConvert.Jobs.Services.ConversionSettings.Models;

namespace Snowflake.SnowConvert.Cli.Services.DynamicSettings;

public class TextSettingHandler : SettingHandler
{
	public TextSettingHandler(Setting schema)
		: base(schema)
	{
	}

	public override bool Validate(List<string> values, [MaybeNullWhen(true)] out string error)
	{
		if (values.Count != 1)
		{
			error = "Option '--" + base.Schema.CliLongName + "' requires exactly one value.";
			return false;
		}
		if (!string.IsNullOrEmpty(base.Schema.Regex) && !new Regex(base.Schema.Regex).IsMatch(values[0]))
		{
			error = $"Value '{values[0]}' for '--{base.Schema.CliLongName}' does not match the required format.";
			return false;
		}
		error = null;
		return true;
	}

	public override void Apply(List<string> values, Dictionary<string, string> parameters)
	{
		parameters[base.Schema.EngineName] = values[0];
	}

	public override void ApplyDefault(Dictionary<string, string> parameters)
	{
		if (base.Schema.DefaultValue != null)
		{
			parameters[base.Schema.EngineName] = base.Schema.DefaultValue.ToString();
		}
	}
}
