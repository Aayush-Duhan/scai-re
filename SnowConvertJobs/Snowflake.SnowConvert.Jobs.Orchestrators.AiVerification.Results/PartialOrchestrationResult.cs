using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Results;

[Serializable]
[ExcludeFromCodeCoverage]
public class PartialOrchestrationResult(params BaseOrchestrationError[] errors)
{
	public BaseOrchestrationError[] Errors => errors;

	[JsonProperty("ok")]
	public virtual bool Ok => Errors.Length == 0;

	public static PartialOrchestrationResult CreateSuccess()
	{
		return new PartialOrchestrationResult();
	}

	public static async Task<PartialOrchestrationResult> WaitAndCombine(params Task<PartialOrchestrationResult>[] tasks)
	{
		return new PartialOrchestrationResult((await Task.WhenAll(tasks)).SelectMany((PartialOrchestrationResult x) => x.Errors).ToArray());
	}
}
