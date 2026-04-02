using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.Project;

[ExcludeFromCodeCoverage]
public class ProjectSetDefaultConnectionSettings : CommandSettings, ISnowflakeConnectionSettings
{
	[CommandOption("-c|--connection <CONNECTION>", false)]
	[Description("Name of the Snowflake connection to set as the project default.")]
	public required string Connection { get; set; }
}
