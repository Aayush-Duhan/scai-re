using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.Selector;

[ExcludeFromCodeCoverage]
public class ObjectSelectorSettings : CommandSettings
{
	[CommandOption("-d|--database", false)]
	[Description("Filter objects by source database name.")]
	public string? Database { get; set; }

	[CommandOption("-s|--schema", false)]
	[Description("Filter objects by source schema name.")]
	public string? Schema { get; set; }

	[CommandOption("-t|--type", false)]
	[Description("Filter objects by type (comma-separated, e.g., table,view,procedure).")]
	public string? Type { get; set; }

	[CommandOption("-n|--name", false)]
	[Description("Label for the selector file (becomes <name>.<timestamp>.yml), if not provided, it will be called object-selector.<timestamp>.yml.")]
	public string? Name { get; set; }
}
