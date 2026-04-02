using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Snowflake.SnowConvert.Jobs.Services.ConversionSettings.Models;

namespace Snowflake.SnowConvert.Cli.Services.DynamicSettings;

public class BooleanSettingHandler : SettingHandler
{
	public BooleanSettingHandler(Setting schema)
		: base(schema)
	{
	}

	public override bool Validate(List<string> values, [MaybeNullWhen(true)] out string error)
	{
		if (values.Count > 0)
		{
			error = "Option '--" + base.Schema.CliLongName + "' is a flag and does not accept a value.";
			return false;
		}
		error = null;
		return true;
	}

	public override void Apply(List<string> values, Dictionary<string, string> parameters)
	{
		parameters[base.Schema.EngineName] = "True";
	}

	public override void ApplyDefault(Dictionary<string, string> parameters)
	{
		string value = base.Schema.DefaultValue?.ToString() ?? "False";
		parameters[base.Schema.EngineName] = value;
	}
}
