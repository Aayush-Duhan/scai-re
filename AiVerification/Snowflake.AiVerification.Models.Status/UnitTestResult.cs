using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.AiVerification.Models.Status;

[Serializable]
[ExcludeFromCodeCoverage]
public struct UnitTestResult
{
	[JsonProperty(PropertyName = "testCodePath")]
	public required string? TestCodePath { get; set; }

	[JsonProperty(PropertyName = "executionResultsPath", Required = Required.Always)]
	public required string ExecutionResultsPath { get; set; }

	[JsonProperty(PropertyName = "generationOutcome", Required = Required.Always)]
	public required string GenerationOutcome { get; set; }

	[JsonProperty(PropertyName = "comment")]
	public string? Comment { get; set; }
}
