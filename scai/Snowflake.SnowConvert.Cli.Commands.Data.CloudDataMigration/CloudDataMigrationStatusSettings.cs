using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.Data.CloudDataMigration;

[ExcludeFromCodeCoverage]
public class CloudDataMigrationStatusSettings : CommandSettings
{
	[CommandArgument(0, "<WORKFLOW_NAME>")]
	[Description("The workflow name to check status for.")]
	public string WorkflowName { get; set; } = string.Empty;

	[CommandOption("-c|--connection <NAME>", false)]
	[Description("The Snowflake connection name to use")]
	public string? ConnectionName { get; set; }

	[CommandOption("-w|--watch", false)]
	[Description("Display progress bars and poll for updates until workflow completes")]
	[DefaultValue(false)]
	public bool Watch { get; set; }
}
