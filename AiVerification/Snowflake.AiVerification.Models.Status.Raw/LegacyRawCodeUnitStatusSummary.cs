using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.AiVerification.Models.Status.Raw;

[Serializable]
[ExcludeFromCodeCoverage]
public class LegacyRawCodeUnitStatusSummary
{
	[JsonProperty(PropertyName = "name", Required = Required.Always)]
	public string Name { get; set; } = string.Empty;

	[JsonProperty(PropertyName = "type", Required = Required.Always)]
	public string Type { get; set; } = string.Empty;

	[JsonProperty(PropertyName = "source_path", Required = Required.AllowNull)]
	public string? SourcePath { get; set; }

	[JsonProperty(PropertyName = "converted_path", Required = Required.AllowNull)]
	public string? ConvertedPath { get; set; }
}
