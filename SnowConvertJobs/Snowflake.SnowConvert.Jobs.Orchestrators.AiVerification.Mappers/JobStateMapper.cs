using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Mappers;

public static class JobStateMapper
{
	private const string IdleState = "IDLE";

	private const string InProgressState = "IN_PROGRESS";

	private const string ErrorState = "ERROR";

	private const string FinishedState = "FINISHED";

	public static JobStatus MapStringToJobStatus(string? state)
	{
		if (string.IsNullOrEmpty(state))
		{
			return JobStatus.Pending;
		}
		return state.ToUpperInvariant() switch
		{
			"IDLE" => JobStatus.Pending, 
			"PENDING" => JobStatus.Pending, 
			"IN_PROGRESS" => JobStatus.InProgress, 
			"RUNNING" => JobStatus.InProgress, 
			"ERROR" => JobStatus.Failed, 
			"FAILED" => JobStatus.Failed, 
			"FINISHED" => JobStatus.Finished, 
			"DONE" => JobStatus.Finished, 
			"CANCELLED" => JobStatus.Cancelled, 
			_ => JobStatus.Failed, 
		};
	}

	public static string MapJobStatusToString(JobStatus status)
	{
		return status switch
		{
			JobStatus.Pending => "PENDING", 
			JobStatus.InProgress => "RUNNING", 
			JobStatus.Failed => "FAILED", 
			JobStatus.Finished => "DONE", 
			JobStatus.Cancelled => "CANCELLED", 
			_ => "FAILED", 
		};
	}

	public static JobStatus MapSpcsStateToJobStatus(string spcsState)
	{
		return spcsState switch
		{
			"PENDING" => JobStatus.Pending, 
			"UNKNOWN" => JobStatus.Pending, 
			"RUNNING" => JobStatus.InProgress, 
			"DONE" => JobStatus.Finished, 
			"SUCCEEDED" => JobStatus.Finished, 
			"CANCELLED" => JobStatus.Cancelled, 
			"FAILED" => JobStatus.Failed, 
			"INTERNAL_ERROR" => JobStatus.Failed, 
			_ => JobStatus.Failed, 
		};
	}
}
