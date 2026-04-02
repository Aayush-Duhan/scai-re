using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.AiVerification.Models.Status.Raw;

[Serializable]
[ExcludeFromCodeCoverage]
public class RawCodeUnitStatus
{
	[JsonProperty(PropertyName = "id", Required = Required.Always)]
	public string Id { get; set; } = string.Empty;

	[JsonProperty(PropertyName = "code_unit_type", Required = Required.Always)]
	public string CodeUnitType { get; set; } = string.Empty;

	[JsonProperty(PropertyName = "outcome", Required = Required.Always)]
	public string Outcome { get; set; } = string.Empty;

	[JsonProperty(PropertyName = "source", Required = Required.Always)]
	public RawCodeArtifact Source { get; set; } = new RawCodeArtifact();

	[JsonProperty(PropertyName = "converted", Required = Required.Always)]
	public RawCodeArtifact Converted { get; set; } = new RawCodeArtifact();

	[JsonProperty(PropertyName = "fixed")]
	public RawCodeArtifact? Fixed { get; set; }

	[JsonProperty(PropertyName = "num_llm_invokes", Required = Required.Always)]
	public int NumLlmInvokes { get; set; }

	[JsonProperty(PropertyName = "comment")]
	public string? Comment { get; set; }

	[JsonProperty(PropertyName = "source_execution")]
	public RawExecResults? SourceExecution { get; set; }

	[JsonProperty(PropertyName = "converted_execution")]
	public RawExecResults? ConvertedExecution { get; set; }

	[JsonProperty(PropertyName = "fixed_execution")]
	public RawExecResults? FixedExecution { get; set; }

	[JsonProperty(PropertyName = "tests")]
	public List<RawCodeUnitTest>? Tests { get; set; }
}
