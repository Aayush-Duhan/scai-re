using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.Code;

[ExcludeFromCodeCoverage]
public class CodeExtractionSettings : CommandSettings
{
	[CommandOption("-c|--connection <CONNECTION>", false)]
	[Description("Name of the source connection to extract code from")]
	public string? SourceConnection { get; set; }

	[CommandOption("-s|--schema <SCHEMA>", false)]
	[Description("Schema name to extract code from")]
	public string? Schema { get; set; }

	[CommandOption("-t|--object-type <OBJECT_TYPE>", false)]
	[Description("Object types to extract (comma-separated). E.g., TABLE,VIEW,PROCEDURE")]
	public string? ObjectType { get; set; }

	[CommandOption("--source-id <SOURCE_ID>", false)]
	[Description("Source identifier for multi-source projects (default: primary)")]
	public string? SourceId { get; set; }
}
