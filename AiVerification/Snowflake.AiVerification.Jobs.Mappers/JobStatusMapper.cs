using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.AiVerification.Constants;
using Snowflake.AiVerification.Interfaces;
using Snowflake.AiVerification.Models;
using Snowflake.AiVerification.Models.Status;
using Snowflake.AiVerification.Models.Status.Raw;
using Snowflake.AiVerification.Utils;
using Snowflake.SnowConvertDesktop.Common.Utils;

namespace Snowflake.AiVerification.Jobs.Mappers;

public static class JobStatusMapper
{
	private const int MaxParallelConnectionToUseForUploads = 20;

	public static async Task<JobStatus?> MapJobStatusFromRaw(string migrationProjectId, string jobId, CodePaths codePaths, List<CodeUnit> codeUnits, RawJobStatus? rawJobStatus, string exitCode, SnowflakeIdentifier targetStage, string tempWorkingDirectoryPath, IExtendedFileTransferService fileTransferService, string agentJobStatus, ILogger? logger = null)
	{
		if (rawJobStatus == null)
		{
			return null;
		}
		DateTime timestamp = rawJobStatus.LastUpdateDatetime;
		List<CodeUnitStatus> codeUnitResults = await GetCodeUnitResults(jobId, codePaths, timestamp, rawJobStatus, codeUnits, targetStage, tempWorkingDirectoryPath, fileTransferService, agentJobStatus, logger);
		return new JobStatus
		{
			MigrationProjectId = migrationProjectId,
			Id = jobId,
			Status = JobStateMapper.MapStringToJobState(rawJobStatus.Status),
			ExitCode = exitCode,
			Timestamp = timestamp,
			ProcessedCodeUnits = rawJobStatus.NumProcessedCodeUnits,
			TotalCodeUnits = (rawJobStatus.NumAllCodeUnits ?? codeUnits.Count),
			CodeUnitResults = codeUnitResults
		};
	}

	public static async Task<List<CodeUnitStatus>> GetCodeUnitResults(string jobId, CodePaths codePaths, DateTime timestamp, RawJobStatus rawJobStatus, IEnumerable<CodeUnit> objects, SnowflakeIdentifier targetStage, string tempWorkingDirectoryPath, IExtendedFileTransferService fileTransferService, string agentJobStatus, ILogger? logger = null)
	{
		ConcurrentQueue<Func<Task<CodeUnitStatus>>> subTasks = new ConcurrentQueue<Func<Task<CodeUnitStatus>>>(CreateSubTasksForGetCodeUnitResults(jobId, codePaths, timestamp, rawJobStatus, objects, targetStage, tempWorkingDirectoryPath, fileTransferService, agentJobStatus, logger));
		List<Task> list = new List<Task>();
		List<CodeUnitStatus> results = new List<CodeUnitStatus>();
		for (int i = 0; i < 20; i++)
		{
			list.Add(ConsumeAsync(results));
		}
		await Task.WhenAll(list);
		return results;
		async Task ConsumeAsync(List<CodeUnitStatus> list2)
		{
			Func<Task<CodeUnitStatus>> result;
			while (subTasks.TryDequeue(out result))
			{
				CodeUnitStatus item = await result();
				lock (list2)
				{
					list2.Add(item);
				}
			}
		}
	}

