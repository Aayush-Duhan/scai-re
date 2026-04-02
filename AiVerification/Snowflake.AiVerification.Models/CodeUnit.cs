using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.AiVerification.Models;

[ExcludeFromCodeCoverage]
public record struct CodeUnit
{
	[JsonProperty(PropertyName = "id", Required = Required.Always)]
	public required string Id { get; set; }

	[JsonProperty(PropertyName = "type", Required = Required.Always)]
	public required string Type { get; set; }

	[JsonProperty(PropertyName = "sourcePath")]
	public string? SourcePath { get; set; }

	[JsonProperty(PropertyName = "convertedPath")]
	public string? ConvertedPath { get; set; }
}
