using System;
using Newtonsoft.Json;

namespace Snowflake.AiVerification.Models.Status;

[Serializable]
public class TestComparisonResult
{
	[JsonProperty(PropertyName = "outcome")]
	public string? Outcome { get; set; }

	[JsonProperty(PropertyName = "explanation")]
	public string? Explanation { get; set; }
}
