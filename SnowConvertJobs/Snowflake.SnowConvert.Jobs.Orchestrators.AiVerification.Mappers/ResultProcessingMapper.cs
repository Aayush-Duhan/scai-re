using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Databases.Snowflake.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Constants;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models.Raw;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Services.Interfaces;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Utils;
using Snowflake.SnowConvertDesktop.Common.Utils;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Mappers;

public static class ResultProcessingMapper
{
	private const int MaxParallelConnectionsForDownloads = 20;

	private const string CodeUnitJsonsDirectoryName = "code_unit_jsons";

	private const string ProgressFileName = "progress.json";

	public static async Task<List<AiVerificationCodeUnitStatus>> GetCodeUnitResults(string jobId, CodePaths codePaths, DateTime timestamp, RawJobStatus rawJobStatus, IEnumerable<AiVerificationCodeUnit> codeUnits, SnowflakeIdentifier targetStage, string tempWorkingDirectoryPath, IExtendedFileTransferService fileTransferService, string agentJobStatus, ILogger? logger = null)
	{
		ConcurrentQueue<Func<Task<AiVerificationCodeUnitStatus>>> subTasks = new ConcurrentQueue<Func<Task<AiVerificationCodeUnitStatus>>>(CreateSubTasksForGetCodeUnitResults(jobId, codePaths, timestamp, rawJobStatus, codeUnits, targetStage, tempWorkingDirectoryPath, fileTransferService, agentJobStatus, logger));
		List<Task> list = new List<Task>();
		List<AiVerificationCodeUnitStatus> results = new List<AiVerificationCodeUnitStatus>();
		for (int i = 0; i < 20; i++)
		{
			list.Add(ConsumeAsync(subTasks, results));
		}
		await Task.WhenAll(list);
		int num = results.Count((AiVerificationCodeUnitStatus r) => !string.IsNullOrEmpty(r.FixedCodePath));
		int num2 = results.Count((AiVerificationCodeUnitStatus r) => r.Tests.Count > 0);
		logger?.LogInformation("Code unit results processed: {Total} total, {WithFixedCode} with fixed code, {WithTests} with tests", results.Count, num, num2);
		foreach (var item in from r in results
			group r by r.Type ?? "UNKNOWN" into g
			select new
			{
				Type = g.Key,
				Total = g.Count(),
				WithFix = g.Count((AiVerificationCodeUnitStatus r) => !string.IsNullOrEmpty(r.FixedCodePath))
			})
		{
			logger?.LogInformation("  {Type}: {Total} total, {WithFix} with fixed code", item.Type, item.Total, item.WithFix);
		}
		AiVerificationCodeUnitStatus aiVerificationCodeUnitStatus = results.FirstOrDefault((AiVerificationCodeUnitStatus r) => !string.IsNullOrEmpty(r.FixedCodePath));
		if (aiVerificationCodeUnitStatus != null)
		{
			logger?.LogInformation("Sample with fixed code: Id={Id}, Type={Type}, Path={Path}", aiVerificationCodeUnitStatus.Id, aiVerificationCodeUnitStatus.Type, aiVerificationCodeUnitStatus.FixedCodePath);
		}
		return results;
	}

	private static async Task ConsumeAsync(ConcurrentQueue<Func<Task<AiVerificationCodeUnitStatus>>> subTasks, List<AiVerificationCodeUnitStatus> results)
	{
		Func<Task<AiVerificationCodeUnitStatus>> result;
		while (subTasks.TryDequeue(out result))
		{
			AiVerificationCodeUnitStatus item = await result();
			lock (results)
			{
				results.Add(item);
			}
		}
	}

