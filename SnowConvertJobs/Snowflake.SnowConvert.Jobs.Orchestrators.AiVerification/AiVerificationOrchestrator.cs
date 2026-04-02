using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Mobilize.Common.TelemetryMonitor.Interfaces;
using Snowflake.DataMigrator.Core.Connectors;
using Snowflake.DataMigrator.Core.Connectors.ConnectionStringBuilders;
using Snowflake.DataMigrator.Core.DbExecutors;
using Snowflake.DataMigrator.Core.Infrastructure.Configuration;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.ApiModels;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Constants;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Helpers;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Mappers;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Results;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Services;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Services.Interfaces;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Spec;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Utils;
using Snowflake.SnowConvert.Jobs.Services;
using Snowflake.SnowConvert.Jobs.Services.Credentials;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;
using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification;

public class AiVerificationOrchestrator : AsyncJobOrchestratorBase<AiVerificationStartingOptions, AiVerificationLoadingOptions, AiVerificationStateData, AiVerificationStateData>, IAiVerificationOrchestrator, IAsyncJobOrchestrator<AiVerificationStartingOptions, AiVerificationLoadingOptions, AiVerificationStateData, AiVerificationStateData>, IJobOrchestrator<AiVerificationStartingOptions, AiVerificationStateData, AiVerificationStateData>
{
	private const int MaxConsecutivePollingFailures = 5;

	private readonly ConcurrentDictionary<string, int> _consecutiveFailuresByJobId = new ConcurrentDictionary<string, int>();

	public override string JobType => "AiVerification";

	protected override TimeSpan PollingInterval => TimeSpan.FromSeconds(5L);

	public AiVerificationOrchestrator(IJobManager<AiVerificationStateData, AiVerificationStateData> jobManager, ICredentialsManager credentialsManager, ITelemetryService telemetryService, ILogger<AiVerificationOrchestrator>? logger = null)
		: base(jobManager, credentialsManager, telemetryService, (ILogger<JobOrchestratorBase<AiVerificationStartingOptions, AiVerificationStateData, AiVerificationStateData>>?)logger)
	{
	}

	protected override object GetTelemetryJobInitialStatePayload(JobContext<AiVerificationStateData> jobContext)
	{
		return new
		{
			TotalCodeUnits = jobContext.State.Data.TotalCodeUnits,
			Mode = jobContext.State.Data.Mode.ToString()
		};
	}

	protected override object GetTelemetryJobCompletedStatePayload(AiVerificationStateData result)
	{
		return new
		{
			Status = result.Status.ToString(),
			TotalCodeUnits = result.TotalCodeUnits,
			ProcessedCodeUnits = result.ProcessedCodeUnits,
			VerifiedCodeUnits = result.VerifiedCodeUnits,
			Mode = result.Mode.ToString(),
			ExitCode = result.ExitCode,
			HasError = (result.LastError != null)
		};
	}

	public override AiVerificationStateData CreateInitialState(AiVerificationStartingOptions options)
	{
		return StateDataMapper.CreateInitialState(options.ProjectGuid, GenerateJobId(), options.SelectedObjects);
	}

	private static string GenerateJobId()
	{
		DateTime utcNow = DateTime.UtcNow;
		string text = $"{utcNow.Year}{utcNow.Month:00}{utcNow.Day:00}{utcNow.Hour:00}{utcNow.Minute:00}{utcNow.Second:00}";
		string text2 = RandomStringGenerator.GenerateRandomString(8, allowUpperCaseLetters: true, allowLowerCaseLetters: false, allowDigits: true, allowSymbols: false);
		return "JOB_" + text + "_" + text2;
	}

