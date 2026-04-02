using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.Code;

[ExcludeFromCodeCoverage]
public class CodeConversionCommandSettings : CommandSettings
{
	[CommandOption("-h|--help", false)]
	[Description("Display all the conversion settings available for the specified source language")]
	public bool ShowHelp { get; set; }

	[CommandOption("-e|--etl-replatform-sources-path", false)]
	[Description("Path to ETL replatform source files for cross-project code analysis. Must be provided for each conversion run.")]
	public string? EtlReplatformSourcesPath { get; set; }

	[CommandOption("-p|--powerbi-repointing", false)]
	[Description("Path to Power BI files for input repointing. Must be provided for each conversion run.")]
	public string? InputRepointing { get; set; }

	[CommandOption("-x|--show-ewis", false)]
	[Description("Show detailed EWI (Early Warning Issues) table instead of summary")]
	public bool ShowDetailedEwis { get; set; }

	[CommandOption("--context-path", false)]
	[Description("Path to read migration context from. Defaults to .scai/conversion-context. Generated context is always written to .scai/conversion-context.")]
	public string? ContextPath { get; set; }

	[CommandOption("--enable-ewi-skills", false)]
	[Description("[EXPERIMENTAL] Path to EWI-specific AI skills. Generates a dynamic orchestration skill to resolve EWIs based on migration context.")]
	public string? EnableEwiSkills { get; set; }
}
