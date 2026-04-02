using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models.Raw;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Utils;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Mappers;

public static class CodeUnitStatusMapper
{
	private const string FixedCodeDirectoryName = "fixed";

	public static async Task<RawCodeUnitStatus?> ReadRawCodeUnitStatusAsync(string jsonFilePath)
	{
		try
		{
			return JsonConvert.DeserializeObject<RawCodeUnitStatus>(await File.ReadAllTextAsync(jsonFilePath));
		}
		catch (JsonException ex)
		{
			throw new InvalidOperationException(ex.Message, ex);
		}
		catch (Exception ex2)
		{
			throw new InvalidOperationException("Failed to read JSON file '" + jsonFilePath + "': " + ex2.Message, ex2);
		}
	}

	public static AiVerificationCodeUnitStatus MapCodeUnitStatusFromRaw(string jobId, DateTime timestamp, CodePaths codePaths, RawCodeUnitStatus rawCodeUnitStatus, RawCodeUnitProgress progress, AiVerificationCodeUnit? fallbackCodeUnit = null, ILogger? logger = null)
	{
		string text = Path.Join(codePaths.AiVerificationOutputPath, jobId);
		string name = rawCodeUnitStatus.CodeUnit.Name;
		logger?.LogDebug("MapCodeUnitStatusFromRaw: {CodeUnitId}, OutputPath={OutputPath}, RawSourcePath={RawSourcePath}, FallbackSourcePath={FallbackSourcePath}", name, text, rawCodeUnitStatus.CodeUnit.SourcePath ?? "null", fallbackCodeUnit?.SourcePath ?? "null");
		List<AiVerificationRegressionTestResult> regressionTestResultFromRaw = GetRegressionTestResultFromRaw(text, name, rawCodeUnitStatus, logger);
		string relativePath = rawCodeUnitStatus.CodeUnit.SourcePath ?? fallbackCodeUnit?.SourcePath;
		string sourceCodePath = FileSystemUtils.ComputeFullSourcePath(codePaths, relativePath);
		string relativePath2 = rawCodeUnitStatus.CodeUnit.ConvertedPath ?? fallbackCodeUnit?.ConvertedPath;
		string convertedCodePath = FileSystemUtils.ComputeFullConvertedPath(codePaths, relativePath2);
		return new AiVerificationCodeUnitStatus
		{
			Id = name,
			Type = rawCodeUnitStatus.CodeUnit.Type,
			Timestamp = timestamp,
			SourceCodePath = sourceCodePath,
			ConvertedCodePath = convertedCodePath,
			FixedCodePath = WriteRepairedCodeToFile(text, rawCodeUnitStatus, logger),
			Tests = regressionTestResultFromRaw,
			UiStatus = GetUiStatus(regressionTestResultFromRaw.FirstOrDefault(), progress)
		};
	}

	private static string GetUiStatus(AiVerificationRegressionTestResult? regressionTestResult, RawCodeUnitProgress progress)
	{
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

	private static List<AiVerificationRegressionTestResult> GetRegressionTestResultFromRaw(string aiVerificationOutputPath, string codeUnitId, RawCodeUnitStatus rawCodeUnitStatus, ILogger? logger = null)
	{
		logger?.LogDebug("{CodeUnit}: Processing {Count} regression tests, output path: {OutputPath}", codeUnitId, rawCodeUnitStatus.RegressionTests?.Count ?? 0, aiVerificationOutputPath);
		if (rawCodeUnitStatus.RegressionTests == null || rawCodeUnitStatus.RegressionTests.Count == 0)
		{
			logger?.LogWarning("{CodeUnit}: No regression tests found in raw status", codeUnitId);
			return new List<AiVerificationRegressionTestResult>();
		}
		int num = 0;
		List<AiVerificationRegressionTestResult> list = new List<AiVerificationRegressionTestResult>();
		foreach (RawRegressionTest regressionTest in rawCodeUnitStatus.RegressionTests)
		{
			logger?.LogDebug("{CodeUnit}: Processing regression test {TestId}", codeUnitId, num);
			list.Add(RegressionTestResultMapper.MapRegressionTestResultFromRaw(aiVerificationOutputPath, codeUnitId, num++, regressionTest, logger));
		}
		int num2 = list.Count((AiVerificationRegressionTestResult r) => r.SourceUnitTest?.TestCodePath != null);
		int num3 = list.Count((AiVerificationRegressionTestResult r) => r.TargetUnitTest?.TestCodePath != null);
		int num4 = list.Count((AiVerificationRegressionTestResult r) => r.FixedUnitTest?.TestCodePath != null);
		logger?.LogInformation("{CodeUnit}: {Total} regression tests - {WithSource} source, {WithTarget} target, {WithFixed} fixed test files written", codeUnitId, list.Count, num2, num3, num4);
		return list;
	}

	private static string? WriteRepairedCodeToFile(string aiVerificationOutputPath, RawCodeUnitStatus rawCodeUnitStatus, ILogger? logger = null)
	{
		string name = rawCodeUnitStatus.CodeUnit.Name;
		if (rawCodeUnitStatus.CodeUnit.SourcePath == null)
		{
			logger?.LogDebug("No SourcePath for {CodeUnit} - skipping fixed code write", name);
			return null;
		}
		List<string> list = new List<string>();
		int num = 0;
		int count = rawCodeUnitStatus.RegressionTests.Count;
		logger?.LogDebug("{CodeUnit}: Processing {TotalTests} regression tests for fixed code", name, count);
		foreach (RawRegressionTest regressionTest in rawCodeUnitStatus.RegressionTests)
		{
			if (regressionTest.RepairedUnitTest == null)
			{
				logger?.LogDebug("{CodeUnit}: RepairedUnitTest is null (outcome: {Outcome})", name, regressionTest.ProcessOutcome);
				continue;
			}
			string text = regressionTest.RepairedUnitTest?.Script.Object;
			if (!string.IsNullOrEmpty(text))
			{
				num++;
				list.Add(text);
				logger?.LogDebug("{CodeUnit}: Found repaired code ({Length} chars)", name, text.Length);
			}
			else
			{
				logger?.LogDebug("{CodeUnit}: RepairedUnitTest.Script.Object is null/empty", name);
			}
		}
		if (list.Count == 0 || string.IsNullOrWhiteSpace(list.Last()))
		{
			logger?.LogDebug("{CodeUnit}: No repaired code - {TestsWithRepaired}/{TotalTests} tests had RepairedUnitTest.Script.Object", name, num, count);
			return null;
		}
		string text2 = list.Last();
		string text3 = Path.Join(aiVerificationOutputPath, "fixed", FileSystemUtils.FormatPathFragmentIfNeeded(rawCodeUnitStatus.CodeUnit.SourcePath));
		FileSystemUtils.CreateParentDirectoryIfNotExists(text3);
		File.WriteAllText(text3, text2);
		logger?.LogInformation("{CodeUnit}: Wrote fixed code ({Length} chars) to {FilePath}", name, text2.Length, text3);
		return text3;
	}
}