	protected override async Task<AiVerificationStateData> StartJobAsync(AiVerificationStartingOptions options, JobContext<AiVerificationStateData> jobContext)
	{
		Logger.LogInformation("Starting AI Verification job {JobId} for project {ProjectGuid}", jobContext.JobId, options.ProjectGuid);
		SnowflakeConnectionStringBuilder connectionStringBuilder = await GetConnectionStringBuilderAsync(options.CredentialsId);
		IDbExecutor executor = CreateDbExecutor(connectionStringBuilder);
		Logger.LogInformation("Checking environment for job {JobId}", jobContext.JobId);
		PartialOrchestrationResult partialOrchestrationResult = await new EnvironmentChecker(executor, Logger).CheckEnvironmentAsync();
		if (!partialOrchestrationResult.Ok)
		{
			SetLastErrorAndThrow(jobContext, partialOrchestrationResult.Errors.First());
		}
		Logger.LogInformation("Mapping code units for job {JobId}", jobContext.JobId);
		List<AiVerificationCodeUnit> mappedObjects = SelectedObjectsInterpreter.MapCodeUnits(options.SelectedObjects, options.ConvertedCodeDirectoryPath);
		string snowflakeJobId = jobContext.State.Data.Id;
		Logger.LogInformation("Uploading code to stage for job {SnowflakeJobId}", snowflakeJobId);
		ExtendedFileTransferService fileTransferService = new ExtendedFileTransferService(executor);
		PartialOrchestrationResult partialOrchestrationResult2 = await WriteInputsToStageAsync(fileTransferService, snowflakeJobId, options.SourceCodeDirectoryPath, options.ConvertedCodeDirectoryPath);
		if (!partialOrchestrationResult2.Ok)
		{
			SetLastErrorAndThrow(jobContext, partialOrchestrationResult2.Errors.First());
		}
		AiVerificationStateData data;
		await using (AiVerificationHttpClient client = await CreateAuthenticatedClientAsync(connectionStringBuilder))
		{
			await CreateMigrationProjectOnServerAsync(client, options, jobContext);
			AgentJobOptions agentJobOptions = CreateAgentJobOptions(options, mappedObjects);
			await CreateAgentJobOnServerAsync(client, snowflakeJobId, connectionStringBuilder.Warehouse, options, agentJobOptions, jobContext);
			Logger.LogInformation("Successfully started AI Verification job {JobId} (Snowflake Job ID: {SnowflakeJobId})", jobContext.JobId, snowflakeJobId);
			UpdateJobStateToInProgress(jobContext, agentJobOptions.Mode);
			if (options.Watch)
			{
				AiVerificationLoadingOptions loadingOptions = CreateLoadingOptionsFrom(options, snowflakeJobId);
				StartPollingStateChanges(jobContext, loadingOptions);
			}
			data = jobContext.State.Data;
		}
		return data;
	}

