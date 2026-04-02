using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.ApiModels;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Spec;

public interface IAgentJobSpecVersion
{
	void UpdateAgentJob(AgentJob agentJob);
}