	private static IEnumerable<Func<Task<CodeUnitStatus>>> CreateSubTasksForGetCodeUnitResults(string jobId, CodePaths codePaths, DateTime timestamp, RawJobStatus rawJobStatus, IEnumerable<CodeUnit> objects, SnowflakeIdentifier targetStage, string tempWorkingDirectoryPath, IExtendedFileTransferService fileTransferService, string agentJobStatus, ILogger? logger = null)
	{
		string codeUnitsJsonDirInLocal = Path.Combine(tempWorkingDirectoryPath, "code_unit_reports");
		Dictionary<string, CodeUnit> codeUnitsDictionary = objects.ToDictionary((CodeUnit o) => o.Id);
		foreach (KeyValuePair<string, RawCodeUnitProgress> item in rawJobStatus.CodeUnitsProgress)
		{
			var (key, progress) = (KeyValuePair<string, RawCodeUnitProgress>)(ref item);
			if (!codeUnitsDictionary.TryGetValue(key, out var codeUnit))
			{
				continue;
			}
			string sourceCodePath = Snowflake.AiVerification.Utils.FileSystemUtils.ComputeFullSourcePath(codePaths, codeUnit.SourcePath);
			string convertedCodePath = Snowflake.AiVerification.Utils.FileSystemUtils.ComputeFullConvertedPath(codePaths, codeUnit.ConvertedPath);
			if (progress.Status == "IN_PROGRESS")
			{
				yield return () => Task.FromResult(CodeUnitStatus.CreateInProgressCodeUnitStatus(codeUnit.Id, codeUnit.Type, timestamp, sourceCodePath, convertedCodePath));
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
				yield return () => CreateCodeUnitStatusFromJson(jobId, codeUnit, progress, timestamp, codePaths, targetStage, codeUnitsJsonDirInLocal, fileTransferService, logger);
			}
			else if ((agentJobStatus == "CANCELLED" || agentJobStatus == "FAILED") ? true : false)
			{
				yield return () => Task.FromResult(CodeUnitStatus.CreateCouldNotVerifyCodeUnitsStatus(codeUnit.Id, codeUnit.Type, timestamp, sourceCodePath, convertedCodePath));
			}
			else
			{
				yield return () => Task.FromResult(CodeUnitStatus.CreatePendingCodeUnitStatus(codeUnit.Id, codeUnit.Type, timestamp, sourceCodePath, convertedCodePath));
			}
		}
	}

	private static async Task<CodeUnitStatus> CreateCodeUnitStatusFromJson(string jobId, CodeUnit codeUnit, RawCodeUnitProgress progress, DateTime timestamp, CodePaths codePaths, SnowflakeIdentifier targetStage, string tempWorkingDirectoryPath, IExtendedFileTransferService fileTransferService, ILogger? logger = null)
	{
		bool useReportFile = !string.IsNullOrEmpty(progress.ReportFilePath);
		string text = (useReportFile ? progress.ReportFilePath : progress.JsonFilePath);
		if (string.IsNullOrEmpty(text))
		{
			throw new InvalidOperationException("Both ReportFilePath and JsonFilePath are null or empty for code unit: " + codeUnit.Id);
		}
		string text2 = Path.GetFileName(text) ?? throw new InvalidOperationException("Failed to get file name from path: " + text);
		string text3 = (useReportFile ? "code_unit_reports" : "code_unit_jsons");
		string text4 = Path.Combine(tempWorkingDirectoryPath, text3);
		string outputStageDirectoryStage = SnowflakeAccountConstants.GetOutputStageDirectoryStage(jobId, text3);
		string fullPath = Path.Combine(text4, text2);
		string sourceFilePath = Snowflake.AiVerification.Utils.FileSystemUtils.CombineStagePath(outputStageDirectoryStage, text2);
		if (!File.Exists(fullPath))
		{
			await fileTransferService.GetFileAsync(targetStage, sourceFilePath, text4);
		}
		RawCodeUnitStatus rawCodeUnitStatus = await ErrorManagement.Retry(async delegate
		{
			RawCodeUnitStatus rawCodeUnitStatus2 = await CodeUnitStatusMapper.ReadRawCodeUnitStatusAsync(fullPath, useReportFile);
			if (rawCodeUnitStatus2 == null)
			{
				throw new InvalidOperationException("Failed to read RawCodeUnitStatus from file: " + fullPath);
			}
			return (true, rawCodeUnitStatus2);
		}, null, 5, 3000);
		if (rawCodeUnitStatus == null)
		{
			string sourceCodePath = Snowflake.AiVerification.Utils.FileSystemUtils.ComputeFullSourcePath(codePaths, codeUnit.SourcePath);
			string convertedCodePath = Snowflake.AiVerification.Utils.FileSystemUtils.ComputeFullConvertedPath(codePaths, codeUnit.ConvertedPath);
			return CodeUnitStatus.CreateFailedCodeUnitStatus(codeUnit.Id, codeUnit.Type, timestamp, sourceCodePath, convertedCodePath);
		}
		return CodeUnitStatusMapper.MapCodeUnitStatusFromRaw(jobId, timestamp, codePaths, rawCodeUnitStatus, progress, codeUnit, logger);
	}
}
