using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Mobilize.Common.TelemetryMonitor.Interfaces;
using Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Interfaces;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Services.Credentials;
using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Jobs.Infrastructure.Common;

public abstract class AsyncJobOrchestratorBase<TOptions, TLoadingOptions, TResult, TStateData> : JobOrchestratorBase<TOptions, TResult, TStateData>, IAsyncJobOrchestrator<TOptions, TLoadingOptions, TResult, TStateData>, IJobOrchestrator<TOptions, TResult, TStateData>, IDisposable where TOptions : class where TLoadingOptions : class where TResult : class where TStateData : class, ICloneable<TStateData>
{
	protected readonly ConcurrentDictionary<string, CancellationTokenSource> PollingCancellationTokensByQualifiedJobId = new ConcurrentDictionary<string, CancellationTokenSource>();

	protected virtual TimeSpan PollingInterval => TimeSpan.FromSeconds(10L);

	protected AsyncJobOrchestratorBase(IJobManager<TResult, TStateData> jobManager, ICredentialsManager credentialsManager, ITelemetryService telemetryService, ILogger<JobOrchestratorBase<TOptions, TResult, TStateData>>? logger = null)
		: base(jobManager, credentialsManager, telemetryService, logger)
	{
	}

	public virtual async Task<Result<TStateData>> WatchJobAsync(string migrationProjectId, string jobId, TLoadingOptions options, Action<JobState<TStateData>> onStateChanged, bool startPolling = true)
	{
		Result<TStateData> result = await FetchStateAsync(migrationProjectId, jobId, options);
		if (!result.TryRead(out TStateData data, out Error _))
		{
			return result;
		}
		JobContext<TStateData> jobContext = JobManager.LoadJob(migrationProjectId, jobId, onStateChanged, data);
		if (startPolling && !jobContext.State.Status.IsTerminal())
		{
			StartPollingStateChanges(jobContext, options);
		}
		return result;
	}

	public void StopPollingStateChanges(string migrationProjectId, string jobId)
	{
		string qualifiedId = GetQualifiedId(migrationProjectId, jobId);
		if (PollingCancellationTokensByQualifiedJobId.TryGetValue(qualifiedId, out CancellationTokenSource value))
		{
			value.Cancel();
			PollingCancellationTokensByQualifiedJobId.TryRemove(qualifiedId, out CancellationTokenSource _);
			value.Dispose();
		}
	}

	protected void StartPollingStateChanges(JobContext<TStateData> jobContext, TLoadingOptions loadingOptions)
	{
		CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
		CancellationToken cancellationToken = cancellationTokenSource.Token;
		Task.Run(async delegate
		{
			_ = 2;
			try
			{
				bool flag = true;
				while (flag && !jobContext.State.Status.IsTerminal() && !cancellationToken.IsCancellationRequested)
				{
					await Task.Delay(PollingInterval, cancellationToken);
					Result<TStateData> newState = await FetchStateAsync(jobContext.MigrationProjectId, jobContext.JobId, loadingOptions);
					flag = await ReactToStateChangeAsync(jobContext, newState);
				}
			}
			catch (OperationCanceledException)
			{
			}
		}, cancellationToken);
		string qualifiedId = GetQualifiedId(jobContext.MigrationProjectId, jobContext.JobId);
		PollingCancellationTokensByQualifiedJobId[qualifiedId] = cancellationTokenSource;
	}

	protected static string GetQualifiedId(string migrationProjectId, string jobId)
	{
		return migrationProjectId + ":" + jobId;
	}

	protected abstract Task<Result<TStateData>> FetchStateAsync(string migrationProjectId, string jobId, TLoadingOptions loadingOptions);

	protected abstract Task<bool> ReactToStateChangeAsync(JobContext<TStateData> jobContext, Result<TStateData> newState);

	protected virtual Task OnRemoteJobCompletedAsync(JobContext<TStateData> jobContext, TLoadingOptions loadingOptions, TStateData finalState)
	{
		return Task.CompletedTask;
	}

	public void Dispose()
	{
		foreach (CancellationTokenSource value in PollingCancellationTokensByQualifiedJobId.Values)
		{
			value.Cancel();
			value.Dispose();
		}
		PollingCancellationTokensByQualifiedJobId.Clear();
	}
}
