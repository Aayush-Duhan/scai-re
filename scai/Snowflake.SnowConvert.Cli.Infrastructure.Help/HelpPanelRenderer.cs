using System.Collections.Generic;
using System.Linq;
using Snowflake.SnowConvert.Cli.Console.Formatting;
using Spectre.Console;

namespace Snowflake.SnowConvert.Cli.Infrastructure.Help;

public static class HelpPanelRenderer
{
	private static string OptionsContent => ConsoleFormatters.Highlight("-h, --help") + "       Show this message and exit\n" + ConsoleFormatters.Highlight("-v, --version") + "    Display version information";

	public static bool TryShowHelp(string[] args)
	{
		var (flag, helpLevel, text) = HelpDetector.Detect(args);
		if (!flag)
		{
			return false;
		}
		switch (helpLevel)
		{
		case HelpLevel.Global:
			ShowGlobalHelp();
			break;
		case HelpLevel.Branch:
			ShowBranchHelp(text);
			break;
		case HelpLevel.Command:
			ShowCommandHelp(text);
			break;
		}
		return true;
	}

	private static void ShowGlobalHelp()
	{
		Grid grid = ConsoleFormatters.CreateGrid();
		AddOverviewPanel(grid, "scai [[OPTIONS]] COMMAND [[ARGS]]...", "SnowConvert AI: CLI tool for accelerated database migration to Snowflake.\n\n" + ConsoleFormatters.Bold("Getting started:") + "\n  1. Create a project:  scai init -n <name> -l <language> -c <connection>\n  2. Add source code:   scai code extract (SqlServer/Redshift)\n                        scai code add -i <path> (other languages)\n  3. Convert:           scai code convert\n\nRun 'scai <command> -h' for detailed help on any command.");
		grid.AddRow(ConsoleFormatters.CreatePanel("Options", OptionsContent));
		string content = FormatCommandList((from e in HelpRegistry.GetGlobalEntries()
			select (Name: e.Name, Description: e.Description)).ToArray());
		grid.AddRow(ConsoleFormatters.CreatePanel("Commands", content));
		AnsiConsole.Write(grid);
	}

	private static void ShowBranchHelp(string branchName)
	{
		HelpRegistry.BranchHelpInfo branch = HelpRegistry.GetBranch(branchName);
		if (branch == null)
		{
			AnsiConsole.MarkupLine(ConsoleFormatters.Highlight("No help available for branch: " + branchName, AnsiColor.Yellow));
			return;
		}
		Grid grid = ConsoleFormatters.CreateGrid();
		AddOverviewPanel(grid, "scai " + branchName + " [[OPTIONS]] COMMAND [[ARGS]]...", branch.Description);
		grid.AddRow(ConsoleFormatters.CreatePanel("Options", OptionsContent));
		string text = BuildBranchCommandsContent(branchName, branch.Commands);
		if (!string.IsNullOrEmpty(text))
		{
			grid.AddRow(ConsoleFormatters.CreatePanel("Commands", text));
		}
		AnsiConsole.Write(grid);
	}

	private static string BuildBranchCommandsContent(string branchName, string[] commandNames)
	{
		List<string> list = new List<string>();
		int totalWidth = commandNames.Max((string c) => c.Length);
		foreach (string text in commandNames)
		{
			HelpRegistry.CommandHelpInfo command = HelpRegistry.GetCommand(HelpRegistry.BuildCommandPath(branchName, text));
			if (!(command == null))
			{
				string text2 = text.PadRight(totalWidth);
				list.Add(ConsoleFormatters.Highlight(text2) + "  " + command.BriefDescription);
			}
		}
		return string.Join("\n", list);
	}

	private static void ShowCommandHelp(string commandPath)
	{
		HelpRegistry.CommandHelpInfo command = HelpRegistry.GetCommand(commandPath);
		if (command == null)
		{
			AnsiConsole.MarkupLine(ConsoleFormatters.Highlight("No help available for command: " + commandPath, AnsiColor.Yellow));
			return;
		}
		Grid grid = ConsoleFormatters.CreateGrid();
		AddOverviewPanel(grid, "scai " + command.Usage, command.Description);
		string text = HelpReflector.BuildOptionsFromSettings(command.SettingsType, "ShowHelp");
		if (!string.IsNullOrEmpty(text))
		{
			AddOptionsPanel(grid, text);
		}
		if (command.Examples.Any())
		{
			string content = HelpReflector.FormatExamples(command.Examples);
			AddExamplesPanel(grid, content);
		}
		AnsiConsole.Write(grid);
	}

	public static void AddOptionsPanel(Grid grid, params (string Key, string Value)[] options)
	{
		string content = string.Join("\n", options.Select(((string Key, string Value) o) => ConsoleFormatters.Highlight(o.Key) + "  " + o.Value));
		grid.AddRow(ConsoleFormatters.CreatePanel("Options", content));
	}

	public static void AddOptionsPanel(Grid grid, string content)
	{
		grid.AddRow(ConsoleFormatters.CreatePanel("Options", content));
	}

	public static void AddExamplesPanel(Grid grid, params (string Description, string Command)[] examples)
	{
		string content = HelpReflector.FormatExamples(examples);
		grid.AddRow(ConsoleFormatters.CreatePanel("Examples", content));
	}

	public static void AddExamplesPanel(Grid grid, string content)
	{
		grid.AddRow(ConsoleFormatters.CreatePanel("Examples", content));
	}

	public static void AddOverviewPanel(Grid grid, string usage, string description)
	{
		string content = ConsoleFormatters.Bold(ConsoleFormatters.Highlight("Usage:", AnsiColor.Olive) + " " + usage, noEscape: true) + "\n\n" + description;
		grid.AddRow(ConsoleFormatters.CreatePanel("Overview", content));
	}

	private static string FormatCommandList(params (string Command, string Description)[] entries)
	{
		if (entries.Length == 0)
		{
			return string.Empty;
		}
		int maxCommandLength = entries.Max(((string Command, string Description) entry) => entry.Command.Length);
		return string.Join("\n", entries.Select(((string Command, string Description) entry) => ConsoleFormatters.Highlight(entry.Command.PadRight(maxCommandLength)) + "  " + entry.Description));
	}
}
