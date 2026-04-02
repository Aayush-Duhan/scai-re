using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Newtonsoft.Json.Linq;
using Snowflake.SnowConvert.Jobs.Services.ConversionSettings.Models;

namespace Snowflake.SnowConvert.Cli.Services.DynamicSettings;

public class ChoiceSettingHandler : SettingHandler
{
	private const string Separator = "<|>";

	public ChoiceSettingHandler(Setting schema)
		: base(schema)
	{
	}

	public override bool Validate(List<string> values, [MaybeNullWhen(true)] out string error)
	{
		if (base.Schema.AllowsMultipleChoices != true && values.Count > 1)
		{
			error = "Option '--" + base.Schema.CliLongName + "' does not allow multiple values.";
			return false;
		}
		if (values.Count == 0)
		{
			error = "Option '--" + base.Schema.CliLongName + "' requires a value.";
			return false;
		}
		if (base.Schema.Options != null && base.Schema.Options.Count > 0)
		{
			foreach (string value2 in values)
			{
				if (!base.Schema.Options.Contains(value2))
				{
					string value = string.Join(", ", base.Schema.Options);
					error = $"Invalid value '{value2}' for '--{base.Schema.CliLongName}'. Valid options: {value}";
					return false;
				}
			}
		}
		error = null;
		return true;
	}

	public override void Apply(List<string> values, Dictionary<string, string> parameters)
	{
		parameters[base.Schema.EngineName] = string.Join("<|>", values);
	}

	public override void ApplyDefault(Dictionary<string, string> parameters)
	{
		if (base.Schema.DefaultValue == null)
		{
			return;
		}
		if (base.Schema.DefaultValue is JArray source)
		{
			parameters[base.Schema.EngineName] = string.Join("<|>", source.Select((JToken x) => x.ToString()));
		}
		else
		{
			parameters[base.Schema.EngineName] = base.Schema.DefaultValue.ToString();
		}
	}
}
