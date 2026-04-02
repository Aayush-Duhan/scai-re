namespace Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;

public static class JobStatusExtensions
{
	public static bool IsComplete(this JobStatus status)
	{
		if ((uint)(status - 2) <= 2u)
		{
			return true;
		}
		return false;
	}

	public static bool IsTerminal(this JobStatus status)
	{
		if ((uint)(status - 2) <= 3u)
		{
			return true;
		}
		return false;
	}

	public static bool IsRunning(this JobStatus status)
	{
		if ((uint)status <= 1u)
		{
			return true;
		}
		return false;
	}

	public static bool IsFinished(this JobStatus status)
	{
		return status == JobStatus.Finished;
	}
}
