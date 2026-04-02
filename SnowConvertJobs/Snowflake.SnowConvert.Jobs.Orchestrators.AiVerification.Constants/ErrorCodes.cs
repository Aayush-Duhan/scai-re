using System.Diagnostics.CodeAnalysis;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Constants;

[ExcludeFromCodeCoverage]
public static class ErrorCodes
{
	public const string JobTypeMismatch = "JOB_TYPE_MISMATCH";

	public const string EtlOptionsIncomplete = "ETL_OPTIONS_INCOMPLETE";

	public const string EtlSourcePathRequired = "ETL_SOURCE_PATH_REQUIRED";

	public const string EtlSourcePathNotFound = "ETL_SOURCE_PATH_NOT_FOUND";

	public const string EtlOutputNotFound = "ETL_OUTPUT_NOT_FOUND";

	public const string UnknownEtlSource = "UNKNOWN_ETL_SOURCE";

	public const string InvalidEtlTarget = "INVALID_ETL_TARGET";
}
