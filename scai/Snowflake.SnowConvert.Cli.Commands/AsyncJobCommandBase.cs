using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Cli.Console.Writers;
using Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Interfaces;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Results;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands;

public abstract class AsyncJobCommandBase<TOptions, TLoadingOptions, TState, TResult, TSettings> : JobCommandBase<TOptions, TState, TResult, TSettings> where TOptions : class where TLoadingOptions : class where TState : class, ICloneable<TState> where TResult : class where TSettings : CommandSettings
{
	private static readonly TimeSpan JobCreationTimeout = TimeSpan.FromMinutes(5L);

	private bool returnedWhileJobStillRunning;

	protected new IAsyncJobOrchestrator<TOptions, TLoadingOptions, TResult, TState> Orchestrator { get; }

	protected virtual bool ShouldWatch => false;

	protected override bool ShowProgressBar
	{
		get
		{
			if (ShouldWatch)
			{
				return base.ShowProgressBar;
			}
			return false;
		}
	}

	protected AsyncJobCommandBase(IAsyncJobOrchestrator<TOptions, TLoadingOptions, TResult, TState> orchestrator, IResultWriter<TOptions, TResult> writer, CommandDependencies dependencies)
		: base((IJobOrchestrator<TOptions, TResult, TState>)orchestrator, writer, dependencies)
	{
		Orchestrator = orchestrator;
	}

	protected abstract TLoadingOptions CreateLoadingOptions(TOptions options, string remoteJobId);

	protected abstract string GetRemoteJobId(JobState<TState> state);

	protected virtual bool IsRemoteJobCreated(JobState<TState> state)
	{
		return state.Status != JobStatus.Pending;
	}

	protected override bool IsJobCompleted(JobResult<TResult> result)
	{
		return !returnedWhileJobStillRunning;
	}

	protected virtual Task OnJobStartedAsync(string migrationProjectId, string remoteJobId, TOptions jobOptions)
	{
		return Task.CompletedTask;
	}

	protected virtual void OnJobInfoAvailable(string remoteJobId, TResult initialState)
	{
	}

	protected override async Task<JobResult<TResult>> RunJobAsync(string migrationProjectId, TOptions jobOptions)
	{
		TaskCompletionSource jobCreatedOrFailed = new TaskCompletionSource();
		JobStatus lastStatus = JobStatus.Pending;
		JobState<TState> lastState = null;
		string jobId = Orchestrator.StartJob(migrationProjectId, jobOptions, delegate(JobState<TState> state)
		{
			ProcessStateChanged(state);
			lastStatus = state.Status;
			lastState = state;
			if (IsRemoteJobCreated(state) || state.Status == JobStatus.Failed)
			{
				jobCreatedOrFailed.TrySetResult();
			}
		});
		Logger.LogInformation("Job {JobId} started (internal ID)", jobId);
		if (!ShouldWatch)
		{
			await Console.Status().Spinner(Spinner.Known.Default).SpinnerStyle(Style.Parse("blue"))
				.StartAsync("Waiting for server to initialize job...", async delegate(StatusContext ctx)
				{
					Task timeoutTask = Task.Delay(JobCreationTimeout);
					if (await Task.WhenAny(jobCreatedOrFailed.Task, timeoutTask) == timeoutTask)
					{
						ctx.Status("Timeout waiting for server response");
					}
				});
		}
		else
		{
			Task task = Task.Delay(JobCreationTimeout);
			await Task.WhenAny(jobCreatedOrFailed.Task, task);
		}
		if (!jobCreatedOrFailed.Task.IsCompleted)
		{
			Logger.LogWarning("Timeout waiting for job {JobId} to be created on server", jobId);
			return JobResult<TResult>.Failure(JobErrorKind.Timeout, "Timeout waiting for job to be created on server. Job ID: " + jobId);
		}
		if (lastStatus == JobStatus.Failed)
		{
			string text = Orchestrator.GetJobState(migrationProjectId, jobId).Data?.Message ?? "Job failed during startup";
			Logger.LogError("Job {JobId} failed during startup: {Error}", jobId, text);
			return JobResult<TResult>.Failure(JobErrorKind.JobFailed, text);
		}
		if (lastState == null)
		{
			Logger.LogError("Job {JobId} state is null after creation", jobId);
			return JobResult<TResult>.Failure(JobErrorKind.Internal, "Job state is null after creation");
		}
		string remoteJobId = GetRemoteJobId(lastState);
		Logger.LogInformation("Remote job ID: {RemoteJobId}", remoteJobId);
		await OnJobStartedAsync(migrationProjectId, remoteJobId, jobOptions);
		if (ShouldWatch && lastState.Data is TResult initialState)
		{
			OnJobInfoAvailable(remoteJobId, initialState);
		}
		if (!ShouldWatch)
		{
			Logger.LogInformation("Job {RemoteJobId} started. Use 'status' command to check progress.", remoteJobId);
			returnedWhileJobStillRunning = true;
			if (lastState.Data is TResult data)
			{
				return JobResult<TResult>.Success(data);
			}
			return Orchestrator.GetJobResult(migrationProjectId, jobId);
		}
		TLoadingOptions options = CreateLoadingOptions(jobOptions, remoteJobId);
		TaskCompletionSource<JobState<TState>> jobCompletionSource = new TaskCompletionSource<JobState<TState>>();
		Result<TState> result = await Orchestrator.WatchJobAsync(migrationProjectId, remoteJobId, options, delegate(JobState<TState> state)
		{
			ProcessStateChanged(state);
			if (state.Status.IsTerminal())
			{
				jobCompletionSource.TrySetResult(state);
			}
		});
		if (!result.Ok)
		{
			Logger.LogError("Failed to watch job {RemoteJobId}: {Error}", remoteJobId, result.Error?.Message);
			return JobResult<TResult>.Failure(JobErrorKind.JobFailed, result.Error?.Message ?? "Failed to watch job");
		}
		JobState<TState> jobState = await jobCompletionSource.Task;
		Orchestrator.StopPollingStateChanges(migrationProjectId, remoteJobId);
		JobResult<TResult> result2;
		if (jobState.Data is TResult data2)
		{
			if (jobState.Status == JobStatus.Finished)
			{
				Logger.LogInformation("Job completed successfully: {RemoteJobId}", remoteJobId);
				result2 = JobResult<TResult>.Success(data2);
			}
			else
			{
				string text2 = jobState.Message ?? "Job failed";
				Logger.LogWarning("Job failed: {RemoteJobId} - {Error}", remoteJobId, text2);
				result2 = JobResult<TResult>.Failure(JobErrorKind.JobFailed, text2);
			}
		}
		else
		{
			Logger.LogWarning("Final state data is not of expected type, falling back to GetJobResult");
			result2 = Orchestrator.GetJobResult(migrationProjectId, remoteJobId);
		}
		await OnJobCompletedAsync(migrationProjectId, remoteJobId, result2);
		return result2;
	}

	protected virtual Task OnJobCompletedAsync(string migrationProjectId, string remoteJobId, JobResult<TResult> result)
	{
		return Task.CompletedTask;
	}
}
