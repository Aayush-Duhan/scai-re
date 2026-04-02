using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.AiVerification.Interfaces;
using Snowflake.AiVerification.Models;
using Snowflake.AiVerification.Models.SnowApiResponse;
using Snowflake.AiVerification.Models.Status;

namespace Snowflake.AiVerification.Jobs;

public class ProgressManager : IProgressManager
{
	private readonly string jobId;

	private readonly List<CodeUnit> objects;

	private readonly IStatusReader<JobStatus> jobStatusReader;

	private readonly Lock lockObj = new Lock();

	private readonly ILogger? logger;

	private JobStatus lastProgressUpdate;

	private bool isListeningForUpdates;

	private bool HasAgentJobFinished
	{
		get
		{
			JobState? jobState = lastProgressUpdate?.Status;
			if (jobState.HasValue)
			{
				JobState valueOrDefault = jobState.GetValueOrDefault();
				if ((uint)(valueOrDefault - 2) <= 1u)
				{
					return true;
				}
			}
			return false;
		}
	}

	public event StatusChangedEventHandler? StatusUpdated;

	public ProgressManager(string migrationProjectId, string jobId, List<CodeUnit> objects, IStatusReader<JobStatus> jobStatusReader, CodePaths? codePaths = null, ILogger? logger = null)
	{
		this.jobId = jobId;
		this.objects = objects;
		this.jobStatusReader = jobStatusReader;
		this.logger = logger;
		lastProgressUpdate = JobStatus.FromSpcsState(migrationProjectId, jobId, "PENDING", "AIV0", objects, AgentJobMode.OneSided, 0, codePaths);
	}

	public void StartListeningForProgressUpdates(TimeSpan frequency, CancellationToken? cancellationToken = null)
	{
		if (!isListeningForUpdates)
		{
			isListeningForUpdates = true;
			Task.Run(async delegate
			{
				await ListenForProgressUpdatesAsync(frequency, cancellationToken);
			});
			this.StatusUpdated?.Invoke(this, lastProgressUpdate);
		}
	}

	private async Task ListenForProgressUpdatesAsync(TimeSpan frequency, CancellationToken? cancellationToken)
	{
		CancellationToken actualCancellationToken = cancellationToken ?? CancellationToken.None;
		while (!actualCancellationToken.IsCancellationRequested && !HasAgentJobFinished)
		{
			await ReadLatestProgressUpdateAsync().WaitAsync(actualCancellationToken);
			await Task.Delay(frequency, actualCancellationToken);
		}
		if (HasAgentJobFinished)
		{
			logger?.LogInformation("Job {JobId} has finished. No further progress updates will be read.", jobId);
		}
		if (actualCancellationToken.IsCancellationRequested)
		{
			logger?.LogInformation("Progress updates for job {JobId} have been cancelled.", jobId);
		}
	}

	public async Task<JobStatus?> ReadLatestProgressUpdateAsync()
	{
		if (HasAgentJobFinished)
		{
			return lastProgressUpdate;
		}
		JobStatus jobStatus = await jobStatusReader.ReadCurrentStatusAsync();
		using (lockObj.EnterScope())
		{
			if (!jobStatus.IsMoreRecentThan(lastProgressUpdate))
			{
				lastProgressUpdate.Mode = jobStatus.Mode;
				return lastProgressUpdate;
			}
			lastProgressUpdate = jobStatus;
			this.StatusUpdated?.Invoke(this, lastProgressUpdate);
			logger?.LogInformation("Progress update for job {JobId} has been read (Status = {Status}, Progress = {Processed}/{Total}).", jobId, lastProgressUpdate.Status, lastProgressUpdate.ProcessedCodeUnits, lastProgressUpdate.TotalCodeUnits);
		}
		return lastProgressUpdate;
	}
}
