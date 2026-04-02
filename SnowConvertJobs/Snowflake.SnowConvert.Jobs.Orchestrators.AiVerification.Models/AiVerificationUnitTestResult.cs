using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;

[Serializable]
[ExcludeFromCodeCoverage]
public struct AiVerificationUnitTestResult
{
	[JsonProperty(PropertyName = "testCodePath")]
	public required string? TestCodePath { get; set; }

	[JsonProperty(PropertyName = "executionResultsPath", Required = Required.Always)]
	public required string ExecutionResultsPath { get; set; }

	[JsonProperty(PropertyName = "generationOutcome", Required = Required.Always)]
	public required string GenerationOutcome { get; set; }

	[JsonProperty(PropertyName = "comment")]
	public string? Comment { get; set; }

	public readonly AiVerificationUnitTestResult Clone()
	{
		return new AiVerificationUnitTestResult
		{
			TestCodePath = TestCodePath,
			ExecutionResultsPath = ExecutionResultsPath,
			GenerationOutcome = GenerationOutcome,
			Comment = Comment
		};
	}
}
