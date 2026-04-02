using System;

namespace Snowflake.AiVerification.Models.Contracts;

public static class ProgressStatusValueConverter
{
	public static ProgressStatus FromString(string value)
	{
		if (value.Equals("IDLE"))
		{
			return ProgressStatus.IDLE;
		}
		if (value.Equals("IN_PROGRESS"))
		{
			return ProgressStatus.INPROGRESS;
		}
		if (value.Equals("FINISHED"))
		{
			return ProgressStatus.FINISHED;
		}
		if (value.Equals("FINISHED_WITH_ERROR"))
		{
			return ProgressStatus.FINISHEDWITHERROR;
		}
		throw new NotImplementedException("Could not convert value to type ProgressStatus: '" + value + "'");
	}

	public static ProgressStatus? FromStringOrDefault(string value)
	{
		if (value.Equals("IDLE"))
		{
			return ProgressStatus.IDLE;
		}
		if (value.Equals("IN_PROGRESS"))
		{
			return ProgressStatus.INPROGRESS;
		}
		if (value.Equals("FINISHED"))
		{
			return ProgressStatus.FINISHED;
		}
		if (value.Equals("FINISHED_WITH_ERROR"))
		{
			return ProgressStatus.FINISHEDWITHERROR;
		}
		return null;
	}

	public static string ToJsonValue(ProgressStatus value)
	{
		return value switch
		{
			ProgressStatus.IDLE => "IDLE", 
			ProgressStatus.INPROGRESS => "IN_PROGRESS", 
			ProgressStatus.FINISHED => "FINISHED", 
			ProgressStatus.FINISHEDWITHERROR => "FINISHED_WITH_ERROR", 
			_ => throw new NotImplementedException($"Value could not be handled: '{value}'"), 
		};
	}
}
