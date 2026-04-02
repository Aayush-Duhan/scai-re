using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Snowflake.AiVerification.Models.Status;
using Snowflake.AiVerification.Models.Status.Raw;
using Snowflake.AiVerification.Utils;

namespace Snowflake.AiVerification.Jobs.Mappers;

public static class RegressionTestResultMapper
{
	private const string ExecutedOutcome = "EXECUTED";

	private const string GeneratedOutcome = "GENERATED";

	private const string TestsSqlDirectory = "tests_sql";

	public static RegressionTestResult MapCodeUnitTestToRegressionTestResult(string aiVerificationOutputPath, string codeUnitId, int testId, RawCodeUnitTest rawCodeUnitTest, ILogger? logger = null)
	{
		string outcome = DetermineTestOutcome(rawCodeUnitTest);
		TestComparisonResult testComparisonResult = null;
		TestComparisonResult testComparisonResult2 = null;
		if (!string.IsNullOrWhiteSpace(rawCodeUnitTest.ConvertedOutputEval))
		{
			testComparisonResult = new TestComparisonResult
			{
				Outcome = (rawCodeUnitTest.ConvertedOutputEval.Equals("PASS", StringComparison.OrdinalIgnoreCase) ? "PASS" : "FAIL"),
				Explanation = "Converted output evaluation: " + rawCodeUnitTest.ConvertedOutputEval
			};
		}
		if (!string.IsNullOrWhiteSpace(rawCodeUnitTest.FixedOutputEval))
		{
			testComparisonResult2 = new TestComparisonResult
			{
				Outcome = (rawCodeUnitTest.FixedOutputEval.Equals("PASS", StringComparison.OrdinalIgnoreCase) ? "PASS" : "FAIL"),
				Explanation = "Fixed output evaluation: " + rawCodeUnitTest.FixedOutputEval
			};
		}
		string codeUnitPathFragment = GenerateCodeUnitPathFragment(codeUnitId);
		return new RegressionTestResult
		{
			SourceUnitTest = CreateUnitTestResult(aiVerificationOutputPath, codeUnitPathFragment, "source", testId, rawCodeUnitTest.Source, rawCodeUnitTest.SourceExecResults, logger),
			TargetUnitTest = CreateUnitTestResult(aiVerificationOutputPath, codeUnitPathFragment, "converted", testId, rawCodeUnitTest.Target, rawCodeUnitTest.ConvertedExecResults, logger),
			FixedUnitTest = CreateUnitTestResultFromExecResults(aiVerificationOutputPath, codeUnitPathFragment, "fixed", testId, rawCodeUnitTest.FixedExecResults, logger),
			TargetTestComparison = testComparisonResult,
			RepairedTestComparison = testComparisonResult2,
			TargetTestComparisonExplanation = testComparisonResult?.Explanation,
			RepairedTestComparisonExplanation = testComparisonResult2?.Explanation,
			Outcome = outcome,
			Comment = rawCodeUnitTest.Comment
		};
	}

	private static string DetermineTestOutcome(RawCodeUnitTest rawCodeUnitTest)
	{
		if (rawCodeUnitTest.SourceExecResults == null && rawCodeUnitTest.ConvertedExecResults == null && rawCodeUnitTest.FixedExecResults == null)
		{
			return "PENDING";
		}
		if (!string.IsNullOrWhiteSpace(rawCodeUnitTest.FixedOutputEval))
		{
			if (!rawCodeUnitTest.FixedOutputEval.Equals("PASS", StringComparison.OrdinalIgnoreCase))
			{
				return "TEST_REPAIR_FAILURE";
			}
			return "TEST_REPAIR_EXECUTION_SUCCESS";
		}
		if (!string.IsNullOrWhiteSpace(rawCodeUnitTest.ConvertedOutputEval))
		{
			if (!rawCodeUnitTest.ConvertedOutputEval.Equals("PASS", StringComparison.OrdinalIgnoreCase))
			{
				return "TEST_REPAIR_FAILURE";
			}
			return "TEST_EXECUTION_SUCCESS";
		}
		return "PENDING";
	}

