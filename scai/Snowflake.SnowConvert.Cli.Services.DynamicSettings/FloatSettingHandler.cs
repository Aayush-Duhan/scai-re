using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Snowflake.SnowConvert.Jobs.Services.ConversionSettings.Models;

namespace Snowflake.SnowConvert.Cli.Services.DynamicSettings;

public class FloatSettingHandler : SettingHandler
{
	public FloatSettingHandler(Setting schema)
		: base(schema)
	{
	}

	public override bool Validate(List<string> values, [MaybeNullWhen(true)] out string error)
	{
		if (values.Count != 1)
		{
			error = "Option '--" + base.Schema.CliLongName + "' requires exactly one numeric value.";
			return false;
		}
		if (!double.TryParse(values[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			error = $"Option '--{base.Schema.CliLongName}' requires a numeric value. Got: '{values[0]}'";
			return false;
		}
		if (base.Schema.MinValue.HasValue && result < base.Schema.MinValue)
		{
			error = $"Value for '--{base.Schema.CliLongName}' must be at least {base.Schema.MinValue}.";
			return false;
		}
		if (base.Schema.MaxValue.HasValue && result > base.Schema.MaxValue)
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
		if (base.Schema.DefaultValue == null)
		{
			return;
		}
		string empty = string.Empty;
		if (base.Schema.DefaultValue is IFormattable formattable)
		{
			empty = formattable.ToString(null, CultureInfo.InvariantCulture);
			if (empty == null)
			{
				throw new InvalidOperationException("Failed to format default value for --" + base.Schema.CliLongName + " as invariant culture string");
			}
		}
		else
		{
			empty = base.Schema.DefaultValue.ToString();
		}
		parameters[base.Schema.EngineName] = empty;
	}
}
