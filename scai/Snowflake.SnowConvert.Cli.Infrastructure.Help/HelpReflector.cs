using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using Snowflake.SnowConvert.Cli.Console.Formatting;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Infrastructure.Help;

public static class HelpReflector
{
	public static string BuildOptionsFromSettings(Type settingsType, params string[] excludeProperties)
	{
		HashSet<string> hashSet = new HashSet<string>(excludeProperties, StringComparer.OrdinalIgnoreCase);
		List<string> list = new List<string>();
		PropertyInfo[] properties = settingsType.GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			CommandOptionAttribute customAttribute = propertyInfo.GetCustomAttribute<CommandOptionAttribute>();
			if (customAttribute != null && !hashSet.Contains(propertyInfo.Name))
			{
				string text = BuildOptionSignature(customAttribute);
				list.Add(ConsoleFormatters.Highlight(text));
				string text2 = propertyInfo.GetCustomAttribute<DescriptionAttribute>()?.Description;
				if (!string.IsNullOrEmpty(text2))
				{
					list.Add("    [default]" + Markup.Escape(text2) + "[/]");
				}
				object obj = propertyInfo.GetCustomAttribute<DefaultValueAttribute>()?.Value;
				if (obj != null)
				{
					string text3 = obj.ToString() ?? string.Empty;
					list.Add($"    {ConsoleFormatters.Dim("Default:")} [default]{Markup.Escape(text3)}[/]");
				}
				list.Add(string.Empty);
			}
		}
		if (list.Count > 0)
		{
			if (string.IsNullOrEmpty(list[list.Count - 1]))
			{
				list.RemoveAt(list.Count - 1);
			}
		}
		return string.Join("\n", list);
	}

	private static string BuildOptionSignature(CommandOptionAttribute commandOption)
	{
		List<string> list = new List<string>();
		if (commandOption.ShortNames != null && commandOption.ShortNames.Any())
		{
			list.Add("-" + commandOption.ShortNames.First());
		}
		if (commandOption.LongNames != null && commandOption.LongNames.Any())
		{
			string text = commandOption.LongNames.First();
			list.Add("--" + text);
		}
		string text2 = string.Join(", ", list);
		if (!string.IsNullOrEmpty(commandOption.ValueName))
		{
			text2 = text2 + " <" + commandOption.ValueName + ">";
		}
		return text2;
	}

	public static string FormatExamples(IEnumerable<(string Description, string Command)> examples)
	{
		if (!examples.Any())
		{
			return string.Empty;
		}
		IEnumerable<string> values = examples.Select<(string, string), string>(((string Description, string Command) ex) => $"{ConsoleFormatters.Dim(ex.Description)}\n{ConsoleFormatters.Dim("$")} {ConsoleFormatters.Highlight(ex.Command)}");
		return string.Join("\n\n", values);
	}
}
