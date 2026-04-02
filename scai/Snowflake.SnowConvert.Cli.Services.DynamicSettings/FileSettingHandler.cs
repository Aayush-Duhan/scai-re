using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using Snowflake.SnowConvert.Jobs.Services.ConversionSettings.Models;

namespace Snowflake.SnowConvert.Cli.Services.DynamicSettings;

public class FileSettingHandler : SettingHandler
{
	private const string FileTextKind = "file";

	private const string DirectoryTextKind = "directory";

	public FileSettingHandler(Setting schema)
		: base(schema)
	{
	}

	public override bool Validate(List<string> values, [MaybeNullWhen(true)] out string error)
	{
		if (values.Count != 1)
		{
			error = "Option '--" + base.Schema.CliLongName + "' requires exactly one path value.";
			return false;
		}
		string text = values[0];
		string text2 = base.Schema.TextKind?.ToLower();
		if (!(text2 == "file"))
		{
			if (text2 == "directory" && !Directory.Exists(text))
			{
				error = $"Directory not found for '--{base.Schema.CliLongName}': '{text}'";
				return false;
			}
		}
		else if (!File.Exists(text))
		{
			error = $"File not found for '--{base.Schema.CliLongName}': '{text}'";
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
