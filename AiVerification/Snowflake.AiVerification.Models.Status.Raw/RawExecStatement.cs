using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.AiVerification.Models.Status.Raw;

[Serializable]
[ExcludeFromCodeCoverage]
public class RawExecStatement
{
	[JsonProperty("statement", Required = Required.Always)]
	public string Statement { get; set; } = string.Empty;

	[JsonProperty("output")]
	public string? Output { get; set; }

	[JsonProperty("error")]
	public string? Error { get; set; }
}
