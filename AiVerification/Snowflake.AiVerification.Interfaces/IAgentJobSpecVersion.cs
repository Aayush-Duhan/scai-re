using Snowflake.AiVerification.Models.SnowApiResponse;

namespace Snowflake.AiVerification.Interfaces;

public interface IAgentJobSpecVersion
{
	void UpdateAgentJob(AgentJob agentJob);
}