	protected override async Task<Result<AiVerificationStateData>> FetchStateAsync(string migrationProjectId, string jobId, AiVerificationLoadingOptions loadingOptions)
	{
		_ = 4;
		try
		{
			SnowflakeConnectionStringBuilder connectionStringBuilder = await TryGetConnectionStringBuilderAsync(loadingOptions.CredentialsId);
			if (connectionStringBuilder == null)
			{
				return Result<AiVerificationStateData>.Failure("AIV0001", ("credentialsId", loadingOptions.CredentialsId));
			}
			Result<AiVerificationStateData> result;
			await using (AiVerificationHttpClient client = await CreateAuthenticatedClientAsync(connectionStringBuilder))
			{
				SnowflakeApiResponse<AgentJob> snowflakeApiResponse = await client.GetAgentJobStatus(GetMigrationProjectName(migrationProjectId), jobId);
				if (!snowflakeApiResponse.IsSuccessResponse || snowflakeApiResponse.Data == null)
				{
					string item = snowflakeApiResponse.ErrorInfo?.Message ?? "Failed to fetch job status";
					result = Result<AiVerificationStateData>.Failure("AIV0002", ("message", item));
				}
				else
				{
					AgentJob agentJob = snowflakeApiResponse.Data;
					string text = agentJob.Status?.AgentStatus?.ToUpperInvariant() ?? "UNKNOWN";
					string exitCode = agentJob.Status?.ExitCode ?? string.Empty;
					AiVerificationAgentJobMode mode = StateDataMapper.MapAgentJobMode(agentJob.JobOptions?.Mode);
					CodePaths codePaths = AiVerificationStateFetcher.CreateCodePaths(loadingOptions);
					string text2 = JobTypeResolver.ResolveWithFallback(agentJob.JobType);
					if (agentJob.JobType == null)
					{
						Logger.LogDebug("Job {JobId} has no JobType field (legacy job or older agent version). Defaulting to: {DefaultJobType}", jobId, text2);
					}
					else
					{
						Logger.LogDebug("Job {JobId} has JobType: {JobType}", jobId, text2);
					}
					if (text == "PENDING")
					{
						Logger.LogInformation("Job {JobId} is in state PENDING. Skipping progress file download.", jobId);
						AiVerificationStateData aiVerificationStateData = AiVerificationStateData.FromSpcsState(migrationProjectId, jobId, text, exitCode, loadingOptions.SelectedObjects, mode, codePaths, 0, text2);
						aiVerificationStateData.StartTime = agentJob.CreatedOn;
						result = Result<AiVerificationStateData>.Success(aiVerificationStateData);
					}
					else
					{
						ExtendedFileTransferService fileTransferService = new ExtendedFileTransferService(CreateDbExecutor(connectionStringBuilder));
						AiVerificationStateFetcher aiVerificationStateFetcher = new AiVerificationStateFetcher(Logger);
						Logger.LogInformation("Job {JobId} has status {Status}. {Action}", jobId, text, loadingOptions.DownloadDetailedResults ? "Fetching results for processed code units." : "Fetching progress summary only (quick status).");
						AiVerificationStateData aiVerificationStateData2 = await aiVerificationStateFetcher.FetchStateAsync(fileTransferService, migrationProjectId, jobId, text, exitCode, mode, codePaths, loadingOptions.SelectedObjects, loadingOptions.DownloadDetailedResults, text2);
						aiVerificationStateData2.StartTime = agentJob.CreatedOn;
						result = Result<AiVerificationStateData>.Success(aiVerificationStateData2);
					}
				}
			}
			return result;
		}
		catch (Exception ex)
		{
			Logger.LogError(ex, "Error fetching state for job {JobId}", jobId);
			return Result<AiVerificationStateData>.Failure("AIV0002", ("message", ex.Message));
		}
	}

	protected override Task<bool> ReactToStateChangeAsync(JobContext<AiVerificationStateData> jobContext, Result<AiVerificationStateData> newState)
	{
		string qualifiedId = AsyncJobOrchestratorBase<AiVerificationStartingOptions, AiVerificationLoadingOptions, AiVerificationStateData, AiVerificationStateData>.GetQualifiedId(jobContext.MigrationProjectId, jobContext.JobId);
		int value;
		if (!newState.TryRead(out AiVerificationStateData stateData, out Error error))
		{
			int num = _consecutiveFailuresByJobId.AddOrUpdate(qualifiedId, 1, (string _, int currentCount) => currentCount + 1);
			if (num >= 5)
			{
				Logger.LogError("Max consecutive polling failures ({Max}) reached for job {JobId}. Stopping polling and marking as failed.", 5, jobContext.JobId);
				MarkJobAsFailedDueToPollingFailures(jobContext);
				_consecutiveFailuresByJobId.TryRemove(qualifiedId, out value);
				return Task.FromResult(result: false);
			}
			Logger.LogWarning("Failed to fetch state for job {JobId} ({FailureCount}/{Max}): {Error}", jobContext.JobId, num, 5, error?.Message);
			return Task.FromResult(result: true);
		}
		_consecutiveFailuresByJobId.TryRemove(qualifiedId, out value);
		jobContext.ReportProgress(delegate(JobState<AiVerificationStateData> state)
		{
			state.Data = stateData;
			state.Status = stateData.Status;
			return state;
		});
		Logger.LogDebug("Job {JobId} state updated: Status={Status}, Processed={Processed}/{Total}", jobContext.JobId, stateData.Status, stateData.ProcessedCodeUnits, stateData.TotalCodeUnits);
		if (stateData.HasFinished)
		{
			Logger.LogInformation("Job {JobId} has finished with status {Status}", jobContext.JobId, stateData.Status);
			return Task.FromResult(result: false);
		}
		return Task.FromResult(result: true);
	}

