using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Newtonsoft.Json.Linq;
using Snowflake.SnowConvert.Cli.Console.Formatting;
using Snowflake.SnowConvert.Jobs.Services.ConversionSettings.Models;
using Spectre.Console;

namespace Snowflake.SnowConvert.Cli.Services.DynamicSettings;

public class DynamicSettingsInterpreter
{
	private static readonly HashSet<string> ReservedArguments = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "-i", "--input", "-o", "--output", "-l", "--list-settings", "-h", "--help" };

	private readonly Dictionary<string, SettingHandler> _handlersByLongName = new Dictionary<string, SettingHandler>(StringComparer.OrdinalIgnoreCase);

	private readonly Dictionary<string, SettingHandler> _handlersByShortName = new Dictionary<string, SettingHandler>(StringComparer.OrdinalIgnoreCase);

	private readonly string _sourceDialect;

	private IEnumerable<SettingHandler> AllHandlers => _handlersByLongName.Values;

	public DynamicSettingsInterpreter(SettingsSchema schema, string sourceDialect)
	{
		_sourceDialect = sourceDialect;
		LoadSettingsFromSchema(schema);
	}

	private void LoadSettingsFromSchema(SettingsSchema schema)
	{
		foreach (Setting item in schema)
		{
			if (item.IsCustom && !item.IsOnlyCLI)
			{
				continue;
			}
			string text = item.CliLongName?.Trim();
			if (string.IsNullOrEmpty(text))
			{
				throw new InvalidOperationException("Setting '" + item.EngineName + "' must have a CLI long name.");
			}
			SettingHandler handler = SettingHandler.Create(item);
			string key = "--" + text;
			RegisterHandler(_handlersByLongName, key, handler, item.EngineName);
			string text2 = item.CliShortName?.Trim();
			if (!string.IsNullOrEmpty(text2))
			{
				string text3 = "-" + text2;
				if (_handlersByLongName.ContainsKey(text3))
				{
					throw new InvalidOperationException($"Short alias '{text3}' for '{item.EngineName}' collides with an existing long name.");
				}
				RegisterHandler(_handlersByShortName, text3, handler, item.EngineName);
			}
		}
	}

	private static void RegisterHandler(Dictionary<string, SettingHandler> handlers, string key, SettingHandler handler, string settingName)
	{
		if (handlers.ContainsKey(key))
		{
			throw new InvalidOperationException($"Duplicate CLI alias '{key}' detected for setting '{settingName}'.");
		}
		handlers[key] = handler;
	}

	public bool TranslateToAdditionalParameters(List<CliArgument> arguments, [MaybeNullWhen(false)] out Dictionary<string, string> additionalParameters, [MaybeNullWhen(true)] out string error)
	{
		additionalParameters = new Dictionary<string, string>();
		foreach (CliArgument argument in arguments)
		{
			if (!TryApplyArgument(argument, additionalParameters, out error))
			{
				return false;
			}
		}
		error = null;
		return true;
	}

	private bool TryApplyArgument(CliArgument argument, Dictionary<string, string> additionalParameters, [MaybeNullWhen(true)] out string error)
	{
		string text = argument.Name?.Trim();
		if (string.IsNullOrEmpty(text))
		{
			error = "Empty argument name encountered.";
			return false;
		}
		if (ReservedArguments.Contains(text))
		{
			error = null;
			return true;
		}
		if (!FindHandler(text, out SettingHandler handler, out error))
		{
			return false;
		}
		if (!handler.Validate(argument.Values, out error))
		{
			return false;
		}
		handler.Apply(argument.Values, additionalParameters);
		error = null;
		return true;
	}

	private bool FindHandler(string argName, [MaybeNullWhen(false)] out SettingHandler handler, [MaybeNullWhen(true)] out string error)
	{
		bool num = argName.StartsWith("--", StringComparison.Ordinal);
		bool flag = !num && argName.StartsWith("-", StringComparison.Ordinal);
		Dictionary<string, SettingHandler> dictionary = (num ? _handlersByLongName : (flag ? _handlersByShortName : null));
		if (dictionary != null && dictionary.TryGetValue(argName, out handler))
		{
			error = null;
			return true;
		}
		error = "Unrecognized option: '" + argName + "'. Use '--list-settings' to see available options.";
		handler = null;
		return false;
	}

	public void AddDefaultValues(Dictionary<string, string> additionalParameters)
	{
		foreach (SettingHandler item in AllHandlers.Where((SettingHandler h) => h.Schema.Optional))
		{
			item.ApplyDefaultIfMissing(additionalParameters);
		}
	}

	public bool HasAllRequiredOptions(Dictionary<string, string> additionalParameters, [MaybeNullWhen(true)] out string error)
	{
		foreach (SettingHandler item in AllHandlers.Where((SettingHandler h) => !h.Schema.Optional))
		{
			if (!additionalParameters.ContainsKey(item.Schema.EngineName))
			{
				error = "Required option '--" + item.Schema.CliLongName + "' is missing.";
				return false;
			}
		}
		error = null;
		return true;
	}

	public void AddOptionsToGrid(Grid grid)
	{
		foreach (IGrouping<string, SettingHandler> item in from h in AllHandlers
			where !h.Schema.Hidden
			group h by h.Schema.Group ?? "General" into g
			orderby g.Key
			select g)
		{
			string content = BuildGroupContent(item);
			grid.AddRow(ConsoleFormatters.CreatePanel(item.Key, content));
		}
	}

	private static string BuildGroupContent(IGrouping<string, SettingHandler> group)
	{
		List<string> list = new List<string>();
		foreach (SettingHandler item in group.OrderBy((SettingHandler h) => h.Schema.CliLongName))
		{
			Setting schema = item.Schema;
			string text = ((!string.IsNullOrEmpty(schema.CliShortName)) ? ("-" + schema.CliShortName + "  ") : "    ");
			string text2 = (schema.Optional ? "" : " [yellow](Required)[/]");
			list.Add(ConsoleFormatters.Highlight(text + "--" + schema.CliLongName) + text2);
			if (!string.IsNullOrEmpty(schema.HelpText))
			{
				list.Add("    [default]" + Markup.Escape(schema.HelpText) + "[/]");
			}
			AppendTypeSpecificHelp(list, schema);
			list.Add(string.Empty);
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

	private static void AppendTypeSpecificHelp(List<string> lines, Setting setting)
	{
		switch (setting.Kind)
		{
		case SettingKind.Choice:
			if (setting.Options != null && setting.Options.Count > 0)
			{
				bool valueOrDefault = setting.AllowsMultipleChoices == true;
				string text2 = string.Join(", ", setting.Options.Select(Markup.Escape));
				lines.Add("    [dim]Options:[/] [default]" + text2 + "[/]" + (valueOrDefault ? " [dim](multiple allowed)[/]" : ""));
			}
			break;
		case SettingKind.Int:
		case SettingKind.Float:
			if (setting.MinValue.HasValue || setting.MaxValue.HasValue)
			{
				string text = (setting.MinValue?.ToString() ?? "...") + " to " + (setting.MaxValue?.ToString() ?? "...");
				lines.Add("    [dim]Range:[/] [default]" + text + "[/]");
			}
			break;
		}
		string text3 = FormatDefaultValue(setting.DefaultValue);
		if (text3 != null)
		{
			lines.Add("    [dim]Default:[/] [default]" + text3 + "[/]");
		}
	}

	private static string? FormatDefaultValue(object? defaultValue)
	{
		if (defaultValue == null)
		{
			return null;
		}
		if (defaultValue is JArray source)
		{
			return string.Join(", ", source.Select((JToken x) => Markup.Escape(x.ToString())));
		}
		return Markup.Escape(defaultValue.ToString() ?? string.Empty);
	}
}
