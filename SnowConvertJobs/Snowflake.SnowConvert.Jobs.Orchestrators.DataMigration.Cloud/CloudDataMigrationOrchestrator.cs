using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Mobilize.Common.TelemetryMonitor.Interfaces;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Databases.Abstractions.Models.CloudDataMigration;
using Snowflake.SnowConvert.Databases.Abstractions.Operations;
using Snowflake.SnowConvert.Databases.Factory;
using Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.DataMigration.Cloud.Models;
using Snowflake.SnowConvert.Jobs.Services.Credentials;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;
using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.DataMigration.Cloud;

public class CloudDataMigrationOrchestrator : AsyncJobOrchestratorBase<CloudDataMigrationOptions, CloudDataMigrationLoadingOptions, CloudDataMigrationState, CloudDataMigrationState>
{
	private readonly ISet<string> jobsWithAvailableProgress = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private readonly ICredentialsManager credentialsManager;

	private readonly IDatabaseOperationsFactory dbOperationsFactory;

	public override string JobType => "Cloud Data Migration";

	public CloudDataMigrationOrchestrator(IJobManager<CloudDataMigrationState, CloudDataMigrationState> jobManager, ITelemetryService telemetryService, ICredentialsManager credentialsManager, IDatabaseOperationsFactory dbOperationsFactory, ILogger<JobOrchestratorBase<CloudDataMigrationOptions, CloudDataMigrationState, CloudDataMigrationState>>? logger = null)
		: base(jobManager, credentialsManager, telemetryService, logger)
	{
		this.credentialsManager = credentialsManager;
		this.dbOperationsFactory = dbOperationsFactory;
	}

	protected override async Task<CloudDataMigrationState> StartJobAsync(CloudDataMigrationOptions options, JobContext<CloudDataMigrationState> jobContext)
	{
		ICloudDataMigrationOperations operations = await InitializeOperations(options.CredentialsId, jobContext.CancellationToken);
		if (!(await operations.StartDataMigrationServiceIfNeeded(options.ComputePool, options.Warehouse)).Ok)
		{
			CloudDataMigrationState cloudDataMigrationState = CreateInitialState(options);
			cloudDataMigrationState.IsFinished = true;
			return cloudDataMigrationState;
		}
		string workflowName = GetWorkflowName(jobContext.MigrationProjectId, jobContext.JobId);
		await operations.CreateWorkflow(workflowName, options.SourcePlatform, options.WorkflowConfiguration, jobContext.CancellationToken);
		Logger.LogInformation("Workflow created: {WorkflowName}", workflowName);
		jobContext.State.Data.WorkflowName = workflowName;
		return jobContext.State.Data;
	}

	private async Task<ICloudDataMigrationOperations> InitializeOperations(string credentialsId, CancellationToken cancellationToken)
	{
		QualifiedCredentialsId qualifiedId = new QualifiedCredentialsId
		{
			Id = credentialsId,
			DbType = DbType.Snowflake
		};
		string text = await credentialsManager.LoadConnectionStringAsync(qualifiedId);
		if (string.IsNullOrEmpty(text))
		{
			throw new InvalidOperationException($"Could not load connection string for credentials ID '{credentialsId}' and database type '{0}'.");
		}
		return dbOperationsFactory.CreateTargetOperations(text, cancellationToken).CloudDataMigration;
	}

	public override CloudDataMigrationState CreateInitialState(CloudDataMigrationOptions options)
	{
		return new CloudDataMigrationState
		{
			Timestamp = DateTime.UtcNow,
			PreprocessedTables = 0,
			IsFinished = false
		};
	}

