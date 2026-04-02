using System.Linq;

namespace Snowflake.SnowConvert.Cli.Commands.AiVerification;

public static class InteractiveChoiceExtensions
{
	public static string GetShortcut(this InteractiveChoice choice)
	{
		return choice switch
		{
			InteractiveChoice.Diff => "d", 
			InteractiveChoice.Verify => "v", 
			InteractiveChoice.Accept => "a", 
			InteractiveChoice.Skip => "s", 
			InteractiveChoice.Quit => "q", 
			_ => "", 
		};
	}

	public static string GetDescription(this InteractiveChoice choice)
	{
		return choice switch
		{
			InteractiveChoice.Diff => "Open diff tool to compare", 
			InteractiveChoice.Verify => "Mark as verified (you applied changes manually)", 
			InteractiveChoice.Accept => "Overwrite converted file with AI fix", 
			InteractiveChoice.Skip => "Decide later", 
			InteractiveChoice.Quit => "Exit (progress is saved)", 
			_ => "", 
		};
	}

	public static InteractiveChoice Parse(string input)
	{
		if (input != null)
		{
			switch (input.Length)
			{
			case 1:
				switch (input[0])
				{
				case 'c':
				case 'd':
					break;
				case 'v':
					goto IL_011f;
				case 'a':
					goto IL_0123;
				case 's':
					goto IL_0127;
				case 'q':
					goto IL_012b;
				default:
					goto end_IL_0010;
				}
				goto IL_011b;
			case 4:
			{
				char c = input[0];
				if (c != 'd')
				{
					if (c != 'q')
					{
						if (c != 's' || !(input == "skip"))
						{
							break;
						}
						goto IL_0127;
					}
					if (!(input == "quit"))
					{
						break;
					}
					goto IL_012b;
				}
				if (!(input == "diff"))
				{
					break;
				}
				goto IL_011b;
			}
			case 6:
			{
				char c = input[0];
				if (c != 'a')
				{
					if (c != 'v' || !(input == "verify"))
					{
						break;
					}
					goto IL_011f;
				}
				if (!(input == "accept"))
				{
					break;
				}
				goto IL_0123;
			}
			case 7:
				if (!(input == "compare"))
				{
					break;
				}
				goto IL_011b;
			case 8:
				{
					if (!(input == "verified"))
					{
						break;
					}
					goto IL_011f;
				}
				IL_011f:
				return InteractiveChoice.Verify;
				IL_0127:
				return InteractiveChoice.Skip;
				IL_012b:
				return InteractiveChoice.Quit;
				IL_0123:
				return InteractiveChoice.Accept;
				IL_011b:
				return InteractiveChoice.Diff;
				end_IL_0010:
				break;
			}
		}
		return InteractiveChoice.Invalid;
	}

	public static string GetHelpText()
	{
		InteractiveChoice[] source = new InteractiveChoice[5]
		{
			InteractiveChoice.Diff,
			InteractiveChoice.Verify,
			InteractiveChoice.Accept,
			InteractiveChoice.Skip,
			InteractiveChoice.Quit
		};
		return string.Join("\n", source.Select((InteractiveChoice c) => $"  [[{c.GetShortcut()}]] {c,-6} - {c.GetDescription()}"));
	}
}
