using Newtonsoft.Json;

namespace Snowflake.AiVerification.Jobs.Results;

public class NoComputePoolPrivilegesError : BaseOrchestrationError
{
	public override string Kind => "no-compute-pool-privileges";

	[JsonProperty("computePool")]
	public required string ComputePool { get; set; }

	public override string GenerateMessageForLog()
	{
		return "No privileges to schedule jobs in compute pool " + ComputePool + ".";
	}
}
