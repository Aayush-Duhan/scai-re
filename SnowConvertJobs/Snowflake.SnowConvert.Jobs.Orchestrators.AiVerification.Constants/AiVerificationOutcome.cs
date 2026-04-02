namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Constants;

public static class AiVerificationOutcome
{
	public const string TestRepairExecutionSuccess = "TEST_REPAIR_EXECUTION_SUCCESS";

	public const string TestExecutionSuccess = "TEST_EXECUTION_SUCCESS";

	public const string InitialCheckForSourceFailure = "INITIAL_CHECK_FOR_SOURCE_FAILURE";

	public const string InitialCheckForTargetFailure = "INITIAL_CHECK_FOR_TARGET_FAILURE";

	public const string TestGenerationFailure = "TEST_GENERATION_FAILURE";

	public const string TestTranslationFailure = "TEST_TRANSLATION_FAILURE";

	public const string TestRepairFailure = "TEST_REPAIR_FAILURE";

	public const string Pending = "PENDING";
}
