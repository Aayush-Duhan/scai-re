using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.AiVerification;

[ExcludeFromCodeCoverage]
public class AiVerificationAcceptSettings : CommandSettings
{
	[CommandArgument(0, "[JOB_ID]")]
	[Description("The job ID to accept changes for. If omitted, uses the last finished job.")]
	public string? JobId { get; set; }

	[CommandOption("-i|--interactive", false)]
	[Description("Interactive mode: review each code unit one by one with options to accept, verify, or compare.")]
	[DefaultValue(false)]
	public bool Interactive { get; set; }

	[CommandOption("-o|--selector <SELECTOR>", false)]
	[Description("Path to object selector file (YAML). Create with 'scai object-selector create'. If omitted, processes all objects with suggested fixes.")]
	public string? SelectorPath { get; set; }

	[CommandOption("--all", false)]
	[Description("Replace all converted files with their entire AI-fixed versions without prompting.")]
	[DefaultValue(false)]
	public bool All { get; set; }

	[CommandOption("--summary", false)]
	[Description("Show a summary of what would be affected without making any changes. (default)")]
	[DefaultValue(false)]
	public bool Summary { get; set; }

	[CommandOption("--json", false)]
	[Description("Output results in JSON format (for AI agents and automation). Works with --summary.")]
	[DefaultValue(false)]
	public bool Json { get; set; }
}
