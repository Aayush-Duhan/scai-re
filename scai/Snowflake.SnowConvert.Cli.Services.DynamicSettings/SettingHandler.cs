using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Snowflake.SnowConvert.Jobs.Services.ConversionSettings.Models;

namespace Snowflake.SnowConvert.Cli.Services.DynamicSettings;

public abstract class SettingHandler
{
	public Setting Schema { get; }

	protected SettingHandler(Setting schema)
	{
		Schema = schema ?? throw new ArgumentNullException("schema");
	}

	public abstract bool Validate(List<string> values, [MaybeNullWhen(true)] out string error);

	public abstract void Apply(List<string> values, Dictionary<string, string> parameters);

	public abstract void ApplyDefault(Dictionary<string, string> parameters);

	public void ApplyDefaultIfMissing(Dictionary<string, string> parameters)
	{
		if (!parameters.ContainsKey(Schema.EngineName))
		{
			ApplyDefault(parameters);
		}
	}

	public static SettingHandler Create(Setting setting)
	{
		return setting.Kind switch
		{
			SettingKind.Boolean => new BooleanSettingHandler(setting), 
			SettingKind.Choice => new ChoiceSettingHandler(setting), 
			SettingKind.Int => new IntSettingHandler(setting), 
			SettingKind.Float => new FloatSettingHandler(setting), 
			SettingKind.Text => new TextSettingHandler(setting), 
			SettingKind.List => new ListSettingHandler(setting), 
			SettingKind.File => new FileSettingHandler(setting), 
			_ => throw new NotSupportedException($"Unknown setting kind: {setting.Kind}"), 
		};
	}
}
