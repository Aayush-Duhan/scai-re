using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.Project;

[ExcludeFromCodeCoverage]
public class ProjectInitSettings : CommandSettings, ISnowflakeConnectionSettings
{
	[CommandArgument(0, "[PATH]")]
	[Description("Optional directory to create the project in. If omitted, uses the current directory.")]
	public string? Path { get; set; }

	[CommandOption("-n|--name <NAME>", false)]
	[Description("Project name. If omitted, defaults to the target folder name.")]
	public string? Name { get; set; }

	[CommandOption("-l|--source-language <SOURCE_LANGUAGE>", false)]
	[Description("Source language for the project")]
	public required string SourceLanguage { get; set; }

	[CommandOption("-i|--input-code-path <INPUT_CODE_PATH>", false)]
	[Description("Optional path to source code files to copy into the project's Source folder during initialization")]
	public string? InputCodePath { get; set; }

	[CommandOption("--git-flow", false)]
	[Description("Enable git workflow automation for iterative conversions")]
	[DefaultValue(false)]
	public bool EnableGitFlow { get; set; }

	[CommandOption("--baseline-branch", false)]
	[Description("Name of the baseline branch for conversion results (requires --git-flow)")]
	[DefaultValue("baseline")]
	public string BaselineBranch { get; set; } = "baseline";

	[CommandOption("-s|--state-management", false)]
	[Description("Enables state management for the project")]
	[DefaultValue(false)]
	public bool StateManagement { get; set; }

	[CommandOption("-c|--connection <CONNECTION>", false)]
	[Description("Snowflake connection name to save as project default. Precedence: -c option > project connection > default TOML connection.")]
	public string? Connection { get; set; }
}
