using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.Connection.List;

[ExcludeFromCodeCoverage]
public class ListConnectionSettings : CommandSettings
{
	[CommandOption("-l|--source-language <LANGUAGE>", false)]
	[Description("Source language of the connection. If omitted, shows a summary of all connections. To view the supported languages, run `scai connection list --help`.")]
	public string? SourceLanguage { get; set; }
}