	protected override async Task<Result<CloudDataMigrationState>> FetchStateAsync(string migrationProjectId, string jobId, CloudDataMigrationLoadingOptions loadingOptions)
	{
		ICloudDataMigrationOperations operations = await InitializeOperations(loadingOptions.CredentialsId, CancellationToken.None);
		string workflowName = loadingOptions.WorkflowName ?? GetWorkflowName(migrationProjectId, jobId);
		await WaitUntilProgressIsAvailable(operations, jobId);
		List<TablePartitionProgress> tablePartitions = await operations.GetTablePartitionProgressAsync(workflowName);
		DataMigrationWorkflow.WorkflowStatus workflowStatus = (await operations.GetWorkflowState(workflowName))?.Status ?? DataMigrationWorkflow.WorkflowStatus.Pending;
		AggregatedPartitionCounts aggregatedCounts = new AggregatedPartitionCounts
		{
			TotalPartitions = tablePartitions.Sum((TablePartitionProgress t) => t.TotalPartitions),
			ExtractingPartitions = tablePartitions.Sum((TablePartitionProgress t) => t.PartitionsInExtractionPhase),
			LoadingPartitions = tablePartitions.Sum((TablePartitionProgress t) => t.PartitionsInLoadingPhase),
			LoadedPartitions = tablePartitions.Sum((TablePartitionProgress t) => t.LoadedPartitions),
			PendingPartitions = tablePartitions.Sum((TablePartitionProgress t) => t.PendingPartitions),
			FailedPartitions = tablePartitions.Sum((TablePartitionProgress t) => t.FailedPartitions)
		};
		List<TablePartitionState> list = tablePartitions.Select((TablePartitionProgress t) => new TablePartitionState
		{
			HasBeenPreprocessed = t.HasBeenPreprocessed,
			TableName = t.TableName,
			TotalPartitions = t.TotalPartitions,
			PartitionsInExtraction = t.PartitionsInExtractionPhase,
			PartitionsInLoading = t.PartitionsInLoadingPhase,
			LoadedPartitions = t.LoadedPartitions,
			FailedPartitions = t.FailedPartitions
		}).ToList();
		return Result<CloudDataMigrationState>.Success(new CloudDataMigrationState
		{
			Timestamp = DateTime.UtcNow,
			WorkflowName = workflowName,
			WorkflowStatus = workflowStatus,
			IsFinished = (workflowStatus == DataMigrationWorkflow.WorkflowStatus.Finished),
			TotalTables = list.Count,
			PreprocessedTables = list.Count((TablePartitionState t) => t.HasBeenPreprocessed),
			TablePartitions = list,
			AggregatedCounts = aggregatedCounts
		});
	}

	protected override Task<bool> ReactToStateChangeAsync(JobContext<CloudDataMigrationState> jobContext, Result<CloudDataMigrationState> newState)
	{
		if (!newState.TryRead(out CloudDataMigrationState stateData, out Error _))
		{
			Logger.LogWarning("Failed to fetch workflow state, will retry...");
			return Task.FromResult(result: true);
		}
		jobContext.ReportProgress(delegate(JobState<CloudDataMigrationState> state)
		{
			state.Data = stateData;
			state.Status = ((!stateData.IsFinished) ? JobStatus.InProgress : JobStatus.Finished);
			return state;
		});
		Logger.LogDebug("Workflow state updated: Tables={PreprocessedTables}/{TotalTables}, Partitions={ProcessedPartitions}/{TotalPartitions}, AllTablesPreprocessed={AllTablesPreprocessed}", stateData.PreprocessedTables, stateData.TotalTables, stateData.ProcessedPartitions, stateData.TotalPartitions, stateData.AllTablesPreprocessed);
		if (stateData.IsFinished)
		{
			jobContext.ReportFinish();
			return Task.FromResult(result: false);
		}
		return Task.FromResult(result: true);
	}

	private async Task WaitUntilProgressIsAvailable(ICloudDataMigrationOperations operations, string jobId)
	{
		if (!jobsWithAvailableProgress.Contains(jobId))
		{
			await operations.WaitForProgressViewToBeReady();
			jobsWithAvailableProgress.Add(jobId);
		}
	}

	private static string GetWorkflowName(string migrationProjectId, string jobId)
	{
		return ("DATA_MIGRATION_WORKFLOW_" + jobId).Replace('-', '_');
	}
}
