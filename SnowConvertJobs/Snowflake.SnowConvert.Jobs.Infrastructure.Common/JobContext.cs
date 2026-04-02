using System;
using System.Collections.Generic;
using System.Threading;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Interfaces;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;

namespace Snowflake.SnowConvert.Jobs.Infrastructure.Common;

public class JobContext<TState> where TState : ICloneable<TState>
{
	private readonly object _stateLock = new object();

	private Action<JobState<TState>> OnJobStateChanged { get; }

	public string JobId { get; }

	public string MigrationProjectId { get; }

	public CancellationToken CancellationToken => CancellationSource.Token;

	public CancellationTokenSource CancellationSource { get; }

	public JobState<TState> State { get; private set; }

	public Dictionary<string, string> JobTags { get; } = new Dictionary<string, string>();

	public JobContext(string jobId, string migrationProjectId, Action<JobState<TState>> onJobStateChanged, JobState<TState> initialState)
	{
		JobId = jobId;
		MigrationProjectId = migrationProjectId;
		OnJobStateChanged = onJobStateChanged;
		State = initialState;
		CancellationSource = new CancellationTokenSource();
		InitializeJobsTags();
	}

	public void ReportStart()
	{
		UpdateStateWithStatus(JobStatus.InProgress, 0f, "Job starting...");
	}

	public void ReportProgress(Func<JobState<TState>, JobState<TState>> stateTransformation)
	{
		UpdateState(stateTransformation);
	}

	public void ReportFinish()
	{
		UpdateStateWithStatus(JobStatus.Finished, 100f, "Job finished");
	}

	public void ReportFailure(string errorMessage)
	{
		UpdateStateWithStatus(JobStatus.Failed, 0f, "Job failed: " + errorMessage);
	}

	public void ReportCancellation()
	{
		UpdateStateWithStatus(JobStatus.Cancelled, 0f, "Job was cancelled");
	}

	private void UpdateState(Func<JobState<TState>, JobState<TState>> stateTransformation)
	{
		JobState<TState> obj;
		lock (_stateLock)
		{
			obj = (State = stateTransformation(State));
		}
		OnJobStateChanged(obj);
	}

	private void UpdateStateWithStatus(JobStatus status, float percentage, string message)
	{
		UpdateState((JobState<TState> state) => new JobState<TState>
		{
			MigrationProjectId = MigrationProjectId,
			JobId = JobId,
			Status = status,
			Percentage = percentage,
			Message = message,
			Data = state.Data.Clone()
		});
	}

	private void InitializeJobsTags()
	{
		JobTags["jobId"] = JobId;
	}
}
