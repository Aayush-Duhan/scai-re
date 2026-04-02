namespace Snowflake.AiVerification.Jobs.Mappers;

public static class CodeUnitState
{
	public const string FinishedWithError = "FINISHED_WITH_ERROR";

	public const string Finished = "FINISHED";

	public const string InProgress = "IN_PROGRESS";

	public const string Failed = "FAILED";

	public static bool IsFinalState(string state)
	{
		if (state == "FINISHED" || state == "FAILED")
		{
			return true;
		}
		return false;
	}
}
