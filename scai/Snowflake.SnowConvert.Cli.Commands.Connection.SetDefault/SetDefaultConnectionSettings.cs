using System.ComponentModel;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.Connection.SetDefault;

public class SetDefaultConnectionSettings : CommandSettings
{
	[CommandOption("-l|--source-language <LANGUAGE>", false)]
	[Description("Database type of the connection. To view the supported languages, run `scai connection list --help`.")]
	public required string SourceLanguage { get; set; }

	[CommandOption("-c|--connection <CONNECTION>", false)]
	[Description("Name of the source connection to set as default.")]
	public required string ConnectionName { get; set; }
}
