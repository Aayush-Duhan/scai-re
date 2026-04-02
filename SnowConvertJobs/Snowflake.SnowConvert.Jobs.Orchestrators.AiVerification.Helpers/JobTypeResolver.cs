using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;
using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Helpers;

public static class JobTypeResolver
{
	public static Result ValidateJobTypeConsistency(string jobType, AiVerificationStartingOptions options)
	{
		bool flag = jobType == "ETL_VERIFICATION";
		bool flag2 = !string.IsNullOrEmpty(options.EtlTargetDialect);
		bool flag3 = !string.IsNullOrEmpty(options.EtlSourceDialect);
		if (flag != flag2)
		{
			return Result.Failure("ETL0001");
		}
		if (!flag && (flag3 || flag2))
		{
			return Result.Failure("ETL0001");
		}
		return Result.Success();
	}

	public static string ResolveWithFallback(string? jobType)
	{
		if (string.IsNullOrEmpty(jobType))
		{
			return "DDL_VERIFICATION";
		}
		return jobType;
	}
}
