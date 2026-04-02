using Snowflake.AiVerification.Models.Status;

namespace Snowflake.AiVerification.Jobs.Mappers;

public static class JobStateMapper
{
	private const string IdleState = "IDLE";

	private const string InProgressState = "IN_PROGRESS";

	private const string ErrorState = "ERROR";

	private const string FinishedState = "FINISHED";

	private const string CancelState = "CANCELLED";

	public static JobState MapStringToJobState(string state)
	{
		return state.ToUpperInvariant() switch
		{
			"IDLE" => JobState.Idle, 
			"IN_PROGRESS" => JobState.InProgress, 
			"ERROR" => JobState.Error, 
			"FINISHED" => JobState.Finished, 
			_ => JobState.Error, 
		};
	}

	public static string MapJobStateToString(JobState state)
	{
		return state switch
		{
			JobState.Idle => "IDLE", 
			JobState.InProgress => "IN_PROGRESS", 
			JobState.Error => "ERROR", 
			JobState.Finished => "FINISHED", 
			JobState.Cancelled => "CANCELLED", 
			_ => "ERROR", 
		};
	}

	public static JobState MapSpcsStateToJobState(string spcsState)
	{
		return spcsState switch
		{
			"PENDING" => JobState.Idle, 
			"UNKNOWN" => JobState.Idle, 
			"RUNNING" => JobState.InProgress, 
			"DONE" => JobState.Finished, 
			"CANCELLED" => JobState.Cancelled, 
			_ => JobState.Error, 
		};
	}
}
