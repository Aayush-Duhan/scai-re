using System.Diagnostics.CodeAnalysis;
using Mobilize.Common.ElectronCGIAdapter;
using Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Payloads;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Payloads;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Storage;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification;

[ExcludeFromCodeCoverage]
public class AiVerificationServer(IAiVerificationOrchestrator orchestrator, AiVerificationJobStorageHelper storageHelper) : JobServerBase<AiVerificationStartingOptions, AiVerificationStateData, AiVerificationStateData>((IJobOrchestrator<AiVerificationStartingOptions, AiVerificationStateData, AiVerificationStateData>)_003Corchestrator_003EP)
{
	public override string Prefix => "ai-verification";

	public override void SubscribeConnection(IExecutionConnection connection)
	{
		base.SubscribeConnection(connection);
		SubscribeWatchJob(connection);
		SubscribeStopWatching(connection);
		SubscribeCancelAiVerificationJob(connection);
		SubscribeGetCapabilities(connection);
		SubscribeLoadJob(connection);
		SubscribeGetJobs(connection);
	}

	public override void SubscribeStartJob(IExecutionConnection connection)
	{
		connection.OnAsync("startJob", async delegate(CreateJobRequest<AiVerificationStartingOptions> payload)
		{
			string jobId = orchestrator.StartJob(payload.MigrationProjectId, payload.Options, delegate(JobState<AiVerificationStateData> jobState)
			{
				OnJobStateChanged(jobState, connection);
			});
			string warning = null;
			if (!string.IsNullOrEmpty(payload.Options.ProjectRootPath) && !(await storageHelper.SaveJobAsync(payload.Options.ProjectRootPath, payload.MigrationProjectId, jobId, payload.Options, JobStatus.Pending)).Ok)
			{
				warning = "Job started but persistence failed. Job cannot be resumed if interrupted.";
			}
			return JobResult<CreateJobResponse>.Success(new CreateJobResponse
			{
				JobId = jobId
			}, warning);
		});
	}

	private void SubscribeWatchJob(IExecutionConnection connection)
	{
		connection.OnAsync("watchJob", async (WatchJobRequest<AiVerificationLoadingOptions> payload) => await orchestrator.WatchJobAsync(payload.MigrationProjectId, payload.JobId, payload.LoadingOptions, delegate(JobState<AiVerificationStateData> jobState)
		{
			OnJobStateChanged(jobState, connection);
		}));
	}

	private void SubscribeStopWatching(IExecutionConnection connection)
	{
		connection.On("stopWatching", delegate(StopWatchingRequest payload)
		{
			orchestrator.StopPollingStateChanges(payload.MigrationProjectId, payload.JobId);
			return true;
		});
	}

	private void SubscribeCancelAiVerificationJob(IExecutionConnection connection)
	{
		connection.OnAsync("cancelAiVerificationJob", async (CancelAsyncJobRequest payload) => await orchestrator.CancelAiVerificationJobAsync(payload.MigrationProjectId, payload.JobId, payload.CredentialsId));
	}

	private void SubscribeGetCapabilities(IExecutionConnection connection)
	{
		connection.OnAsync("getCapabilities", async (AiVerificationGetCapabilitiesRequest payload) => await orchestrator.GetCapabilitiesAsync(payload.CredentialsId));
	}

	private void SubscribeLoadJob(IExecutionConnection connection)
	{
		connection.OnAsync("loadJob", async (AiVerificationLoadJobRequest payload) => (!string.IsNullOrEmpty(payload.JobId)) ? (await storageHelper.LoadJobAsync(payload.ProjectRootPath, payload.MigrationProjectId, payload.JobId)) : (await storageHelper.GetLastJobAsync(payload.ProjectRootPath, payload.MigrationProjectId)));
	}

	private void SubscribeGetJobs(IExecutionConnection connection)
	{
		connection.OnAsync("getJobs", async (AiVerificationGetJobsRequest payload) => await storageHelper.GetAllJobsAsync(payload.ProjectRootPath, payload.MigrationProjectId));
	}
}
