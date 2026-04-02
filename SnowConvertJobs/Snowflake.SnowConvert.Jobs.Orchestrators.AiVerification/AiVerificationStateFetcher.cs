using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Constants;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Mappers;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models.Raw;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Results;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Services.Interfaces;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Utils;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification;

public class AiVerificationStateFetcher
{
	private readonly ILogger? _logger;

	public AiVerificationStateFetcher(ILogger? logger = null)
	{
		_logger = logger;
	}

	public async Task<AiVerificationStateData> FetchStateAsync(IExtendedFileTransferService fileTransferService, string migrationProjectId, string jobId, string agentStatus, string exitCode, AiVerificationAgentJobMode mode, CodePaths codePaths, List<AiVerificationCodeUnit> selectedObjects, bool downloadDetailedResults = true, string? jobType = null)
	{
		string tempWorkingDirectoryPath = FileSystemUtils.GenerateTempWorkingDirectoryPath(jobId);
		try
		{
			if (jobType == "ETL_VERIFICATION" && downloadDetailedResults)
			{
				_logger?.LogInformation("ETL verification job {JobId} - downloading bulk output files", jobId);
				await DownloadEtlVerificationResults(fileTransferService, jobId, codePaths.AiVerificationOutputPath);
				AiVerificationStateData result = AiVerificationStateData.FromSpcsState(migrationProjectId, jobId, agentStatus, exitCode, selectedObjects, mode, codePaths, 0, jobType);
				_logger?.LogInformation("ETL verification results downloaded to: {OutputPath}", codePaths.AiVerificationOutputPath);
				return result;
			}
			RawJobStatus rawJobStatus = await DownloadAndParseProgressFileAsync(fileTransferService, jobId, tempWorkingDirectoryPath);
			if (rawJobStatus == null)
			{
				_logger?.LogWarning("No progress.json file found for job {JobId}", jobId);
				AiVerificationStateData aiVerificationStateData = AiVerificationStateData.FromSpcsState(migrationProjectId, jobId, agentStatus, exitCode, selectedObjects, mode, codePaths, 0, jobType);
				if (aiVerificationStateData.Status == JobStatus.Failed)
				{
					string errorMessageFromExitCode = GetErrorMessageFromExitCode(exitCode);
					aiVerificationStateData.LastError = new UnexpectedError
					{
						InternalMessage = errorMessageFromExitCode
					};
					_logger?.LogWarning("Job {JobId} failed with exit code {ExitCode}: {ErrorMessage}", jobId, exitCode, errorMessageFromExitCode);
				}
				return aiVerificationStateData;
			}
			JobStatus status = JobStateMapper.MapSpcsStateToJobStatus(agentStatus);
			if (ShouldMarkAsFailedDueToTimeout(agentStatus, rawJobStatus, status))
			{
				status = JobStatus.Failed;
				exitCode = "AIV11";
			}
			DateTime timestamp = rawJobStatus.LastUpdateDatetime;
			_logger?.LogInformation("progress.json downloaded for job {JobId}: NumProcessed={Processed}, NumAll={Total}, CodeUnitsProgress={Count}", jobId, rawJobStatus.NumProcessedCodeUnits, rawJobStatus.NumAllCodeUnits, rawJobStatus.CodeUnitsProgress?.Count ?? 0);
			List<AiVerificationCodeUnitStatus> codeUnitResults = new List<AiVerificationCodeUnitStatus>();
			if (downloadDetailedResults)
			{
				_logger?.LogInformation("Job {JobId} has status {Status}. Fetching full results. JobType={JobType}", jobId, agentStatus, jobType ?? "null");
				if (jobType == "ETL_VERIFICATION")
				{
					_logger?.LogInformation("Job {JobId} is ETL_VERIFICATION - downloading bulk output files instead of code unit JSONs", jobId);
					await DownloadEtlVerificationResults(fileTransferService, jobId, codePaths.AiVerificationOutputPath);
					_logger?.LogInformation("ETL verification results downloaded to: {OutputPath}", codePaths.AiVerificationOutputPath);
				}
				else
				{
					codeUnitResults = await ResultProcessingMapper.GetCodeUnitResults(jobId, codePaths, timestamp, rawJobStatus, selectedObjects, SnowflakeAccountConstants.InputStage, tempWorkingDirectoryPath, fileTransferService, agentStatus, _logger);
					_logger?.LogInformation("Results processing completed for job {JobId}: {ResultCount} code units processed, output path: {OutputPath}", jobId, codeUnitResults.Count, codePaths.AiVerificationOutputPath);
					if (codeUnitResults.Count > 0)
					{
						AiVerificationCodeUnitStatus aiVerificationCodeUnitStatus = codeUnitResults.First();
						_logger?.LogDebug("Sample result: Id={Id}, FixedCodePath={FixedPath}, Tests={TestCount}", aiVerificationCodeUnitStatus.Id, aiVerificationCodeUnitStatus.FixedCodePath ?? "null", aiVerificationCodeUnitStatus.Tests.Count);
					}
				}
			}
			else
			{
				_logger?.LogDebug("Skipping detailed results download for quick status check (job status: {Status})", agentStatus);
			}
			return new AiVerificationStateData
			{
				MigrationProjectId = migrationProjectId,
				Id = jobId,
				Status = status,
				ExitCode = exitCode,
				ProcessedCodeUnits = rawJobStatus.NumProcessedCodeUnits,
				TotalCodeUnits = (rawJobStatus.NumAllCodeUnits ?? selectedObjects.Count),
				TargetCodeDirectoryPath = codePaths.AiVerificationOutputPath,
				StartTime = null,
				Timestamp = timestamp,
				CodeUnitResults = codeUnitResults,
				Mode = mode,
				JobType = jobType
			};
		}
		finally
		{
			CleanupTempDirectory(tempWorkingDirectoryPath, jobId);
		}
	}

