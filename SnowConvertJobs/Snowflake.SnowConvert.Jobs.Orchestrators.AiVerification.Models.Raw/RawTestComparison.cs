using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models.Raw;

[Serializable]
[ExcludeFromCodeCoverage]
public class RawTestComparison
{
	[JsonProperty(PropertyName = "explanation")]
	public string? Explanation { get; set; }

	[JsonProperty(PropertyName = "outcome")]
	public string? Outcome { get; set; }
}
