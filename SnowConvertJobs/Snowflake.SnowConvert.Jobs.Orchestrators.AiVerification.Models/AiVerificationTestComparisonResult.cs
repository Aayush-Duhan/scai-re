using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;

[Serializable]
[ExcludeFromCodeCoverage]
public class AiVerificationTestComparisonResult
{
	[JsonProperty(PropertyName = "outcome")]
	public string? Outcome { get; set; }

	[JsonProperty(PropertyName = "explanation")]
	public string? Explanation { get; set; }

	public AiVerificationTestComparisonResult Clone()
	{
		return new AiVerificationTestComparisonResult
		{
			Outcome = Outcome,
			Explanation = Explanation
		};
	}
}
