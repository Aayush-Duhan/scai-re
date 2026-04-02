namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;

public static class AiVerificationTestComparisonOutcome
{
	public const string Pass = "PASS";

	public const string PassPartial = "PASS_PARTIAL";

	public const string Fail = "FAIL";

	public const string FailInvalidTest = "FAIL_INVALID_TEST";

	public const string FailOtherReason = "FAIL_OTHER_REASON";
}
