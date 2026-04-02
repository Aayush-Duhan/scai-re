using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.AiVerification.Models.Status.Raw;

[Serializable]
[ExcludeFromCodeCoverage]
public class RawExecResults
{
	[JsonProperty("dependencies")]
	public List<RawExecStatement>? Dependencies { get; set; }

	[JsonProperty("object")]
	public List<RawExecStatement>? ObjectStatements { get; set; }

	[JsonProperty("inserts")]
	public List<RawExecStatement>? Inserts { get; set; }

	[JsonProperty("calls")]
	public List<RawExecStatement>? Calls { get; set; }
}
