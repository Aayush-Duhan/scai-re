using System;
using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Interfaces;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;

namespace Snowflake.SnowConvert.Jobs.Infrastructure.Common;

public class JobManager<TResult, TState> : IJobManager<TResult, TState> where TState : ICloneable<TState>
{
	private readonly ConcurrentDictionary<string, JobContext<TState>> _jobs = new ConcurrentDictionary<string, JobContext<TState>>();

	private readonly ConcurrentDictionary<string, TResult> _results = new ConcurrentDictionary<string, TResult>();

	private static string GetQualifiedId(string migrationProjectId, string jobId)
	{
		return migrationProjectId + ":" + jobId;
	}

	public JobContext<TState> CreateJob(string migrationProjectId, Action<JobState<TState>> onJobStateChanged, TState initialState)
	{
		string jobId = Guid.NewGuid().ToString();
		return InitializeJobContext(migrationProjectId, jobId, onJobStateChanged, initialState, "Initializing...");
	}

	public JobContext<TState> LoadJob(string migrationProjectId, string jobId, Action<JobState<TState>> onJobStateChanged, TState currentState)
	{
		return InitializeJobContext(migrationProjectId, jobId, onJobStateChanged, currentState, "Loading...");
	}

	private JobContext<TState> InitializeJobContext(string migrationProjectId, string jobId, Action<JobState<TState>> onJobStateChanged, TState jobState, string initialStateMessage)
	{
		JobContext<TState> jobContext = new JobContext<TState>(jobId, migrationProjectId, onJobStateChanged, new JobState<TState>
		{
			MigrationProjectId = migrationProjectId,
			JobId = jobId,
			Message = initialStateMessage,
			Data = jobState
		});
		_jobs[GetQualifiedId(migrationProjectId, jobId)] = jobContext;
		return jobContext;
	}

	public JobContext<TState>? GetJob(string migrationProjectId, string jobId)
	{
		_jobs.TryGetValue(GetQualifiedId(migrationProjectId, jobId), out JobContext<TState> value);
		return value;
	}

	public bool CancelJob(string migrationProjectId, string jobId)
	{
		JobContext<TState> job = GetJob(migrationProjectId, jobId);
		if (job == null)
		{
			return false;
		}
		try
		{
			job.CancellationSource.Cancel();
			job.State.Status = JobStatus.Cancelled;
			job.State.Message = "Job cancelled by user";
			return true;
		}
		catch
		{
			return false;
		}
	}

	public void StoreResult(string migrationProjectId, string jobId, TResult result)
	{
		_results[GetQualifiedId(migrationProjectId, jobId)] = result;
	}

	public bool TryGetResult(string migrationProjectId, string jobId, [MaybeNullWhen(false)] out TResult result)
	{
		return _results.TryGetValue(GetQualifiedId(migrationProjectId, jobId), out result);
	}

	public void CleanupOldJobs(TimeSpan age)
	{
	}
}
