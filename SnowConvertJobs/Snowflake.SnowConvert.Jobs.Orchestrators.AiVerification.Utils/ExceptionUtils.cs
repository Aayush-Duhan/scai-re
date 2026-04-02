using System;
using Snowflake.Data.Client;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Utils;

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

	public static Exception GetInnermostException(Exception ex)
	{
		Exception result = ex;
		for (Exception innerException = ex.InnerException; innerException != null; innerException = innerException.InnerException)
		{
			result = innerException;
		}
		return result;
	}
}