	private static void SetLastErrorAndThrow(JobContext<AiVerificationStateData> jobContext, BaseOrchestrationError error)
	{
		jobContext.ReportProgress(delegate(JobState<AiVerificationStateData> state)
		{
			state.Data.LastError = error;
			return state;
		});
		throw new InvalidOperationException(error.GenerateMessageForLog());
	}

	protected override string GetErrorMessageFromState(JobContext<AiVerificationStateData> jobContext)
	{
		string errorMessageFromState = base.GetErrorMessageFromState(jobContext);
		if (errorMessageFromState != "Job failed")
		{
			return errorMessageFromState;
		}
		BaseOrchestrationError lastError = jobContext.State.Data.LastError;
		if (lastError != null)
		{
			return lastError.GenerateMessageForLog();
		}
		return errorMessageFromState;
	}

	private static void MarkJobAsFailedDueToPollingFailures(JobContext<AiVerificationStateData> jobContext)
	{
		jobContext.ReportProgress(delegate(JobState<AiVerificationStateData> state)
		{
			state.Data.Status = JobStatus.Failed;
			state.Data.ExitCode = "AIV13";
			state.Data.Timestamp = DateTime.UtcNow;
			state.Status = JobStatus.Failed;
			return state;
		});
	}

	public async Task<Result> CancelAiVerificationJobAsync(string migrationProjectId, string jobId, string credentialsId)
	{
		try
		{
			JobResult<string> jobResult = CancelJob(migrationProjectId, jobId);
			if (!jobResult.Ok)
			{
				JobError? error = jobResult.Error;
				if (error == null || error.Kind != JobErrorKind.JobNotFound)
				{
					return Result.Failure("AIV0003", ("message", jobResult.Error?.Message ?? "Unknown error"));
				}
			}
			Result result = await CancelJobOnRemoteServerAsync(migrationProjectId, jobId, credentialsId);
			if (!result.Ok)
			{
				return result;
			}
			StopPollingStateChanges(migrationProjectId, jobId);
			Logger.LogInformation("Successfully cancelled AI Verification job {JobId}", jobId);
			return Result.Success();
		}
		catch (Exception ex)
		{
			Logger.LogError(ex, "Error cancelling AI Verification job {JobId}", jobId);
			return Result.Failure("AIV0003", ("message", ex.Message));
		}
	}

	private async Task<SnowflakeConnectionStringBuilder> GetConnectionStringBuilderAsync(string credentialsId)
	{
		return (await TryGetConnectionStringBuilderAsync(credentialsId)) ?? throw new InvalidOperationException("Credentials not found for ID: " + credentialsId);
	}

	private async Task<SnowflakeConnectionStringBuilder?> TryGetConnectionStringBuilderAsync(string credentialsId)
	{
		string text = await CredentialsManager.LoadConnectionStringAsync(new QualifiedCredentialsId(DbType.Snowflake, credentialsId));
		if (string.IsNullOrEmpty(text))
		{
			Logger.LogWarning("Connection string not found for credentials ID: {CredentialsId}", credentialsId);
			return null;
		}
		return new SnowflakeConnectionStringBuilder(text + "database=;schema=;");
	}

	private async Task<AiVerificationHttpClient> CreateAuthenticatedClientAsync(SnowflakeConnectionStringBuilder connectionStringBuilder)
	{
		SnowflakeSessionInfo snowflakeSessionInfo = await SessionManager.GetInstance(Logger).GetSessionInfo(connectionStringBuilder);
		return new AiVerificationHttpClient(AiVerificationHttpClient.GetBaseUrl(connectionStringBuilder), snowflakeSessionInfo.Token, Logger);
	}

