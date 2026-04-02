using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.AiVerification;

[ExcludeFromCodeCoverage]
public class AiVerificationStatusSettings : CommandSettings, ISnowflakeConnectionSettings
{
	[CommandArgument(0, "[JOB_ID]")]
	[Description("The job ID to check status for. If omitted, checks the last started job.")]
	public string? JobId { get; set; }

	[CommandOption("-c|--connection <CONNECTION>", false)]
	[Description("Override the Snowflake connection. By default, uses the connection saved when the job was started.")]
	public string? Connection { get; set; }

	[CommandOption("-w|--watch", false)]
	[Description("Monitor job progress until completion. For finished jobs, forces a server-side refresh and downloads detailed results.")]
	[DefaultValue(false)]
	public bool Watch { get; set; }
}
