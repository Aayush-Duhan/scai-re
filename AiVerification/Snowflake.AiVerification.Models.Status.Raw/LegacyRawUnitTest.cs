using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.AiVerification.Models.Status.Raw;

[Serializable]
[ExcludeFromCodeCoverage]
public class LegacyRawUnitTest
{
	[JsonProperty(PropertyName = "script", Required = Required.Always)]
	public required LegacyRawUnitTestScript Script { get; set; }

	[JsonProperty(PropertyName = "execution_results", Required = Required.AllowNull)]
	public LegacyRawUnitTestExecutionResults? ExecutionResults { get; set; }

	[JsonProperty(PropertyName = "generation_outcome", Required = Required.AllowNull)]
	public string? GenerationOutcome { get; set; }

	[JsonProperty(PropertyName = "comment", Required = Required.AllowNull)]
	public string? Comment { get; set; }
}
