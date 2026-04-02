namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Constants;

public static class ExitCode
{
	public const string AIV_SUCCESS = "AIV0";

	public const string AIV_UNHANDLED_ERROR = "AIV1";

	public const string AIV_NO_PROGRESS_REPORTED = "AIV10";

	public const string AIV_PROGRESS_TIMEOUT = "AIV11";

	public const string AIV_SPCS_NOT_HEALTHY = "AIV12";

	public const string AIV_POLLING_FAILURES = "AIV13";

	public const string AIV_UNKNOWN = "UNKNOWN";
}