	private async Task CreateMigrationProjectOnServerAsync(AiVerificationHttpClient client, AiVerificationStartingOptions options, JobContext<AiVerificationStateData> jobContext)
	{
		MigrationProject migrationProject = CreateMigrationProject(options.ProjectGuid, options.SourceDialect);
		SnowflakeApiResponse<StatusResponse> snowflakeApiResponse = await client.CreateMigrationProject(migrationProject);
		if (!snowflakeApiResponse.IsSuccessResponse)
		{
			BaseOrchestrationError error = OrchestrationErrorMapper.GenerateErrorFromMessage(snowflakeApiResponse.ErrorInfo?.Message);
			SetLastErrorAndThrow(jobContext, error);
		}
	}

	private async Task CreateAgentJobOnServerAsync(AiVerificationHttpClient client, string jobId, string warehouse, AiVerificationStartingOptions options, AgentJobOptions agentJobOptions, JobContext<AiVerificationStateData> jobContext)
	{
		string jobType = options.JobType;
		Result result = JobTypeResolver.ValidateJobTypeConsistency(jobType, options);
		if (!result.Ok)
		{
			Logger.LogError("Job type validation failed for job {JobId}: {Error}", jobId, result.Error.Message);
			UnexpectedError error = new UnexpectedError
			{
				InternalMessage = result.Error.Message
			};
			SetLastErrorAndThrow(jobContext, error);
		}
		Logger.LogInformation("Creating agent job {JobId} with type: {JobType}. ETL Source: {EtlSource}, ETL Target: {EtlTarget}, Max Retries (Node/Project): {MaxRetriesNode}/{MaxRetriesProject}", jobId, jobType, options.EtlSourceDialect ?? "N/A", options.EtlTargetDialect ?? "N/A", options.MaxRetriesNode?.ToString() ?? "default", options.MaxRetriesProject?.ToString() ?? "default");
		AgentJob agentJob = CreateAgentJob(jobId, warehouse, options, agentJobOptions);
		if (!string.IsNullOrEmpty(options.SpecFilePath))
		{
			Logger.LogInformation("Applying specification file: {SpecFilePath}", options.SpecFilePath);
			try
			{
				AgentJobSpecParser.UpdateAgentJobWithSpec(options.SpecFilePath, agentJob);
			}
			catch (FileNotFoundException)
			{
				Error error2 = Result.CreateError("PRJ0016", ("path", options.SpecFilePath));
				UnexpectedError error3 = new UnexpectedError
				{
					InternalMessage = error2.Message
				};
				SetLastErrorAndThrow(jobContext, error3);
			}
			catch (Exception ex2)
			{
				Error error4 = Result.CreateError("PRJ0017", ("details", ex2.Message));
				UnexpectedError error5 = new UnexpectedError
				{
					InternalMessage = error4.Message
				};
				SetLastErrorAndThrow(jobContext, error5);
			}
		}
		SnowflakeApiResponse<AgentJob> snowflakeApiResponse = await client.CreateAgentJob(GetMigrationProjectName(options.ProjectGuid), agentJob);
		if (!snowflakeApiResponse.IsSuccessResponse)
		{
			BaseOrchestrationError error6 = OrchestrationErrorMapper.GenerateErrorFromMessage(snowflakeApiResponse.ErrorInfo?.Message);
			SetLastErrorAndThrow(jobContext, error6);
		}
		if (snowflakeApiResponse.Data == null)
		{
			return;
		}
		string returnedJobType = JobTypeResolver.ResolveWithFallback(snowflakeApiResponse.Data.JobType);
		if (returnedJobType != jobType)
		{
			Logger.LogError("Job type mismatch for job {JobId}. Requested: {RequestedType}, returned: {ReturnedType}", jobId, jobType, returnedJobType);
			try
			{
				await client.CancelAgentJob(GetMigrationProjectName(options.ProjectGuid), jobId);
				Logger.LogInformation("Canceled incorrectly created job {JobId}", jobId);
			}
			catch (Exception exception)
			{
				Logger.LogError(exception, "Failed to cancel incorrectly created job {JobId}", jobId);
			}
			string internalMessage = ((jobType == "ETL_VERIFICATION") ? "This Snowflake account does not support ETL verification. Please contact your Snowflake account representative." : $"Job type mismatch: requested {jobType}, but API returned {returnedJobType}.");
			UnexpectedError error7 = new UnexpectedError
			{
				InternalMessage = internalMessage
			};
			SetLastErrorAndThrow(jobContext, error7);
		}
		Logger.LogInformation("Agent job {JobId} created successfully with type: {JobType}", jobId, returnedJobType);
	}

