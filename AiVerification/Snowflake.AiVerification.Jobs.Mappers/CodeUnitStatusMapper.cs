using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Snowflake.AiVerification.Models;
using Snowflake.AiVerification.Models.Status;
using Snowflake.AiVerification.Models.Status.Raw;
using Snowflake.AiVerification.Utils;

namespace Snowflake.AiVerification.Jobs.Mappers;

public static class CodeUnitStatusMapper
{
	public static async Task<RawCodeUnitStatus?> ReadRawCodeUnitStatusAsync(string jsonFilePath, bool useReportFile)
	{
		string value = await File.ReadAllTextAsync(jsonFilePath);
		try
		{
			if (useReportFile)
			{
				return JsonConvert.DeserializeObject<RawCodeUnitStatus>(value) ?? throw new InvalidOperationException("Deserialization returned null for file: " + jsonFilePath);
			}
			LegacyRawCodeUnitStatus legacyRawCodeUnitStatus = JsonConvert.DeserializeObject<LegacyRawCodeUnitStatus>(value);
			if (legacyRawCodeUnitStatus?.CodeUnit == null)
			{
				throw new InvalidOperationException("Legacy deserialization failed or CodeUnit is null for file: " + jsonFilePath);
			}
			string outcome = string.Empty;
			if (legacyRawCodeUnitStatus.RegressionTests != null && legacyRawCodeUnitStatus.RegressionTests.Count > 0)
			{
				LegacyRawRegressionTest legacyRawRegressionTest = legacyRawCodeUnitStatus.RegressionTests[0];
				if (!string.IsNullOrEmpty(legacyRawRegressionTest.ProcessOutcome))
				{
					outcome = legacyRawRegressionTest.ProcessOutcome;
				}
			}
			List<RawCodeUnitTest> tests = null;
			if (legacyRawCodeUnitStatus.RegressionTests != null && legacyRawCodeUnitStatus.RegressionTests.Count > 0)
			{
				tests = legacyRawCodeUnitStatus.RegressionTests.Select((LegacyRawRegressionTest rt) => new RawCodeUnitTest
				{
					Source = new RawTestSide
					{
						Inserts = ((rt.SourceUnitTest?.Script?.Inserts != null) ? string.Join("\n", rt.SourceUnitTest.Script.Inserts) : null),
						Calls = ((rt.SourceUnitTest?.Script?.Calls != null) ? string.Join("\n", rt.SourceUnitTest.Script.Calls) : null)
					},
					Target = new RawTestSide
					{
						Inserts = ((rt.TargetUnitTest?.Script?.Inserts != null) ? string.Join("\n", rt.TargetUnitTest.Script.Inserts) : null),
						Calls = ((rt.TargetUnitTest?.Script?.Calls != null) ? string.Join("\n", rt.TargetUnitTest.Script.Calls) : null)
					},
					SourceExecResults = MapExecutionResults(rt.SourceUnitTest?.ExecutionResults),
					ConvertedExecResults = MapExecutionResults(rt.TargetUnitTest?.ExecutionResults),
					FixedExecResults = MapExecutionResults(rt.RepairedUnitTest?.ExecutionResults),
					ConvertedOutputEval = rt.TargetTestComparison?.Outcome,
					FixedOutputEval = rt.RepairedTestComparison?.Outcome,
					Comment = rt.Comment
				}).ToList();
			}
			return new RawCodeUnitStatus
			{
				Id = legacyRawCodeUnitStatus.CodeUnit.Name,
				CodeUnitType = legacyRawCodeUnitStatus.CodeUnit.Type,
				Outcome = outcome,
				Source = new RawCodeArtifact
				{
					FilePath = legacyRawCodeUnitStatus.CodeUnit.SourcePath,
					ObjectDefinition = null
				},
				Converted = new RawCodeArtifact
				{
					FilePath = legacyRawCodeUnitStatus.CodeUnit.ConvertedPath,
					ObjectDefinition = null
				},
				NumLlmInvokes = 0,
				Tests = tests
			};
		}
		catch (JsonException ex)
		{
			throw new InvalidOperationException("Failed to deserialize JSON file '" + jsonFilePath + "': " + ex.Message, ex);
		}
		catch (Exception ex2)
		{
			throw new InvalidOperationException("Failed to read JSON file '" + jsonFilePath + "': " + ex2.Message, ex2);
		}
	}

