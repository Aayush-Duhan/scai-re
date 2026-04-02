namespace Snowflake.AiVerification.Jobs.Results;

public class UnexpectedError : BaseOrchestrationError
{
	public override string Kind => "unexpected";

	public override string GenerateMessageForLog()
	{
		return "An unexpected error occurred.";
	}
}
