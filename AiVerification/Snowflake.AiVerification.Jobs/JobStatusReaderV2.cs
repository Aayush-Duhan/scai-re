using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Snowflake.AiVerification.Constants;
using Snowflake.AiVerification.Interfaces;
using Snowflake.AiVerification.Jobs.Mappers;
using Snowflake.AiVerification.Models;
using Snowflake.AiVerification.Models.Contracts;
using Snowflake.AiVerification.Models.SnowApiResponse;
using Snowflake.AiVerification.Models.Status;
using Snowflake.AiVerification.Models.Status.Raw;
using Snowflake.AiVerification.Utils;
using Snowflake.AiVerification.Wrappers.HttpClient;
using Snowflake.DataMigrator.Core.Connectors.ConnectionStringBuilders;
using Snowflake.DataMigrator.Core.DbExecutors;

namespace Snowflake.AiVerification.Jobs;

public class JobStatusReaderV2(string jobId, string migrationProjectName, SnowflakeConnectionStringBuilder connectionStringBuilder, CodePaths codePaths, SnowflakeIdentifier targetStage, List<CodeUnit> objects, IExtendedFileTransferService fileTransferService, ILogger? logger = null) : IStatusReader<JobStatus>
{
	public JobStatusReaderV2(string jobId, string migrationProjectName, SnowflakeConnectionStringBuilder connectionStringBuilder, CodePaths codePaths, SnowflakeIdentifier targetStage, List<CodeUnit> objects, IDbExecutor executor, ILogger? logger = null)
		: this(jobId, migrationProjectName, connectionStringBuilder, codePaths, targetStage, objects, new ExtendedFileTransferService(executor), logger)
	{
	}

	public async Task<JobStatus> ReadCurrentStatusAsync()
	{
		_ = 2;
		try
		{
			logger?.LogInformation("Reading current status");
			SnowflakeSessionInfo snowflakeSessionInfo = await SessionManager.GetInstance(logger).GetSessionInfo(connectionStringBuilder);
			SnowflakeApiResponse<AgentJob> snowflakeApiResponse = await new AiVerificationHttpClient(AiVerificationHttpClient.GetBaseUrl(connectionStringBuilder), snowflakeSessionInfo.Token).GetAgentJobStatus(migrationProjectName, jobId);
			string errorMessage;
			AgentJobStatus agentJobStatus = GetAgentJobStatus(snowflakeApiResponse, out errorMessage);
			string agentStatus = agentJobStatus?.AgentStatus ?? "UNKNOWN";
			string exitCode = agentJobStatus?.ExitCode ?? string.Empty;
			AgentJobMode mode = GetAgentJobMode(snowflakeApiResponse).GetValueOrDefault();
			if (agentStatus == "PENDING")
			{
				logger?.LogInformation("Job {JobId} is in state {AgentJobStatus}. Status won't be read from progress file.", jobId, agentJobStatus);
				return JobStatus.FromSpcsState(migrationProjectName, jobId, agentStatus, exitCode, objects, mode, 0, codePaths);
			}
			logger?.LogInformation("Job {JobId} has status {AgentJobStatus}. Reading status from progress file.", jobId, agentJobStatus);
			JobStatus jobStatus = await DownloadAndParseProgressUpdate(agentStatus, exitCode);
			if (jobStatus == null)
			{
				logger?.LogWarning("No progress update found for job {JobId} with status {AgentJobStatus}", jobId, agentJobStatus);
				AgentJob data = snowflakeApiResponse.Data;
				if (data != null)
				{
					AgentJobStatus status = data.Status;
					if (status != null && status.AgentStatus == "UNKNOWN" && data.CreatedOn < DateTime.UtcNow.AddMinutes(-10.0))
					{
						logger?.LogInformation("Job {JobId} is in state {AgentJobStatus}. Created on {CreatedOn}. Doesn't generate progress updates. Assuming failed.", jobId, data.Status.AgentStatus, data.CreatedOn);
						return JobStatus.FromSpcsState(migrationProjectName, jobId, "FAILED", "AIV10", objects, mode, 0, codePaths);
					}
				}
				return JobStatus.FromSpcsState(migrationProjectName, jobId, agentStatus, exitCode, objects, mode, 0, codePaths);
			}
			if (!(agentStatus == "CANCELLED") && jobStatus.Status == JobState.InProgress && jobStatus.Timestamp < DateTime.UtcNow.AddMinutes(-30.0))
			{
				logger?.LogInformation("Job {JobId} is in state {AgentJobStatus} and last updated was ({Timestamp}) 30 minutes ago. Assuming failed.", jobId, jobStatus.Status, jobStatus.Timestamp);
				return JobStatus.FromSpcsState(migrationProjectName, jobId, "FAILED", "AIV11", objects, mode, 0, codePaths);
			}
			if (StatusIndicatesAbnormalTermination(agentStatus, jobStatus))
			{
				logger?.LogError("Job {JobId} has terminated abnormally (State = {AgentJobStatus}, Progress = {Processed}/{Total}).", jobId, agentJobStatus, jobStatus?.ProcessedCodeUnits ?? 0, (jobStatus?.TotalCodeUnits).GetValueOrDefault());
				if (jobStatus == null)
				{
					return JobStatus.FromSpcsState(migrationProjectName, jobId, "FAILED", "AIV1", objects, mode, 0, codePaths);
				}
				jobStatus.Status = JobState.Error;
			}
			if (agentStatus == "CANCELLED")
			{
				jobStatus.Status = JobState.Finished;
			}
			jobStatus.Mode = ((mode == AgentJobMode.TwoSided) ? "TWO_SIDED" : "ONE_SIDED");
			return jobStatus;
		}
		catch (Exception exception)
		{
			logger?.LogError(exception, "Failed to read the job status for job {JobId}.", jobId);
			return JobStatus.FromSpcsState(migrationProjectName, jobId, "FAILED", "AIV1", objects, AgentJobMode.OneSided, 0, codePaths);
		}
	}