	private static UnitTestResult? CreateUnitTestResult(string aiVerificationOutputPath, string codeUnitPathFragment, string testType, int testId, RawTestSide? testSide, RawExecResults? execResults, ILogger? logger = null)
	{
		if (execResults == null)
		{
			return null;
		}
		return WriteUnitTestFiles(aiVerificationOutputPath, codeUnitPathFragment, testType, testId, "EXECUTED", () => GenerateTestCodeFromExecResults(execResults), () => SerializeExecutionResults(execResults), logger);
	}

	private static UnitTestResult? CreateUnitTestResultFromExecResults(string aiVerificationOutputPath, string codeUnitPathFragment, string testType, int testId, RawExecResults? execResults, ILogger? logger = null)
	{
		if (execResults == null)
		{
			return null;
		}
		return WriteUnitTestFiles(aiVerificationOutputPath, codeUnitPathFragment, testType, testId, "EXECUTED", () => GenerateTestCodeFromExecResults(execResults), () => SerializeExecutionResults(execResults), logger);
	}

	private static UnitTestResult WriteUnitTestFiles(string aiVerificationOutputPath, string codeUnitPathFragment, string testType, int testId, string generationOutcome, Func<string> writeTestCode, Func<string>? writeExecutionResults, ILogger? logger)
	{
		string path = Path.Combine(aiVerificationOutputPath, "tests_sql", codeUnitPathFragment, testType + "_tests");
		string text = Path.Combine(path, $"test{testId}.sql");
		string text2 = Path.Combine(path, $".test{testId}-results.json");
		try
		{
			FileSystemUtils.CreateParentDirectoryIfNotExists(text);
			File.WriteAllText(text, writeTestCode());
			if (writeExecutionResults != null)
			{
				string contents = writeExecutionResults();
				File.WriteAllText(text2, contents);
			}
		}
		catch (Exception ex)
		{
			logger?.LogWarning(ex, "Failed to write unit test files for {TestType}: {Message}", testType, ex.Message);
		}
		return new UnitTestResult
		{
			TestCodePath = text,
			ExecutionResultsPath = text2,
			GenerationOutcome = generationOutcome,
			Comment = null
		};
	}

	private static string GenerateTestCodeFromExecResults(RawExecResults execResults)
	{
		StringBuilder stringBuilder = new StringBuilder();
		AppendStatementsWithHeader(stringBuilder, "Dependencies", execResults.Dependencies);
		AppendStatementsWithHeader(stringBuilder, "Object", execResults.ObjectStatements);
		AppendStatementsWithHeader(stringBuilder, "Generated inserts", execResults.Inserts);
		AppendStatementsWithHeader(stringBuilder, "Generated calls", execResults.Calls);
		return stringBuilder.ToString();
	}

	private static void AppendStatementsWithHeader(StringBuilder builder, string header, List<RawExecStatement>? statements)
	{
		if (statements == null || !statements.Any())
		{
			return;
		}
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(3, 1, builder);
		handler.AppendLiteral("-- ");
		handler.AppendFormatted(header);
		builder.AppendLine(ref handler);
		builder.AppendLine();
		foreach (RawExecStatement statement in statements)
		{
			builder.AppendLine(statement.Statement);
			builder.AppendLine();
		}
	}

	private static string SerializeExecutionResults(RawExecResults execResults)
	{
		return JsonConvert.SerializeObject(new UnitTestExecutionResult
		{
			Dependencies = ConvertExecStatementsToResults(execResults.Dependencies),
			Objects = ConvertExecStatementsToResults(execResults.ObjectStatements),
			Inserts = ConvertExecStatementsToResults(execResults.Inserts),
			Calls = ConvertExecStatementsToResults(execResults.Calls)
		}, Formatting.Indented);
	}

	private static RawStatementExecutionResults[] ConvertExecStatementsToResults(List<RawExecStatement>? statements)
	{
		if (statements == null || !statements.Any())
		{
			return Array.Empty<RawStatementExecutionResults>();
		}
		return statements.Select((RawExecStatement s) => new RawStatementExecutionResults
		{
			Statement = s.Statement,
			Output = s.Output,
			ErrorMessage = s.Error
		}).ToArray();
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
