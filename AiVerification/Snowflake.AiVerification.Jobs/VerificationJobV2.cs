using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.AiVerification.Constants;
using Snowflake.AiVerification.Interfaces;
using Snowflake.AiVerification.Jobs.Results;
using Snowflake.AiVerification.Jobs.Spec;
using Snowflake.AiVerification.Models;
using Snowflake.AiVerification.Models.SnowApiResponse;
using Snowflake.AiVerification.Models.Status;
using Snowflake.AiVerification.Spcs;
using Snowflake.AiVerification.Utils;
using Snowflake.AiVerification.Wrappers.HttpClient;
using Snowflake.DataMigrator.Core.Connectors.ConnectionStringBuilders;
using Snowflake.DataMigrator.Core.DbExecutors;

namespace Snowflake.AiVerification.Jobs;

public class VerificationJobV2 : IVerificationJob, IProgressManager
{
	private readonly IProgressManager progressManager;

	private readonly ILogger? logger;

	private bool hasAgentJobStarted;

	public string JobId { get; }

	public string MigrationProjectName { get; }

	public List<CodeUnit> Objects { get; }

	public List<string> Excluded { get; }

	public SnowflakeConnectionStringBuilder ConnectionStringBuilder { get; }

	public event StatusChangedEventHandler? StatusUpdated;

	public VerificationJobV2(string jobId, string migrationProjectName, SnowflakeConnectionStringBuilder connectionStringBuilder, List<CodeUnit> objects, List<string> excluded, IProgressManager progressManager, ILogger<VerificationJobV2>? logger = null)
	{
		this.logger = logger;
		JobId = jobId;
		Objects = objects;
		Excluded = excluded;
		ConnectionStringBuilder = connectionStringBuilder;
		MigrationProjectName = migrationProjectName;
		this.progressManager = progressManager;
		this.progressManager.StatusUpdated += delegate(object sender, JobStatus update)
		{
			this.StatusUpdated?.Invoke(sender, update);
		};
	}

	public VerificationJobV2(string jobId, string migrationProjectName, SnowflakeConnectionStringBuilder connectionStringBuilder, CodePaths codePaths, SnowflakeIdentifier targetStage, List<CodeUnit> objects, List<string> excluded, IDbExecutor executor, ILoggerFactory? loggerFactory = null)
		: this(jobId, migrationProjectName, connectionStringBuilder, objects, excluded, new ProgressManager(migrationProjectName, jobId, objects, new JobStatusReaderV2(jobId, migrationProjectName, connectionStringBuilder, codePaths, targetStage, objects, executor, loggerFactory?.CreateLogger<JobStatusReaderV2>()), codePaths, loggerFactory?.CreateLogger<ProgressManager>()), loggerFactory?.CreateLogger<VerificationJobV2>())
	{
		SessionManager.GetInstance(loggerFactory?.CreateLogger<SessionManager>());
	}

	public void StartListeningForProgressUpdates(TimeSpan frequency, CancellationToken? token = null)
	{
		progressManager.StartListeningForProgressUpdates(frequency, token);
		logger?.LogInformation("Started listening for progress updates from the AI Verification Job.");
	}

	public Task<JobStatus?> ReadLatestProgressUpdateAsync()
	{
		return progressManager.ReadLatestProgressUpdateAsync();
	}

	private static string MapSourceDialectToSnowflakeDialect(string sourceDialect)
	{
		return sourceDialect switch
		{
			"MS_SQL_SERVER" => "MS SQL Server", 
			"TERADATA" => "Teradata", 
			"REDSHIFT" => "Redshift", 
			"POSTGRESQL" => "PostgreSQL", 
			"BIGQUERY" => "BigQuery", 
			_ => throw new ArgumentException("Unsupported source dialect: " + sourceDialect), 
		};
	}

