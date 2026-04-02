using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.Connection.Test;

[ExcludeFromCodeCoverage]
public class TestConnectionSettings : CommandSettings
{
	[CommandOption("-l|--source-language <LANGUAGE>", false)]
	[Description("Source language of the connection. Supported languages: SqlServer and Redshift.")]
	public required string SourceLanguage { get; set; }

	[CommandOption("-c|--connection <CONNECTION>", false)]
	[Description("Name of the connection to test")]
	public string? ConnectionName { get; set; }
}
