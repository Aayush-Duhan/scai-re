using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.AiVerification;

[ExcludeFromCodeCoverage]
public class AiVerificationCancelSettings : CommandSettings, ISnowflakeConnectionSettings
{
	[CommandArgument(0, "[JOB_ID]")]
	[Description("The job ID to cancel. If omitted, cancels the last started job.")]
	public string? JobId { get; set; }

	[CommandOption("-c|--connection <CONNECTION>", false)]
	[Description("Override the Snowflake connection. By default, uses the connection saved when the job was started.")]
	public string? Connection { get; set; }
}