	public async Task<OrchestrationResult> StartJobAsync(bool shouldRunOneSidedTests, string sourceDialect, string? specFilePath)
	{
		try
		{
			if (hasAgentJobStarted)
			{
				logger?.LogInformation("Avoiding creation of AI Verification job, it has already been started.");
				return OrchestrationResult.CreateSuccess(this);
			}
			logger?.LogInformation("Starting AI Verification job.");
			hasAgentJobStarted = true;
			SnowflakeSessionInfo snowflakeSessionInfo = await SessionManager.GetInstance(logger).GetSessionInfo(ConnectionStringBuilder);
			string baseUrl = AiVerificationHttpClient.GetBaseUrl(ConnectionStringBuilder);
			logger?.LogInformation("Base URL for AI Verification API: {BaseUrl}", baseUrl);
			AiVerificationHttpClient client = new AiVerificationHttpClient(baseUrl, snowflakeSessionInfo.Token, logger);
			MigrationProject migrationProject = CreateMigrationProject(MigrationProjectName, sourceDialect);
			OrchestrationResult orchestrationResult = await SendRequestAsync(async () => await client.CreateMigrationProject(migrationProject));
			if (!orchestrationResult.Ok)
			{
				return orchestrationResult;
			}
			AgentJobOptions agentJobOptions = new AgentJobOptions
			{
				Objects = Objects.Select((CodeUnit o) => o.Id).ToList()
			};
			agentJobOptions.AddVerifiedObjectsToAdditionalOption(Excluded);
			AgentJob agentJob = CreateAgentJob(JobId, ConnectionStringBuilder.Warehouse, SnowflakeAccountConstants.GetInputStageDirectoryStage(JobId, "source.zip"), SnowflakeAccountConstants.GetInputStageDirectoryStage(JobId, "converted.zip"), SnowflakeAccountConstants.GetOutputStageDirectoryStage(JobId), agentJobOptions);
			if (!string.IsNullOrEmpty(specFilePath))
			{
				try
				{
					AgentJobSpecParser.UpdateAgentJobWithSpec(specFilePath, agentJob);
				}
				catch (Exception ex)
				{
					throw new Exception("An error was found in the specification file: " + ex.Message, ex);
				}
			}
			OrchestrationResult orchestrationResult2 = await SendRequestAsync(async () => await client.CreateAgentJob(MigrationProjectName, agentJob));
			if (!orchestrationResult2.Ok)
			{
				return orchestrationResult2;
			}
			logger?.LogInformation("Successfully started AI Verification Job (id = {JobId}).", JobId);
			return OrchestrationResult.CreateSuccess(this);
		}
		catch (Exception ex2)
		{
			logger?.LogError(ex2, "An error occurred while starting the AI Verification job.");
			BaseOrchestrationError baseOrchestrationError = GenerateErrorBasedOnSpcsErrorMessage(ex2.Message);
			return OrchestrationResult.FromPartial(this, new PartialOrchestrationResult(baseOrchestrationError));
		}
	}

	private static MigrationProject CreateMigrationProject(string migrationProjectName, string sourceDialect)
	{
		return new MigrationProject
		{
			Name = migrationProjectName,
			SourceDialect = MapSourceDialectToSnowflakeDialect(sourceDialect)
		};
	}

	private static AgentJob CreateAgentJob(string jobId, string warehouse, string sourceDir, string convertedDir, string outputDir, AgentJobOptions options)
	{
		return new AgentJob
		{
			JobId = jobId,
			Stage = SnowflakeAccountConstants.InputStage,
			Warehouse = warehouse,
			SourceDir = sourceDir,
			ConvertedDir = convertedDir,
			OutputDir = outputDir,
			JobOptions = options,
			JobType = "DDL_VERIFICATION"
		};
	}

	private static string EscapeObjectId(string objectId)
	{
		return objectId.Replace("\"", "\\\"");
	}

