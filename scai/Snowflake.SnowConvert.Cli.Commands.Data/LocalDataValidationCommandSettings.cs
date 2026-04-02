using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.Data;

[ExcludeFromCodeCoverage]
public class LocalDataValidationCommandSettings : CommandSettings, ITargetConnectionSettings
{
	[CommandOption("-s|--source-connection <SOURCE_CONNECTION>", false)]
	[Description("Name of the source connection to use (from the configured source connections). Uses default if not specified.")]
	public string? SourceConnection { get; set; }

	[CommandOption("-t|--target-connection <TARGET_CONNECTION>", false)]
	[Description("Name of the Snowflake connection to use (from connections.toml). Uses default if not specified.")]
	public string? TargetConnection { get; set; }

	[CommandOption("-d|--target-database <DATABASE>", false)]
	[Description("Target Snowflake database for validation. Uses database from connection if not specified.")]
	public string? TargetDatabase { get; set; }

	[CommandOption("-o|--selector <SELECTOR>", false)]
	[Description("Name of the selector file to use for validation. If not provided, all tables from the TopLevelCodeUnits report will be validated.")]
	public string? Selector { get; set; }

	[CommandOption("-m|--db-mapping <MAPPING>", false)]
	[Description("Database name mapping in format 'source:target'. Can be specified multiple times for multiple mappings.")]
	public string[]? DbMappings { get; set; }

	[CommandOption("-e|--schema-mapping <MAPPING>", false)]
	[Description("Schema name mapping in format 'source:target'. Can be specified multiple times for multiple mappings.")]
	public string[]? SchemaMappings { get; set; }

	[CommandOption("-c|--config-file <CONFIG_FILE>", false)]
	[Description("Path to an existing data validation config file (YAML). When provided, uses this config instead of generating one from selector and mappings.")]
	public string? ConfigFile { get; set; }
}
