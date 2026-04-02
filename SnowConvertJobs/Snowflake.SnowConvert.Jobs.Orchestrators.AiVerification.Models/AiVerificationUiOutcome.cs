namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;

public static class AiVerificationUiOutcome
{
	public const string Verified = "VERIFIED_BY_AI";

	public const string VerifiedByUser = "VERIFIED_BY_USER";

	public const string SuggestedFixesWithAi = "SUGGESTED_FIXES_WITH_AI";

	public const string WithIssues = "WITH_ISSUES";

	public const string CouldNotBeProcessed = "COULD_NOT_BE_PROCESSED";

	public const string Pending = "PENDING";

	public const string Unknown = "UNKNOWN";

	public const string InProgress = "IN_PROGRESS";
}
