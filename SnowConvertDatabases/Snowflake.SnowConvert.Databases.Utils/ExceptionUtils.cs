using System;
using Snowflake.Data.Client;

namespace Snowflake.SnowConvert.Databases.Utils;

public static class ExceptionUtils
{
	public static SnowflakeDbException? GetInnermostSnowflakeDbException(Exception ex)
	{
		SnowflakeDbException result = null;
		for (Exception ex2 = ex; ex2 != null; ex2 = ex2.InnerException)
		{
			if (ex2 is SnowflakeDbException ex3)
			{
				result = ex3;
			}
		}
		return result;
	}

	public static string GetInnermostExceptionMessage(Exception ex)
	{
		ArgumentNullException.ThrowIfNull(ex, "ex");
		Exception ex2 = ex;
		while (ex2.InnerException != null)
		{
			ex2 = ex2.InnerException;
		}
		return ex2.Message;
	}
}
