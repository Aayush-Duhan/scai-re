using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Snowflake.SnowConvert.Jobs.Services.ConversionSettings.Models;

namespace Snowflake.SnowConvert.Cli.Services.DynamicSettings;

public class IntSettingHandler : SettingHandler
{
	public IntSettingHandler(Setting schema)
		: base(schema)
	{
	}

	public override bool Validate(List<string> values, [MaybeNullWhen(true)] out string error)
	{
		if (values.Count != 1)
		{
			error = "Option '--" + base.Schema.CliLongName + "' requires exactly one integer value.";
			return false;
		}
		if (!int.TryParse(values[0], out var result))
		{
			error = $"Option '--{base.Schema.CliLongName}' requires an integer value. Got: '{values[0]}'";
			return false;
		}
		if (base.Schema.MinValue.HasValue && (double)result < base.Schema.MinValue)
		{
			error = $"Value for '--{base.Schema.CliLongName}' must be at least {base.Schema.MinValue}.";
			return false;
		}
		if (base.Schema.MaxValue.HasValue && (double)result > base.Schema.MaxValue)
		{
			error = $"Value for '--{base.Schema.CliLongName}' must be at most {base.Schema.MaxValue}.";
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