	private static void UpdateJobStateToInProgress(JobContext<AiVerificationStateData> jobContext, AgentJobMode? mode)
	{
		jobContext.ReportProgress(delegate(JobState<AiVerificationStateData> state)
		{
			state.Data.Status = JobStatus.InProgress;
			state.Data.Timestamp = DateTime.UtcNow;
			state.Data.Mode = StateDataMapper.MapAgentJobMode(mode);
			state.Status = JobStatus.InProgress;
			return state;
		});
	}

	private static AiVerificationLoadingOptions CreateLoadingOptionsFrom(AiVerificationStartingOptions options, string jobId)
	{
		return new AiVerificationLoadingOptions
		{
			JobId = jobId,
			CredentialsId = options.CredentialsId,
			ProjectGuid = options.ProjectGuid,
			SourceCodeDirectoryPath = options.SourceCodeDirectoryPath,
			ConvertedCodeDirectoryPath = options.ConvertedCodeDirectoryPath,
			TargetCodeDirectoryPath = options.TargetCodeDirectoryPath,
			SelectedObjects = options.SelectedObjects
		};
	}

	private async Task<Result> CancelJobOnRemoteServerAsync(string migrationProjectId, string jobId, string credentialsId)
	{
		SnowflakeConnectionStringBuilder snowflakeConnectionStringBuilder = await TryGetConnectionStringBuilderAsync(credentialsId);
		if (snowflakeConnectionStringBuilder == null)
		{
			Logger.LogWarning("Cannot cancel job {JobId} on remote server: credentials not found", jobId);
			return Result.Failure("AIV0001", ("credentialsId", credentialsId));
		}
		Result result;
		await using (AiVerificationHttpClient client = await CreateAuthenticatedClientAsync(snowflakeConnectionStringBuilder))
		{
			SnowflakeApiResponse<StatusResponse> snowflakeApiResponse = await client.CancelAgentJob(GetMigrationProjectName(migrationProjectId), jobId);
			if (!snowflakeApiResponse.IsSuccessResponse)
			{
				string text = snowflakeApiResponse.ErrorInfo?.Message ?? "Remote cancellation failed";
				Logger.LogWarning("Remote cancellation failed for job {JobId}: {Error}", jobId, text);
				result = Result.Failure("AIV0003", ("message", text));
			}
			else
			{
				result = Result.Success();
			}
		}
		return result;
	}

	private static string GetMigrationProjectName(string projectGuid)
	{
		return "MIGRATION_PROJECT_" + projectGuid.Replace("-", "_");
	}

	private static MigrationProject CreateMigrationProject(string projectGuid, string sourceDialect)
	{
		return new MigrationProject
		{
			Name = GetMigrationProjectName(projectGuid),
			SourceDialect = MapSourceDialectToSnowflakeDialect(sourceDialect)
		};
	}

	private static string MapSourceDialectToSnowflakeDialect(string sourceDialect)
	{
		return sourceDialect.ToUpperInvariant() switch
		{
			"MS_SQL_SERVER" => "MS SQL Server", 
			"REDSHIFT" => "Redshift", 
			"BIGQUERY" => "BigQuery", 
			"POSTGRESQL" => "PostgreSQL", 
			_ => throw new ArgumentException("Unsupported source dialect: " + sourceDialect), 
		};
	}

