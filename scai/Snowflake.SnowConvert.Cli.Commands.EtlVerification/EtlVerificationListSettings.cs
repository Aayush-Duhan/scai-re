using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.EtlVerification;

[ExcludeFromCodeCoverage]
public class EtlVerificationListSettings : CommandSettings
{
	[CommandOption("-l|--limit <LIMIT>", false)]
	[Description("Maximum number of jobs to display (default: 10)")]
	[DefaultValue(10)]
	public int Limit { get; set; } = 10;

	[CommandOption("-a|--all", false)]
	[Description("Show all jobs (ignores limit)")]
	public bool ShowAll { get; set; }
}
