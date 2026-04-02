using System.IO;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models.Raw;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Utils;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Mappers;

public static class RegressionTestResultMapper
{
	private const int MaxPathFragmentLength = 40;

	private const int RandomSuffixLengthForPathFragments = 8;

	private const string TestsSqlDirectory = "tests_sql";

	private const string SourceCodeDirectoryName = "source";

	private const string ConvertedCodeDirectoryName = "converted";

	private const string FixedCodeDirectoryName = "fixed";

	public static AiVerificationRegressionTestResult MapRegressionTestResultFromRaw(string aiVerificationOutputPath, string codeUnitName, int testId, RawRegressionTest rawRegressionTest, ILogger? logger = null)
	{
		bool flag = rawRegressionTest.SourceUnitTest != null;
		bool flag2 = rawRegressionTest.TargetUnitTest != null;
		bool flag3 = rawRegressionTest.RepairedUnitTest != null;
		logger?.LogDebug("{CodeUnit}: Test {TestId} data - Source={HasSource}, Target={HasTarget}, Repaired={HasRepaired}, Outcome={Outcome}", codeUnitName, testId, flag, flag2, flag3, rawRegressionTest.ProcessOutcome ?? "null");
		if (testId == 0)
		{
			logger?.LogInformation("{CodeUnit}: Output path = {OutputPath}", codeUnitName, aiVerificationOutputPath);
		}
		if (!flag && !flag2 && !flag3)
		{
			logger?.LogWarning("{CodeUnit}: No unit test data in regression test {TestId} - no test files will be written", codeUnitName, testId);
		}
		AiVerificationUnitTestResult? aiVerificationUnitTestResult = CreateUnitTestResult(aiVerificationOutputPath, codeUnitName, "source", testId, rawRegressionTest.SourceUnitTest, logger);
		AiVerificationUnitTestResult? aiVerificationUnitTestResult2 = CreateUnitTestResult(aiVerificationOutputPath, codeUnitName, "converted", testId, rawRegressionTest.TargetUnitTest, logger);
		AiVerificationUnitTestResult? aiVerificationUnitTestResult3 = CreateUnitTestResult(aiVerificationOutputPath, codeUnitName, "fixed", testId, rawRegressionTest.RepairedUnitTest, logger);
		logger?.LogDebug("{CodeUnit}: Test {TestId} created - SourcePath={Source}, TargetPath={Target}, FixedPath={Fixed}", codeUnitName, testId, aiVerificationUnitTestResult?.TestCodePath ?? "null", aiVerificationUnitTestResult2?.TestCodePath ?? "null", aiVerificationUnitTestResult3?.TestCodePath ?? "null");
		return new AiVerificationRegressionTestResult
		{
			SourceUnitTest = aiVerificationUnitTestResult,
			TargetUnitTest = aiVerificationUnitTestResult2,
			FixedUnitTest = aiVerificationUnitTestResult3,
			TargetTestComparison = CreateTestComparisonResult(rawRegressionTest.TargetTestComparison),
			RepairedTestComparison = CreateTestComparisonResult(rawRegressionTest.RepairedTestComparison),
			TargetTestComparisonExplanation = rawRegressionTest.TargetTestComparison?.Explanation,
			RepairedTestComparisonExplanation = rawRegressionTest.RepairedTestComparison?.Explanation,
			Outcome = rawRegressionTest.ProcessOutcome,
			Comment = rawRegressionTest.Comment
		};
	}

	private static AiVerificationTestComparisonResult? CreateTestComparisonResult(RawTestComparison? rawTestComparison)
	{
		if (rawTestComparison == null)
		{
			return null;
		}
		return new AiVerificationTestComparisonResult
		{
			Outcome = rawTestComparison.Outcome,
			Explanation = rawTestComparison.Explanation
		};
	}

	private static AiVerificationUnitTestResult? CreateUnitTestResult(string aiVerificationOutputPath, string codeUnitName, string testType, int testId, RawUnitTest? rawUnitTest, ILogger? logger = null)
	{
		if (rawUnitTest == null)
		{
			logger?.LogDebug("{CodeUnit}: {TestType} unit test is null - skipping", codeUnitName, testType);
			return null;
		}
		logger?.LogDebug("{CodeUnit}: Creating {TestType} unit test (id={TestId})", codeUnitName, testType, testId);
		string path = GenerateCodeUnitPathFragment(codeUnitName);
		string path2 = Path.Combine(aiVerificationOutputPath, "tests_sql", path, testType + "_tests");
		string text = Path.Combine(path2, $"test{testId}.sql");
		string executionResultsFilePath = Path.Combine(path2, $".test{testId}-results.json");
		logger?.LogDebug("{CodeUnit}: Test file path: {Path}", codeUnitName, text);
		return UnitTestResultMapper.MapUnitTestResultFromRaw(text, executionResultsFilePath, rawUnitTest, logger);
	}

	private static string GenerateCodeUnitPathFragment(string codeUnitName)
	{
		CodeUnitIdentifierParts codeUnitIdentifierParts = CodeUnitIdentifierParts.FromIdentifier(CodeUnitIdentifierParts.FromIdentifier(codeUnitName).GetNameVariation(includeDatabase: true, includeSchema: true, includeQuotes: false));
		string pathFragment = ((codeUnitIdentifierParts.Parameters == null) ? codeUnitIdentifierParts.Name : $"{codeUnitIdentifierParts.Name}_{codeUnitIdentifierParts.Parameters.Length}params");
		pathFragment = TruncatePathFragment(pathFragment);
		if (codeUnitIdentifierParts.Schema == null)
		{
			return pathFragment;
		}
		string text = TruncatePathFragment(codeUnitIdentifierParts.Schema);
		if (codeUnitIdentifierParts.Database != null)
		{
			return Path.Combine(TruncatePathFragment(codeUnitIdentifierParts.Database), text, pathFragment);
		}
		return Path.Combine(text, pathFragment);
	}

	private static string TruncatePathFragment(string pathFragment, int maxLength = 40)
	{
		if (pathFragment.Length <= maxLength)
		{
			return pathFragment;
		}
		string text = RandomStringGenerator.GenerateRandomString(8, allowUpperCaseLetters: true, allowLowerCaseLetters: true, allowDigits: true, allowSymbols: false);
		return pathFragment.Substring(0, maxLength - 8 - 1) + "_" + text;
	}
}
