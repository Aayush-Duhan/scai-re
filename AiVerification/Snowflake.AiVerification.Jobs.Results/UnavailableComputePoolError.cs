using Newtonsoft.Json;

namespace Snowflake.AiVerification.Jobs.Results;

public class UnavailableComputePoolError : BaseOrchestrationError
{
	public override string Kind => "unavailable-compute-pool";

	[JsonProperty("computePool")]
	public required string ComputePoolName { get; set; }

	public override string GenerateMessageForLog()
	{
		return "Compute Pool " + ComputePoolName + " does not exist or role has no access to it.";
	}
}