	public static CodeUnitStatus MapCodeUnitStatusFromRaw(string jobId, DateTime timestamp, CodePaths codePaths, RawCodeUnitStatus rawCodeUnitStatus, RawCodeUnitProgress progress, CodeUnit? fallbackCodeUnit = null, ILogger? logger = null)
	{
		string aiVerificationOutputPath = Path.Join(codePaths.AiVerificationOutputPath, jobId);
		string id = rawCodeUnitStatus.Id;
		List<RegressionTestResult> regressionTestResultFromRaw = GetRegressionTestResultFromRaw(aiVerificationOutputPath, id, rawCodeUnitStatus, logger);
		string relativePath = rawCodeUnitStatus.Source.FilePath ?? fallbackCodeUnit?.SourcePath;
		string sourceCodePath = FileSystemUtils.ComputeFullSourcePath(codePaths, relativePath);
		string relativePath2 = rawCodeUnitStatus.Converted.FilePath ?? fallbackCodeUnit?.ConvertedPath;
		string convertedCodePath = FileSystemUtils.ComputeFullConvertedPath(codePaths, relativePath2);
		return new CodeUnitStatus
		{
			Id = id,
			Type = rawCodeUnitStatus.CodeUnitType,
			Timestamp = timestamp,
			SourceCodePath = sourceCodePath,
			ConvertedCodePath = convertedCodePath,
			FixedCodePath = WriteRepairedCodeToFile(aiVerificationOutputPath, rawCodeUnitStatus),
			Tests = regressionTestResultFromRaw,
			UiStatus = GetUiStatus(regressionTestResultFromRaw.FirstOrDefault(), progress, rawCodeUnitStatus.Outcome)
		};
	}

	private static string GetUiStatus(RegressionTestResult? regressionTestResult, RawCodeUnitProgress progress, string outcome)
	{
		switch (outcome)
		{
		case "SYSTEM_ERROR":
		case "TEST_TRANSLATION_FAILURE":
			return "WITH_ISSUES";
		case "CONVERTED_OBJECT_FIX_ATTEMPT_FAILED":
		case "SOURCE_DEPENDENCY_EXECUTION_FAILURE":
		case "CONVERTED_DEPENDENCY_FAILURE":
		case "SOURCE_OBJECT_EXECUTION_FAILURE":
			return "COULD_NOT_BE_PROCESSED";
		default:
			if (regressionTestResult == null)
			{
				if (!(progress.Status == "FINISHED_WITH_ERROR"))
				{
					return "PENDING";
				}
				return "COULD_NOT_BE_PROCESSED";
			}
			switch (regressionTestResult.Outcome)
			{
			case "PENDING":
				return "PENDING";
			case "TEST_EXECUTION_SUCCESS":
				if (regressionTestResult.TargetTestComparison == null)
				{
					return "COULD_NOT_BE_PROCESSED";
				}
				switch (regressionTestResult.TargetTestComparison.Outcome)
				{
				case "PASS":
				case "PASS_PARTIAL":
					return "VERIFIED_BY_AI";
				case "FAIL":
					return "WITH_ISSUES";
				default:
					return "COULD_NOT_BE_PROCESSED";
				}
			case "TEST_REPAIR_EXECUTION_SUCCESS":
				if (regressionTestResult.RepairedTestComparison == null)
				{
					return "WITH_ISSUES";
				}
				switch (regressionTestResult.RepairedTestComparison.Outcome)
				{
				case "PASS":
				case "PASS_PARTIAL":
					return "SUGGESTED_FIXES_WITH_AI";
				case "FAIL":
					return "WITH_ISSUES";
				default:
					return "COULD_NOT_BE_PROCESSED";
				}
			case "TEST_REPAIR_FAILURE":
				return "WITH_ISSUES";
			case "TEST_GENERATION_FAILURE":
				if (!regressionTestResult.SourceUnitTest.HasValue)
				{
					break;
				}
				goto case "INITIAL_CHECK_FOR_SOURCE_FAILURE";
			case "INITIAL_CHECK_FOR_SOURCE_FAILURE":
			{
				if (!regressionTestResult.SourceUnitTest.HasValue)
				{
					return "COULD_NOT_BE_PROCESSED";
				}
				string generationOutcome2 = regressionTestResult.SourceUnitTest.Value.GenerationOutcome;
				if (generationOutcome2 == "DEPENDENCIES_DEFINITION_ERROR" || generationOutcome2 == "TESTED_OBJECT_DEFINITION_ERROR")
				{
					return "WITH_ISSUES";
				}
				return "COULD_NOT_BE_PROCESSED";
			}
			case "TEST_TRANSLATION_FAILURE":
				if (!regressionTestResult.TargetUnitTest.HasValue)
				{
					break;
				}
				goto case "INITIAL_CHECK_FOR_TARGET_FAILURE";
			case "INITIAL_CHECK_FOR_TARGET_FAILURE":
			{
				if (!regressionTestResult.TargetUnitTest.HasValue)
				{
					return "COULD_NOT_BE_PROCESSED";
				}
				string generationOutcome = regressionTestResult.TargetUnitTest.Value.GenerationOutcome;
				if (generationOutcome == "DEPENDENCIES_DEFINITION_ERROR" || generationOutcome == "TESTED_OBJECT_DEFINITION_ERROR")
				{
					return "WITH_ISSUES";
				}
				return "COULD_NOT_BE_PROCESSED";
			}
			}
			return "COULD_NOT_BE_PROCESSED";
		}
	}

