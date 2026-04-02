using System.Linq;

namespace Snowflake.SnowConvert.Cli.Infrastructure.Help;

public static class HelpDetector
{
	private static readonly string[] Branches = new string[11]
	{
		"code", "data", "project", "connection", "git", "state", "ai-convert", "etl-ai-convert", "license", "object-selector",
		"terms"
	};

	private static readonly string[] RootCommands = new string[1] { "init" };

	private static readonly string[] BranchesWithDefaultCommand = new string[1] { "terms" };

	public static (bool IsHelp, HelpLevel Level, string? Target) Detect(string[] args)
	{
		HelpLevel helpLevel = DetectLevel(args);
		return helpLevel switch
		{
			HelpLevel.Global => (IsHelp: true, Level: helpLevel, Target: null), 
			HelpLevel.Branch => (IsHelp: true, Level: helpLevel, Target: args[0]), 
			HelpLevel.Command => (IsHelp: true, Level: helpLevel, Target: GetCommandTarget(args)), 
			_ => (IsHelp: false, Level: HelpLevel.None, Target: null), 
		};
	}

	public static bool IsHelpFlag(string arg)
	{
		switch (arg)
		{
		case "--help":
		case "-h":
		case "-help":
			return true;
		default:
			return false;
		}
	}

	private static string GetCommandTarget(string[] args)
	{
		if (RootCommands.Contains(args[0]))
		{
			return args[0];
		}
		return HelpRegistry.BuildCommandPath(args[0], args[1]);
	}

	private static HelpLevel DetectLevel(string[] args)
	{
		if (args.Length == 0 || (args.Length == 1 && IsHelpFlag(args[0])) || (args.Length >= 1 && IsHelpFlag(args[0])))
		{
			return HelpLevel.Global;
		}
		if (args.Length == 1 && Branches.Contains(args[0]) && !BranchesWithDefaultCommand.Contains(args[0]))
		{
			return HelpLevel.Branch;
		}
		if (args.Length == 2 && IsHelpFlag(args[1]) && Branches.Contains(args[0]))
		{
			return HelpLevel.Branch;
		}
		if (args.Length >= 2 && IsHelpFlag(args[^1]))
		{
			if (HelpRegistry.BuildCommandPath(args[0], args[1]) == HelpRegistry.BuildCommandPath("code", "convert"))
			{
				return HelpLevel.None;
			}
			return HelpLevel.Command;
		}
		return HelpLevel.None;
	}
}
