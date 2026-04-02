using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models.Raw;

[Serializable]
[ExcludeFromCodeCoverage]
public class RawUnitTest
{
	[JsonProperty(PropertyName = "script", Required = Required.Always)]
	public required RawUnitTestScript Script { get; set; }

	[JsonProperty(PropertyName = "execution_results", Required = Required.AllowNull)]
	public RawUnitTestExecutionResults? ExecutionResults { get; set; }

	[JsonProperty(PropertyName = "generation_outcome", Required = Required.AllowNull)]
	public string? GenerationOutcome { get; set; }

	[JsonProperty(PropertyName = "comment", Required = Required.AllowNull)]
	public string? Comment { get; set; }
}
