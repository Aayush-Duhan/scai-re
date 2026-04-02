using System;

namespace Snowflake.SnowConvert.CodeUnitRegistry.Models;

public static class CodeUnitStatusExtensions
{
	public static string ToJsonString(this CodeUnitStatus status)
	{
		return status switch
		{
			CodeUnitStatus.Pending => "pending", 
			CodeUnitStatus.Completed => "completed", 
			CodeUnitStatus.Failed => "failed", 
			CodeUnitStatus.Excluded => "excluded", 
			_ => throw new ArgumentOutOfRangeException("status", status, null), 
		};
	}
}
