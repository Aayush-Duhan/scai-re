using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.Data.CloudDataMigration;

[ExcludeFromCodeCoverage]
public class CloudDataMigrateCommandSettings : CommandSettings, ISnowflakeConnectionSettings
{
	[CommandOption("--config", false)]
	[Description("Path to the configuration file")]
	public required string ConfigPath { get; set; }

	[CommandOption("-p|--compute-pool", false)]
	[Description("Name of the compute pool that the Data Migration Service will run on")]
	public required string ComputePool { get; set; }

	[CommandOption("-w|--warehouse", false)]
	[Description("Name of the warehouse that the Data Migration Service will use for queries")]
	public string? Warehouse { get; set; }

	[CommandOption("-c|--connection", false)]
	[Description("Name of the Snowflake connection to use (from connections.toml). Uses default if not specified.")]
	public string? Connection { get; set; }

	[CommandOption("--watch", false)]
	[Description("Wait for the workflow to complete. Without this flag, the command returns after the workflow is created.")]
	[DefaultValue(false)]
	public bool Watch { get; set; }
}
