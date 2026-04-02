using System;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Results;

[Serializable]
public class SnowflakeConnectionError : BaseOrchestrationError
{
	public override string Kind => "snowflake-connection-error";

	public override string GenerateMessageForLog()
	{
		return "Failed to connect to Snowflake: " + base.InternalMessage;
	}
}
