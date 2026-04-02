using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Newtonsoft.Json.Linq;
using Snowflake.SnowConvert.Jobs.Services.ConversionSettings.Models;

namespace Snowflake.SnowConvert.Cli.Services.DynamicSettings;

public class ListSettingHandler : SettingHandler
{
	private const string Separator = "<|>";

	public ListSettingHandler(Setting schema)
		: base(schema)
	{
	}

	public override bool Validate(List<string> values, [MaybeNullWhen(true)] out string error)
	{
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
