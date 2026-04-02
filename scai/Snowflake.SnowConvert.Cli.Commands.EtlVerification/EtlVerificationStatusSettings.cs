using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.EtlVerification;

[ExcludeFromCodeCoverage]
public class EtlVerificationStatusSettings : CommandSettings
{
	[CommandArgument(0, "[JOB_ID]")]
	[Description("The Job ID to check status for (if omitted, checks the last job)")]
	public string? JobId { get; set; }

	[CommandOption("-c|--connection-name <NAME>", false)]
	[Description("The Snowflake connection name to use")]
	public string? ConnectionName { get; set; }

	[CommandOption("-w|--watch", false)]
	[Description("Watch job progress until completion")]
	[DefaultValue(false)]
	public bool Watch { get; set; }
}