	private AgentJobStatus? GetAgentJobStatus(SnowflakeApiResponse<AgentJob> snowflakeApiResponse, [MaybeNullWhen(true)] out string errorMessage)
	{
		errorMessage = null;
		if (!snowflakeApiResponse.IsSuccessResponse)
		{
			if (SnowflakeMessagesInterpreter.OperationFailedDueToMissingMigrationAgentJob(snowflakeApiResponse.ErrorInfo?.Message))
			{
				logger?.LogInformation("The migration agent job {JobId} was not found, assuming it was cancelled.", jobId);
				errorMessage = "DELETED";
				return null;
			}
			errorMessage = "UNKNOWN";
			return null;
		}
		return snowflakeApiResponse.Data?.Status;
	}

	private AgentJobMode? GetAgentJobMode(SnowflakeApiResponse<AgentJob> snowflakeApiResponse)
	{
		if (!snowflakeApiResponse.IsSuccessResponse)
		{
			return null;
		}
		return snowflakeApiResponse.Data?.JobOptions.Mode;
	}

	private async Task<JobStatus?> DownloadAndParseProgressUpdate(string agentJobStatus, string exitCode)
	{
		_ = 2;
		try
		{
			logger?.LogInformation("Downloading job status data for job {JobId}.", jobId);
			string outputStageDirectoryStage = SnowflakeAccountConstants.GetOutputStageDirectoryStage(jobId, "progress.json");
			logger?.LogInformation("Progress file path in stage: {ProgressFilePathInStage}", outputStageDirectoryStage);
			string tempWorkingDirectoryPath = FileSystemUtils.GenerateTempWorkingDirectoryPath(jobId);
			Directory.CreateDirectory(tempWorkingDirectoryPath);
			logger?.LogInformation("Downloading progress file to {TempWorkingDirectoryPath}.", tempWorkingDirectoryPath);
			await fileTransferService.GetFileAsync(targetStage, outputStageDirectoryStage, tempWorkingDirectoryPath);
			string path = Path.Combine(tempWorkingDirectoryPath, "progress.json");
			if (!File.Exists(path))
			{
				logger?.LogWarning("No progress.json file found for job {JobId}.", jobId);
				return null;
			}
			string progressUpdateJson = await File.ReadAllTextAsync(path);
			logger?.LogInformation("Deserializing job status data for job {JobId}.", jobId);
			RawJobStatus rawJobStatus = DeserializeProgressUpdate(progressUpdateJson, jobId);
			if (rawJobStatus == null)
			{
				logger?.LogWarning("Failed to deserialize progress update for job {JobId}.", jobId);
				return null;
			}
			logger?.LogInformation("Mapping job status data for job {JobId}.", jobId);
			JobStatus result = await JobStatusMapper.MapJobStatusFromRaw(migrationProjectName, jobId, codePaths, objects, rawJobStatus, exitCode, targetStage, tempWorkingDirectoryPath, fileTransferService, agentJobStatus);
			logger?.LogInformation("Job status data was successfully read for {JobId}.", jobId);
			return result;
		}
		catch (Exception exception)
		{
			logger?.LogError(exception, "Failed to read the progress update for job {JobId}.", jobId);
			return null;
		}
	}

