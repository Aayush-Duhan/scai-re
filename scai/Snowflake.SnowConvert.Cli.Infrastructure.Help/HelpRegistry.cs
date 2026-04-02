using System;
using System.Collections.Generic;
using System.Linq;

namespace Snowflake.SnowConvert.Cli.Infrastructure.Help;

public static class HelpRegistry
{
	public record CommandHelpInfo(string Description, string BriefDescription, string Usage, IEnumerable<(string Description, string Command)> Examples, Type SettingsType);

	public record BranchHelpInfo(string Description, string[] Commands);

	private static readonly Dictionary<string, CommandHelpInfo> CommandRegistry = new Dictionary<string, CommandHelpInfo>();

	private static readonly Dictionary<string, BranchHelpInfo> BranchRegistry = new Dictionary<string, BranchHelpInfo>();

	private static readonly List<(string Name, string Description)> GlobalEntries = new List<(string, string)>();

	public static void RegisterCommand(string commandPath, CommandHelpInfo help)
	{
		CommandRegistry[commandPath] = help;
	}

	public static CommandHelpInfo? GetCommand(string commandPath)
	{
		if (!CommandRegistry.TryGetValue(commandPath, out CommandHelpInfo value))
		{
			return null;
		}
		return value;
	}

	public static bool ContainsCommand(string commandPath)
	{
		return CommandRegistry.ContainsKey(commandPath);
	}

	public static IReadOnlyCollection<CommandHelpInfo> GetAllCommands()
	{
		return CommandRegistry.Values.ToList().AsReadOnly();
	}

	public static void RegisterBranch(string branchName, BranchHelpInfo help)
	{
		BranchRegistry[branchName] = help;
	}

	public static BranchHelpInfo? GetBranch(string branchName)
	{
		if (!BranchRegistry.TryGetValue(branchName, out BranchHelpInfo value))
		{
			return null;
		}
		return value;
	}

	public static bool ContainsBranch(string branchName)
	{
		return BranchRegistry.ContainsKey(branchName);
	}

	public static IReadOnlyCollection<string> GetAllBranches()
	{
		return BranchRegistry.Keys.ToList().AsReadOnly();
	}

	public static void RegisterGlobalEntry(string name, string description)
	{
		GlobalEntries.Add((name, description));
	}

	public static IReadOnlyList<(string Name, string Description)> GetGlobalEntries()
	{
		return GlobalEntries.AsReadOnly();
	}

	internal static void Clear()
	{
		CommandRegistry.Clear();
		BranchRegistry.Clear();
		GlobalEntries.Clear();
	}

	public static string BuildCommandPath(string branch, string command)
	{
		bool flag = HelpDetector.IsHelpFlag(branch);
		bool flag2 = HelpDetector.IsHelpFlag(command);
		if (flag2 && flag)
		{
			return string.Empty;
		}
		if (flag2)
		{
			return branch;
		}
		if (flag)
		{
			return command;
		}
		return branch + "/" + command;
	}
}
