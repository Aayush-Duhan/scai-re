using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.AiVerification.Models.Status.Raw;

[Serializable]
[ExcludeFromCodeCoverage]
public class RawCodeUnitTest
{
	[JsonProperty("source", Required = Required.Always)]
	public RawTestSide Source { get; set; } = new RawTestSide();

	[JsonProperty("target", Required = Required.Always)]
	public RawTestSide Target { get; set; } = new RawTestSide();

	[JsonProperty("source_exec_results")]
	public RawExecResults? SourceExecResults { get; set; }

	[JsonProperty("converted_exec_results")]
	public RawExecResults? ConvertedExecResults { get; set; }

	[JsonProperty("fixed_exec_results")]
	public RawExecResults? FixedExecResults { get; set; }

	[JsonProperty("converted_output_eval")]
	public string? ConvertedOutputEval { get; set; }

	[JsonProperty("fixed_output_eval")]
	public string? FixedOutputEval { get; set; }

	[JsonProperty("comment")]
	public string? Comment { get; set; }
}