	private static List<RegressionTestResult> GetRegressionTestResultFromRaw(string aiVerificationOutputPath, string codeUnitId, RawCodeUnitStatus rawCodeUnitStatus, ILogger? logger = null)
	{
		int num = 0;
		List<RegressionTestResult> list = new List<RegressionTestResult>();
		if (rawCodeUnitStatus.Tests != null)
		{
			foreach (RawCodeUnitTest test in rawCodeUnitStatus.Tests)
			{
				list.Add(RegressionTestResultMapper.MapCodeUnitTestToRegressionTestResult(aiVerificationOutputPath, codeUnitId, num++, test, logger));
			}
		}
		return list;
	}

	private static string? WriteRepairedCodeToFile(string aiVerificationOutputPath, RawCodeUnitStatus rawCodeUnitStatus)
	{
		if (rawCodeUnitStatus.Fixed != null && !string.IsNullOrWhiteSpace(rawCodeUnitStatus.Fixed.ObjectDefinition))
		{
			string text = rawCodeUnitStatus.Fixed.FilePath ?? rawCodeUnitStatus.Source.FilePath;
			if (string.IsNullOrWhiteSpace(text))
			{
				return null;
			}
			string text2 = Path.Join(aiVerificationOutputPath, "fixed", FileSystemUtils.FormatPathFragmentIfNeeded(text));
			FileSystemUtils.CreateParentDirectoryIfNotExists(text2);
			File.WriteAllText(text2, rawCodeUnitStatus.Fixed.ObjectDefinition);
			return text2;
		}
		return null;
	}

	private static RawExecResults? MapExecutionResults(LegacyRawUnitTestExecutionResults? legacyResults)
	{
		if (legacyResults == null)
		{
			return null;
		}
		return new RawExecResults
		{
			Dependencies = legacyResults.Dependencies?.Select((RawStatementExecutionResults s) => new RawExecStatement
			{
				Statement = s.Statement,
				Output = s.Output,
				Error = s.ErrorMessage
			}).ToList(),
			ObjectStatements = legacyResults.Objects?.Select((RawStatementExecutionResults s) => new RawExecStatement
			{
				Statement = s.Statement,
				Output = s.Output,
				Error = s.ErrorMessage
			}).ToList(),
			Inserts = legacyResults.Inserts?.Select((RawStatementExecutionResults s) => new RawExecStatement
			{
				Statement = s.Statement,
				Output = s.Output,
				Error = s.ErrorMessage
			}).ToList(),
			Calls = legacyResults.Calls?.Select((RawStatementExecutionResults s) => new RawExecStatement
			{
				Statement = s.Statement,
				Output = s.Output,
				Error = s.ErrorMessage
			}).ToList()
		};
	}
}
