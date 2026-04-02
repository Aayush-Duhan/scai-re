using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.EtlVerification;

[ExcludeFromCodeCoverage]
public class EtlVerificationStartSettings : CommandSettings
{
	[CommandOption("-c|--connection-name <NAME>", false)]
	[Description("The Snowflake connection name to use for verification")]
	public string? ConnectionName { get; set; }

	[CommandOption("-t|--target <TARGET>", false)]
	[Description("ETL target platform (default: dbt)")]
	[DefaultValue("dbt")]
	public string Target { get; set; } = "dbt";

	[CommandOption("-e|--etl-source-path <PATH>", false)]
	[Description("Path to original ETL source files (SSIS/Informatica packages)")]
	public string? EtlSourcePath { get; set; }

	[CommandOption("--max-retries-node <COUNT>", false)]
	[Description("Maximum retries per node (default: 20)")]
	[DefaultValue(20)]
	public int MaxRetriesNode { get; set; } = 20;

	[CommandOption("--max-retries-project <COUNT>", false)]
	[Description("Maximum retries for entire project (default: 500)")]
	[DefaultValue(500)]
	public int MaxRetriesProject { get; set; } = 500;

	[CommandOption("-s|--spec <PATH>", false)]
	[Description("Path to specification file with custom verification configuration")]
	public string? SpecFilePath { get; set; }

	[CommandOption("-w|--watch", false)]
	[Description("Display job progress until completion (may take several minutes to hours depending on code size)")]
	[DefaultValue(false)]
	public bool Watch { get; set; }

	[CommandOption("-y|--accept-disclaimers", false)]
	[Description("Accept all ETL verification disclaimers without prompting (required for non-interactive use)")]
	[DefaultValue(false)]
	public bool AcceptDisclaimers { get; set; }
}
