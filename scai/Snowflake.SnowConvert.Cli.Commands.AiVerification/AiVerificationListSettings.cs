using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.AiVerification;

[ExcludeFromCodeCoverage]
public class AiVerificationListSettings : CommandSettings, ISnowflakeConnectionSettings
{
	[CommandOption("-l|--limit <LIMIT>", false)]
	[Description("Maximum number of jobs to display (default: 10)")]
	[DefaultValue(10)]
	public int Limit { get; set; } = 10;

	[CommandOption("-a|--all", false)]
	[Description("Show all jobs (ignores limit)")]
	public bool ShowAll { get; set; }

	[CommandOption("-c|--connection <CONNECTION>", false)]
	[Description("Override the Snowflake connection for refreshing job status. By default, uses the connection saved when the job was started.")]
	public string? Connection { get; set; }
}
