using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.AiVerification;

[ExcludeFromCodeCoverage]
public class AiVerificationStartSettings : CommandSettings, ISnowflakeConnectionSettings
{
	[CommandOption("-c|--connection <CONNECTION>", false)]
	[Description("Name of the Snowflake connection to use for AI code conversion")]
	public string? Connection { get; set; }

	[CommandOption("-o|--objects <OBJECTS>", false)]
	[Description("Comma-separated list of object names to convert, or 'all' for all objects")]
	[DefaultValue("all")]
	public string Objects { get; set; } = "all";

	[CommandOption("-i|--instructions <PATH>", false)]
	[Description("Path to instructions file with custom AI code conversion configuration")]
	public string? InstructionsFilePath { get; set; }

	[CommandOption("-w|--watch", false)]
	[Description("Display job progress until completion (may take several minutes to hours depending on code size)")]
	[DefaultValue(false)]
	public bool Watch { get; set; }

	[CommandOption("-y|--accept-disclaimers", false)]
	[Description("Accept all AI code conversion disclaimers without prompting (required for non-interactive use)")]
	[DefaultValue(false)]
	public bool AcceptDisclaimers { get; set; }
}
