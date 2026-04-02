namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Constants;

public static class UnitTestGenerationOutcome
{
	public const string Success = "SUCCESS";

	public const string LlmFailedToGenerateTest = "LLM_FAILED_TO_GENERATE_TEST";

	public const string DependenciesDefinitionError = "DEPENDENCIES_DEFINITION_ERROR";

	public const string TestedObjectDefinitionError = "TESTED_OBJECT_DEFINITION_ERROR";
}