	public async Task<RawJobStatus?> DownloadAndParseProgressFileAsync(IExtendedFileTransferService fileTransferService, string jobId, string tempWorkingDirectoryPath)
	{
		_ = 1;
		try
		{
			string outputStageDirectoryStage = SnowflakeAccountConstants.GetOutputStageDirectoryStage(jobId, "progress.json");
			_logger?.LogDebug("Downloading progress file from: {Path}", outputStageDirectoryStage);
			await fileTransferService.GetFileAsync(SnowflakeAccountConstants.InputStage, outputStageDirectoryStage, tempWorkingDirectoryPath);
			string path = Path.Combine(tempWorkingDirectoryPath, "progress.json");
			if (!File.Exists(path))
			{
				return null;
			}
			return JsonConvert.DeserializeObject<RawJobStatus>(await File.ReadAllTextAsync(path));
		}
		catch (Exception ex)
		{
			_logger?.LogError(ex, "Failed to download progress file for job {JobId}. Stage: {Stage}, Path: {Path}. Error: {Error}", jobId, SnowflakeAccountConstants.InputStage.AsFullyQualifiedName, SnowflakeAccountConstants.GetOutputStageDirectoryStage(jobId, "progress.json"), ex.Message);
			return null;
		}
	}

	public static bool ShouldMarkAsFailedDueToTimeout(string agentStatus, RawJobStatus rawJobStatus, JobStatus status)
	{
		if (agentStatus != "CANCELLED" && status == JobStatus.InProgress && rawJobStatus.LastUpdateDatetime < DateTime.UtcNow.AddMinutes(-30.0))
		{
			return true;
		}
		return false;
	}

	public static CodePaths CreateCodePaths(AiVerificationLoadingOptions loadingOptions)
	{
		return new CodePaths
		{
			SourceDirectoryPath = loadingOptions.SourceCodeDirectoryPath,
			ConvertedDirectoryPath = loadingOptions.ConvertedCodeDirectoryPath,
			AiVerificationOutputPath = loadingOptions.TargetCodeDirectoryPath
		};
	}

	private async Task DownloadEtlVerificationResults(IExtendedFileTransferService fileTransferService, string jobId, string targetOutputPath)
	{
		try
		{
			Directory.CreateDirectory(targetOutputPath);
			string outputStageDirectoryStage = SnowflakeAccountConstants.GetOutputStageDirectoryStage(jobId, string.Empty);
			_logger?.LogInformation("Downloading ETL verification results from stage: {StagePath} to {LocalPath}", outputStageDirectoryStage, targetOutputPath);
			await fileTransferService.GetDirectoryAsync(SnowflakeAccountConstants.InputStage, outputStageDirectoryStage, targetOutputPath);
			if (Directory.Exists(targetOutputPath))
			{
				string[] files = Directory.GetFiles(targetOutputPath, "*", SearchOption.AllDirectories);
				_logger?.LogInformation("Downloaded {FileCount} ETL verification result files to {OutputPath}", files.Length, targetOutputPath);
				string path = Path.Combine(targetOutputPath, "stats.json");
				string path2 = Path.Combine(targetOutputPath, "result.json");
				string path3 = Path.Combine(targetOutputPath, "diff_report_all.html");
				if (File.Exists(path))
				{
					_logger?.LogDebug("Found stats.json in output");
				}
				if (File.Exists(path2))
				{
					_logger?.LogDebug("Found result.json in output");
				}
				if (File.Exists(path3))
				{
					_logger?.LogDebug("Found diff_report_all.html in output");
				}
			}
		}
		catch (Exception ex)
		{
			_logger?.LogError(ex, "Failed to download ETL verification results for job {JobId}: {Error}", jobId, ex.Message);
			throw;
		}
	}

	private void CleanupTempDirectory(string tempWorkingDirectoryPath, string jobId)
	{
		try
		{
			if (Directory.Exists(tempWorkingDirectoryPath))
			{
				Directory.Delete(tempWorkingDirectoryPath, recursive: true);
			}
		}
		catch (Exception exception)
		{
			_logger?.LogWarning(exception, "Failed to cleanup temp directory for job {JobId}", jobId);
		}
	}

	private static string GetErrorMessageFromExitCode(string exitCode)
	{
		switch (exitCode)
		{
		default:
			if (exitCode.Length != 0)
			{
				goto case null;
			}
			goto IL_0079;
		case null:
			if (exitCode != null)
			{
				return "The job failed with exit code " + exitCode + ". No detailed progress information is available.";
			}
			goto IL_0079;
		case "AIV1":
			return "An unhandled error occurred during AI code conversion. The job failed before writing any progress data.";
		case "AIV10":
			return "The AI code conversion job did not report any progress. This may indicate an issue with the SPCS environment or job configuration.";
		case "AIV11":
			return "The AI code conversion job timed out waiting for progress updates.";
		case "AIV12":
			return "The Snowpark Container Services (SPCS) environment is not healthy. Check your Snowflake account configuration.";
		case "AIV13":
			{
				return "Too many polling failures occurred while checking job status.";
			}
			IL_0079:
			return "The job failed before it could write progress data. Check Snowflake logs for details.";
		}
	}
}
