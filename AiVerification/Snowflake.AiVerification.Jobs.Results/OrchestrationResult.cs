using System;
using Newtonsoft.Json;
using Snowflake.AiVerification.Interfaces;

namespace Snowflake.AiVerification.Jobs.Results;

[Serializable]
public class OrchestrationResult : PartialOrchestrationResult
{
	[JsonIgnore]
	public IVerificationJob? Job => _003Cjob_003EP;

	[JsonProperty("jobId")]
	public string? JobId => _003Cjob_003EP?.JobId;

	[JsonProperty("ok")]
	public override bool Ok
	{
		get
		{
			if (base.Errors.Length == 0)
			{
				return !string.IsNullOrEmpty(JobId);
			}
			return false;
		}
	}

	public OrchestrationResult(IVerificationJob? job, params BaseOrchestrationError[] errors)
	{
		_003Cjob_003EP = job;
		base._002Ector(errors);
	}

	public static OrchestrationResult CreateSuccess(IVerificationJob job)
	{
		return new OrchestrationResult(job);
	}

	public static OrchestrationResult FromPartial(IVerificationJob? job, PartialOrchestrationResult partialResult)
	{
		return new OrchestrationResult(job, partialResult.Errors);
	}
}