	private static IEnumerable<Func<Task<AiVerificationCodeUnitStatus>>> CreateSubTasksForGetCodeUnitResults(string jobId, CodePaths codePaths, DateTime timestamp, RawJobStatus rawJobStatus, IEnumerable<AiVerificationCodeUnit> codeUnits, SnowflakeIdentifier targetStage, string tempWorkingDirectoryPath, IExtendedFileTransferService fileTransferService, string agentJobStatus, ILogger? logger = null)
	{
		string codeUnitsJsonDirInStage = SnowflakeAccountConstants.GetOutputStageDirectoryStage(jobId, "code_unit_jsons");
		string codeUnitsJsonDirInLocal = Path.Combine(tempWorkingDirectoryPath, "code_unit_jsons");
		Dictionary<string, AiVerificationCodeUnit> codeUnitsDictionary = codeUnits.Where((AiVerificationCodeUnit o) => SelectedObjectsInterpreter.IsValidCodeUnitId(o.Id)).DistinctBy((AiVerificationCodeUnit o) => o.Id).ToDictionary((AiVerificationCodeUnit o) => o.Id);
		logger?.LogDebug("Processing {ProgressCount} code units from progress.json, {DictionaryCount} code units in local dictionary", rawJobStatus.CodeUnitsProgress.Count, codeUnitsDictionary.Count);
		List<string> values = rawJobStatus.CodeUnitsProgress.Keys.Take(3).ToList();
		List<string> values2 = codeUnitsDictionary.Keys.Take(3).ToList();
		logger?.LogDebug("Sample progress.json keys: [{ProgressKeys}], Sample dictionary keys: [{DictionaryKeys}]", string.Join(", ", values), string.Join(", ", values2));
		int matchCount = 0;
		int skipCount = 0;
		foreach (KeyValuePair<string, RawCodeUnitProgress> item in rawJobStatus.CodeUnitsProgress)
		{
			var (text2, progress) = (KeyValuePair<string, RawCodeUnitProgress>)(ref item);
			if (!codeUnitsDictionary.TryGetValue(text2, out AiVerificationCodeUnit codeUnit))
			{
				skipCount++;
				if (skipCount <= 5)
				{
					logger?.LogDebug("Code unit '{CodeUnitName}' not found in dictionary - skipping", text2);
				}
				continue;
			}
			matchCount++;
			string sourceCodePath = Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Utils.FileSystemUtils.ComputeFullSourcePath(codePaths, codeUnit.SourcePath);
			string convertedCodePath = Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Utils.FileSystemUtils.ComputeFullConvertedPath(codePaths, codeUnit.ConvertedPath);
			logger?.LogDebug("Code unit '{CodeUnitName}': Status={Status}, SourcePath={SourcePath}, ConvertedPath={ConvertedPath}", text2, progress.Status, codeUnit.SourcePath ?? "null", codeUnit.ConvertedPath ?? "null");
			if (progress.Status == "IN_PROGRESS")
			{
				yield return () => Task.FromResult(AiVerificationCodeUnitStatus.CreateInProgressCodeUnitStatus(codeUnit.Id, codeUnit.Type, timestamp, sourceCodePath, convertedCodePath));
				continue;
			}
			bool flag;
			switch (progress.Status)
			{
			case "FINISHED":
			case "FAILED":
			case "FINISHED_WITH_ERROR":
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (flag)
			{
				yield return () => CreateCodeUnitStatusFromJson(jobId, codeUnit, progress, timestamp, codePaths, targetStage, codeUnitsJsonDirInLocal, codeUnitsJsonDirInStage, fileTransferService, logger);
			}
			else if ((agentJobStatus == "CANCELLED" || agentJobStatus == "FAILED") ? true : false)
			{
				yield return () => Task.FromResult(AiVerificationCodeUnitStatus.CreateCouldNotVerifyCodeUnitsStatus(codeUnit.Id, codeUnit.Type, timestamp, sourceCodePath, convertedCodePath));
			}
			else
			{
				yield return () => Task.FromResult(AiVerificationCodeUnitStatus.CreatePendingCodeUnitStatus(codeUnit.Id, codeUnit.Type, timestamp, sourceCodePath, convertedCodePath));
			}
		}
	}

	private static async Task<AiVerificationCodeUnitStatus> CreateCodeUnitStatusFromJson(string jobId, AiVerificationCodeUnit codeUnit, RawCodeUnitProgress progress, DateTime timestamp, CodePaths codePaths, SnowflakeIdentifier targetStage, string tempWorkingDirectoryPath, string codeUnitsJsonDirInStage, IExtendedFileTransferService fileTransferService, ILogger? logger = null)
	{
		string text = Path.GetFileName(progress.JsonFilePath) ?? throw new InvalidOperationException("Failed to get file name from path: " + progress.JsonFilePath);
		string fullPath = Path.Combine(tempWorkingDirectoryPath, text);
		string text2 = Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Utils.FileSystemUtils.CombineStagePath(codeUnitsJsonDirInStage, text);
		if (!File.Exists(fullPath))
		{
			logger?.LogDebug("Downloading code unit JSON: {CodeUnitId} from {StagePath}", codeUnit.Id, text2);
			await fileTransferService.GetFileAsync(targetStage, text2, tempWorkingDirectoryPath);
			logger?.LogDebug("Downloaded code unit JSON: {CodeUnitId}", codeUnit.Id);
		}
		else
		{
			logger?.LogDebug("Code unit JSON already exists locally: {CodeUnitId}", codeUnit.Id);
		}
		RawCodeUnitStatus codeUnitStatus = null;
		Exception lastException = null;
		try
		{
			codeUnitStatus = await ErrorManagement.Retry(async delegate
			{
				RawCodeUnitStatus rawCodeUnitStatus = await CodeUnitStatusMapper.ReadRawCodeUnitStatusAsync(fullPath);
				if (rawCodeUnitStatus == null)
				{
					throw new InvalidOperationException("Failed to read RawCodeUnitStatus from file: " + fullPath);
				}
				return (true, rawCodeUnitStatus);
			}, null, 5, 3000);
		}
		catch (Exception ex)
		{
			lastException = ex;
			logger?.LogError(ex, "{CodeUnit}: Failed to parse JSON from {Path}: {Message}", codeUnit.Id, fullPath, ex.Message);
		}
		if (codeUnitStatus == null)
		{
			logger?.LogWarning("{CodeUnit}: JSON parsing failed (exception: {ExMessage}), returning failed status", codeUnit.Id, lastException?.Message ?? "null result");
			string sourceCodePath = Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Utils.FileSystemUtils.ComputeFullSourcePath(codePaths, codeUnit.SourcePath);
			string convertedCodePath = Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Utils.FileSystemUtils.ComputeFullConvertedPath(codePaths, codeUnit.ConvertedPath);
			return AiVerificationCodeUnitStatus.CreateFailedCodeUnitStatus(codeUnit.Id, codeUnit.Type, timestamp, sourceCodePath, convertedCodePath);
		}
		logger?.LogDebug("{CodeUnit}: JSON parsed successfully, RegressionTests={Count}", codeUnit.Id, codeUnitStatus.RegressionTests?.Count ?? 0);
		return CodeUnitStatusMapper.MapCodeUnitStatusFromRaw(jobId, timestamp, codePaths, codeUnitStatus, progress, codeUnit, logger);
	}
}
