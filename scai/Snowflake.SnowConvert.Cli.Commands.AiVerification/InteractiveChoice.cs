using System.ComponentModel;

namespace Snowflake.SnowConvert.Cli.Commands.AiVerification;

public enum InteractiveChoice
{
	[Description("Open diff tool to compare")]
	Diff,
	[Description("Mark as verified (you applied changes manually)")]
	Verify,
	[Description("Overwrite converted file with AI fix")]
	Accept,
	[Description("Decide later")]
	Skip,
	[Description("Exit (progress is saved)")]
	Quit,
	Invalid
}
