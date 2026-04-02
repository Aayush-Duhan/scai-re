using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Storage;

[Serializable]
[ExcludeFromCodeCoverage]
public class AiVerificationStoredCodeUnit
{
	[JsonProperty(PropertyName = "name")]
	public required string Name { get; set; }

	[JsonProperty(PropertyName = "type")]
	public required string Type { get; set; }

	[JsonProperty(PropertyName = "sourcePath", NullValueHandling = NullValueHandling.Ignore)]
	public string? SourcePath { get; set; }

	[JsonProperty(PropertyName = "convertedPath", NullValueHandling = NullValueHandling.Ignore)]
	public string? ConvertedPath { get; set; }

	[JsonProperty(PropertyName = "uiStatus", NullValueHandling = NullValueHandling.Ignore)]
	public string? UiStatus { get; set; }

	[JsonProperty(PropertyName = "passedTests", NullValueHandling = NullValueHandling.Ignore)]
	public int? PassedTests { get; set; }

	[JsonProperty(PropertyName = "failedTests", NullValueHandling = NullValueHandling.Ignore)]
	public int? FailedTests { get; set; }
}