	private static AgentJobOptions CreateAgentJobOptions(AiVerificationStartingOptions options, List<AiVerificationCodeUnit> mappedObjects)
	{
		AgentJobOptions agentJobOptions = new AgentJobOptions
		{
			Objects = mappedObjects.Select((AiVerificationCodeUnit o) => o.Id).ToList(),
			Mode = StateDataMapper.MapToApiAgentJobMode(options.EffectiveMode),
			EtlSourceDialect = options.EtlSourceDialect,
			EtlTargetDialect = options.EtlTargetDialect,
			MaxRetriesNode = options.MaxRetriesNode,
			MaxRetriesProject = options.MaxRetriesProject
		};
		if (options.ExcludedObjects.Count > 0)
		{
			agentJobOptions.AddVerifiedObjectsToAdditionalOption(options.ExcludedObjects);
		}
		return agentJobOptions;
	}

	private IDbExecutor CreateDbExecutor(SnowflakeConnectionStringBuilder connectionStringBuilder)
	{
		DbExecutionConfiguration dbExecutionConfiguration = new DbExecutionConfiguration(new TimeoutConfiguration().DefaultSnowflakeTimeoutSeconds);
		return new SnowflakeDbExecutor(new SnowflakeDbConnector(connectionStringBuilder, dbExecutionConfiguration), NullLogger<SnowflakeDbExecutor>.Instance, dbExecutionConfiguration);
	}

	private async Task<PartialOrchestrationResult> WriteInputsToStageAsync(IExtendedFileTransferService fileTransferService, string jobId, string sourceDirectoryPath, string convertedDirectoryPath)
	{
		_ = 2;
		try
		{
			string inputDirectoryPathInStage = SnowflakeAccountConstants.GetInputStageDirectoryStage(jobId);
			Logger.LogInformation("Generating zip files for job {JobId}", jobId);
			string sourceCodeZipFilePath = GenerateZipFile(sourceDirectoryPath, "source.zip", FilterSourceCodeFile, jobId);
			string convertedCodeZipFilePath = GenerateZipFile(convertedDirectoryPath, "converted.zip", FilterConvertedCodeFile, jobId);
			await ReportsUtils.UpdateReportsIfWindows(convertedCodeZipFilePath, convertedDirectoryPath);
			Logger.LogInformation("Uploading zip files to stage for job {JobId}", jobId);
			await fileTransferService.PutFileAsync(sourceCodeZipFilePath, SnowflakeAccountConstants.InputStage, inputDirectoryPathInStage);
			await fileTransferService.PutFileAsync(convertedCodeZipFilePath, SnowflakeAccountConstants.InputStage, inputDirectoryPathInStage);
			Logger.LogInformation("Finished uploading code to stage for job {JobId}", jobId);
			return PartialOrchestrationResult.CreateSuccess();
		}
		catch (Exception ex)
		{
			Logger.LogError(ex, "Error uploading code to stage for job {JobId}", jobId);
			return new PartialOrchestrationResult(UnavailableObjectError.FromIdentifier(SnowflakeAccountConstants.InputStage, ex.Message));
		}
	}

	private string GenerateZipFile(string codeDirectoryPath, string zipFileName, Predicate<string> filter, string jobId)
	{
		string text = Path.Combine(FileSystemUtils.GenerateTempWorkingDirectoryPath(jobId), zipFileName);
		Logger.LogDebug("Generating zip file {ZipFileName} from directory {Directory}", zipFileName, codeDirectoryPath);
		if (File.Exists(text))
		{
			File.Delete(text);
		}
		Zip.CreateZipWithPermissions(codeDirectoryPath, text, filter);
		return text;
	}

	private static bool FilterSourceCodeFile(string filePath)
	{
		string fileName = Path.GetFileName(filePath);
		if (fileName != "storage.sqlite3" && !fileName.EndsWith(".log"))
		{
			return !fileName.EndsWith(".snowct");
		}
		return false;
	}

	private static bool FilterConvertedCodeFile(string filePath)
	{
		if (filePath.Contains("AiVerification"))
		{
			return false;
		}
		return !Path.GetFileName(filePath).EndsWith(".log");
	}

