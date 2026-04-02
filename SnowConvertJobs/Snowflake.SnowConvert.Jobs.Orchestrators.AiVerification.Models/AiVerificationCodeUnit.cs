using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;

[Serializable]
[ExcludeFromCodeCoverage]
public class AiVerificationCodeUnit
{
	[JsonProperty(PropertyName = "id", Required = Required.Always)]
	public required string Id { get; set; }

	[JsonProperty(PropertyName = "type", Required = Required.Always)]
	public required string Type { get; set; }

	[JsonProperty(PropertyName = "sourcePath", NullValueHandling = NullValueHandling.Ignore)]
	public string? SourcePath { get; set; }

	[JsonProperty(PropertyName = "convertedPath", NullValueHandling = NullValueHandling.Ignore)]
	public string? ConvertedPath { get; set; }
}
