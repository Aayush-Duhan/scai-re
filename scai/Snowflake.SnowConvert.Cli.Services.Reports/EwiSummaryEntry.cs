using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Cli.Services.Reports;

[ExcludeFromCodeCoverage]
public record EwiSummaryEntry
{
	[JsonProperty("ErrorCode")]
	public string ErrorCode { get; init; } = string.Empty;

	[JsonProperty("Description")]
	public string Description { get; init; } = string.Empty;

	[JsonProperty("Instances")]
	public int Instances { get; init; }

	[JsonProperty("Level")]
	public string Level { get; init; } = string.Empty;

	[JsonProperty("uri")]
	public string? Uri { get; init; }

	public EwiSeverity Severity => Level?.ToUpperInvariant() switch
	{
		"CRITICAL" => EwiSeverity.Critical, 
		"HIGH" => EwiSeverity.High, 
		"MEDIUM" => EwiSeverity.Medium, 
		"LOW" => EwiSeverity.Low, 
		_ => EwiSeverity.None, 
	};
}