	private static AgentJob CreateAgentJob(string jobId, string warehouse, AiVerificationStartingOptions options, AgentJobOptions agentJobOptions)
	{
		AgentJob agentJob = new AgentJob();
		agentJob.JobId = jobId;
		agentJob.Stage = SnowflakeAccountConstants.InputStage;
		agentJob.Warehouse = warehouse;
		agentJob.SourceDir = SnowflakeAccountConstants.GetInputStageDirectoryStage(jobId, "source.zip");
		agentJob.ConvertedDir = SnowflakeAccountConstants.GetInputStageDirectoryStage(jobId, "converted.zip");
		agentJob.OutputDir = SnowflakeAccountConstants.GetOutputStageDirectoryStage(jobId);
		agentJob.JobOptions = agentJobOptions;
		agentJob.JobType = options.JobType;
		return agentJob;
	}

	public async Task<Result<AiVerificationCapabilitiesResult>> GetCapabilitiesAsync(string credentialsId)
	{
		_ = 1;
		try
		{
			Logger.LogInformation("Retrieving AI verification capabilities from Snowflake");
			SnowflakeConnectionStringBuilder snowflakeConnectionStringBuilder = await TryGetConnectionStringBuilderAsync(credentialsId);
			if (snowflakeConnectionStringBuilder == null)
			{
				Logger.LogError("Failed to load connection string for credentials ID: {CredentialsId}", credentialsId);
				return Result<AiVerificationCapabilitiesResult>.Failure("AIV0001", ("credentialsId", credentialsId));
			}
			AiVerificationCapabilitiesResult aiVerificationCapabilitiesResult = await MigrationsCapabilitiesService.GetAiVerificationCapabilitiesAsync(CreateDbExecutor(snowflakeConnectionStringBuilder), Logger);
			if (aiVerificationCapabilitiesResult == null)
			{
				Logger.LogWarning("No capabilities data returned from Snowflake");
				return Result<AiVerificationCapabilitiesResult>.Failure("AIV0016");
			}
			return Result<AiVerificationCapabilitiesResult>.Success(aiVerificationCapabilitiesResult);
		}
		catch (Exception ex) when (IsFunctionNotAvailableError(ex))
		{
			Logger.LogWarning("SYSTEM$GET_MIGRATIONS_CAPABILITIES function is not available: {Message}", ex.Message);
			return Result<AiVerificationCapabilitiesResult>.Failure("AIV0016");
		}
		catch (Exception ex2)
		{
			Logger.LogWarning("AI code conversion is not available for this Snowflake account. The SYSTEM$GET_MIGRATIONS_CAPABILITIES function may not be deployed to your region or your account may not have the migrations feature enabled. Details: {Message}", ex2.Message);
			return Result<AiVerificationCapabilitiesResult>.Failure("AIV0015", ("message", ex2.Message));
		}
	}

	private static bool IsFunctionNotAvailableError(Exception ex)
	{
		string message = ex.Message;
		if (!message.Contains("does not exist", StringComparison.OrdinalIgnoreCase) && !message.Contains("not authorized", StringComparison.OrdinalIgnoreCase))
		{
			return message.Contains("SQL compilation error", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	public async Task<Result<bool>> IsEtlVerificationEnabledAsync(string credentialsId)
	{
		_ = 1;
		try
		{
			Logger.LogInformation("Checking if ETL verification is enabled for credentials: {CredentialsId}", credentialsId);
			SnowflakeConnectionStringBuilder snowflakeConnectionStringBuilder = await TryGetConnectionStringBuilderAsync(credentialsId);
			if (snowflakeConnectionStringBuilder == null)
			{
				Logger.LogError("Failed to load connection string for credentials ID: {CredentialsId}", credentialsId);
				return Result<bool>.Failure("AIV0001", ("credentialsId", credentialsId));
			}
			bool flag = await MigrationsCapabilitiesService.IsEtlVerificationEnabledAsync(CreateDbExecutor(snowflakeConnectionStringBuilder), Logger);
			Logger.LogInformation("ETL verification enabled: {IsEnabled}", flag);
			return Result<bool>.Success(flag);
		}
		catch (Exception ex)
		{
			Logger.LogError(ex, "Error checking ETL verification parameter");
			return Result<bool>.Failure("ETL0009", ("message", ex.Message));
		}
	}
}
