using System.Diagnostics.CodeAnalysis;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.CodeConversion.Models;

[ExcludeFromCodeCoverage]
public class CodeConversionOptions
{
	public required string InputPath { get; set; }

	public required string OutputPath { get; set; }

	public required string SourceLanguage { get; set; }

	public string? EtlReplatformSourcesPath { get; set; }

	public string? InputRepointing { get; set; }

	public bool ShowDetailedEwis { get; set; }
}
