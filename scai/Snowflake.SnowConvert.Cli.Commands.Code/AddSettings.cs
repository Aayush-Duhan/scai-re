using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.Code;

[ExcludeFromCodeCoverage]
public class AddSettings : CommandSettings
{
	[CommandOption("-i|--input-path <INPUT_PATH>", false)]
	[Description("Path to the source code files to add to the project")]
	public required string InputPath { get; set; }
}
