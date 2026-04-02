using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.Git;

[ExcludeFromCodeCoverage]
public class GitEnableSettings : CommandSettings
{
	[CommandOption("-b|--baseline-branch", false)]
	[Description("Name of the baseline branch for conversion results")]
	[DefaultValue("baseline")]
	public string BaselineBranch { get; set; } = "baseline";
}