	public async Task<OrchestrationResult> CancelAsync()
	{
		try
		{
			if (hasAgentJobStarted)
			{
				logger?.LogInformation("Cancelling AI Verification job.");
				SnowflakeSessionInfo snowflakeSessionInfo = await SessionManager.GetInstance(logger).GetSessionInfo(ConnectionStringBuilder);
				string baseUrl = AiVerificationHttpClient.GetBaseUrl(ConnectionStringBuilder);
				logger?.LogInformation("Base URL for AI Verification API: {BaseUrl}", baseUrl);
				AiVerificationHttpClient client = new AiVerificationHttpClient(baseUrl, snowflakeSessionInfo.Token, logger);
				OrchestrationResult result = await SendRequestAsync(async () => await client.CancelAgentJob(MigrationProjectName, JobId));
				if (!result.Ok)
				{
					return result;
				}
				logger?.LogInformation("Job cancellation request successful. Reading final cancelled status.");
				await ReadLatestProgressUpdateAsync();
				return result;
			}
			return OrchestrationResult.CreateSuccess(this);
		}
		catch (Exception ex)
		{
			logger?.LogError(ex, "An error occurred while cancelling the AI Verification job.");
			BaseOrchestrationError baseOrchestrationError = GenerateErrorBasedOnSpcsErrorMessage(ex.Message);
			return OrchestrationResult.FromPartial(this, new PartialOrchestrationResult(baseOrchestrationError));
		}
	}

	private async Task<OrchestrationResult> SendRequestAsync<T>(Func<Task<SnowflakeApiResponse<T>>> requestFunc) where T : class
	{
		try
		{
			SnowflakeApiResponse<T> snowflakeApiResponse = await requestFunc();
			if (!snowflakeApiResponse.IsSuccessResponse)
			{
				BaseOrchestrationError baseOrchestrationError = GenerateErrorBasedOnSpcsErrorMessage(snowflakeApiResponse.ErrorInfo?.Message);
				return OrchestrationResult.FromPartial(this, new PartialOrchestrationResult(baseOrchestrationError));
			}
			return OrchestrationResult.CreateSuccess(this);
		}
		catch (Exception ex)
		{
			logger?.LogError(ex, "An error occurred while sending the request.");
			BaseOrchestrationError baseOrchestrationError2 = GenerateErrorBasedOnSpcsErrorMessage(ex.Message);
			return OrchestrationResult.FromPartial(this, new PartialOrchestrationResult(baseOrchestrationError2));
		}
	}

	private static BaseOrchestrationError GenerateErrorBasedOnSpcsErrorMessage(string? spcsErrorMessage, ImageIdentifier? imageToBeUsed = null)
	{
		if (string.IsNullOrWhiteSpace(spcsErrorMessage))
		{
			return new UnexpectedError
			{
				InternalMessage = "No error message provided."
			};
		}
		if (SnowflakeMessagesInterpreter.OperationFailedDueToMissingComputePool(spcsErrorMessage) || SnowflakeMessagesInterpreter.OperationFailedDueToInsufficientPrivilegesOnComputePool(spcsErrorMessage))
		{
			return new UnavailableComputePoolError
			{
				ComputePoolName = "AI_MIGRATOR_COMPUTE_POOL",
				InternalMessage = spcsErrorMessage
			};
		}
		if (SnowflakeMessagesInterpreter.OperationFailedDueToMissingImageRepository(spcsErrorMessage))
		{
			return UnavailableObjectError.FromIdentifier(SnowflakeAccountConstants.JobImage.ImageRepository, spcsErrorMessage);
		}
		if (imageToBeUsed.HasValue && SnowflakeMessagesInterpreter.OperationFailedDueToMissingImage(spcsErrorMessage))
		{
			return UnavailableImageError.FromImageIdentifier(imageToBeUsed.Value, spcsErrorMessage);
		}
		if (SnowflakeMessagesInterpreter.OperationFailedDueToUnavailableStage(spcsErrorMessage))
		{
			if (spcsErrorMessage.Contains(SnowflakeAccountConstants.InputStage.AsFullyQualifiedName))
			{
				return UnavailableObjectError.FromIdentifier(SnowflakeAccountConstants.InputStage, spcsErrorMessage);
			}
			if (spcsErrorMessage.Contains(SnowflakeAccountConstants.OutputStage.AsFullyQualifiedName))
			{
				return UnavailableObjectError.FromIdentifier(SnowflakeAccountConstants.OutputStage, spcsErrorMessage);
			}
		}
		return new UnexpectedError
		{
			InternalMessage = spcsErrorMessage
		};
	}
}