	private static bool StatusIndicatesAbnormalTermination(string agentJobStatus, JobStatus? status)
	{
		bool flag = status == null || status.ProcessedCodeUnits < status.TotalCodeUnits;
		bool flag2;
		switch (agentJobStatus)
		{
		case "RUNNING":
		case "PENDING":
		case "SUCCEEDED":
		case "UNKNOWN":
		case "CANCELLED":
			flag2 = true;
			break;
		default:
			flag2 = false;
			break;
		}
		bool flag3 = flag2;
		if (flag)
		{
			return !flag3;
		}
		return false;
	}

	private RawJobStatus? DeserializeProgressUpdate(string progressUpdateJson, string jobId)
	{
		try
		{
			logger?.LogInformation("Attempting to deserialize using MigrationProgress schema for job {JobId}.", jobId);
			JsonSerializerOptions options = new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true,
				Converters = 
				{
					(System.Text.Json.Serialization.JsonConverter)new MigrationProgressJsonConverter(),
					(System.Text.Json.Serialization.JsonConverter)new CodeUnitConversionProgressJsonConverter()
				}
			};
			MigrationProgress migrationProgress = System.Text.Json.JsonSerializer.Deserialize<MigrationProgress>(progressUpdateJson, options);
			if (migrationProgress != null)
			{
				logger?.LogInformation("Successfully deserialized using MigrationProgress schema for job {JobId}.", jobId);
				return ConvertToRawJobStatus(migrationProgress);
			}
		}
		catch (Newtonsoft.Json.JsonException exception)
		{
			logger?.LogWarning(exception, "Failed to deserialize using MigrationProgress schema for job {JobId}. Trying legacy RawJobStatus schema.", jobId);
		}
		catch (ArgumentException exception2)
		{
			logger?.LogWarning(exception2, "MigrationProgress schema validation failed for job {JobId}. Missing required fields. Trying legacy RawJobStatus schema.", jobId);
		}
		try
		{
			logger?.LogInformation("Attempting to deserialize using legacy RawJobStatus schema for job {JobId}.", jobId);
			RawJobStatus rawJobStatus = JsonConvert.DeserializeObject<RawJobStatus>(progressUpdateJson);
			if (rawJobStatus != null)
			{
				logger?.LogInformation("Successfully deserialized using legacy RawJobStatus schema for job {JobId}.", jobId);
				return rawJobStatus;
			}
		}
		catch (Newtonsoft.Json.JsonException exception3)
		{
			logger?.LogError(exception3, "Failed to deserialize using legacy RawJobStatus schema for job {JobId}.", jobId);
		}
		logger?.LogError("All deserialization attempts failed for job {JobId}.", jobId);
		return null;
	}

	private static RawJobStatus? ConvertToRawJobStatus(MigrationProgress? migrationProgress)
	{
		if (migrationProgress == null)
		{
			return null;
		}
		if (!DateTime.TryParse(migrationProgress.LastUpdateDatetime, out var result))
		{
			throw new InvalidOperationException("Invalid datetime format in MigrationProgress.LastUpdateDatetime: '" + migrationProgress.LastUpdateDatetime + "'. Expected ISO 8601 format.");
		}
		return new RawJobStatus
		{
			Status = ProgressStatusValueConverter.ToJsonValue(migrationProgress.Status),
			NumProcessedCodeUnits = migrationProgress.NumProcessedCodeUnits,
			NumAllCodeUnits = migrationProgress.NumAllCodeUnits,
			LastUpdateDatetime = result,
			CodeUnitsProgress = migrationProgress.CodeUnitsProgress.ToDictionary<KeyValuePair<string, CodeUnitConversionProgress>, string, RawCodeUnitProgress>((KeyValuePair<string, CodeUnitConversionProgress> kvp) => kvp.Key, (KeyValuePair<string, CodeUnitConversionProgress> kvp) => new RawCodeUnitProgress
			{
				Status = ProgressStatusValueConverter.ToJsonValue(kvp.Value.Status),
				JsonFilePath = kvp.Value.JsonFilePath,
				ReportFilePath = kvp.Value.ReportFilePath,
				ExplicitlySelected = (kvp.Value.ExplicitlySelected == true),
				Exception = kvp.Value.Exception
			})
		};
	}
}
