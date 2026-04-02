using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.AiVerification.Models.Status.Raw;

[Serializable]
[ExcludeFromCodeCoverage]
public class RawTestSide
{
	[JsonProperty("inserts")]
	public string? Inserts { get; set; }

	[JsonProperty("calls")]
	public string? Calls { get; set; }
}
