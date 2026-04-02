using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Mobilize.Common.TelemetryMonitor.Interfaces;
using Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Interfaces;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Infrastructure.Utils;
using Snowflake.SnowConvert.Jobs.Services.Credentials;

namespace Snowflake.SnowConvert.Jobs.Infrastructure.Common;

public abstract class JobOrchestratorBase<TOptions, TResult, TStateData> : IJobOrchestrator<TOptions, TResult, TStateData> where TOptions : class where TResult : class where TStateData : class, ICloneable<TStateData>
{
	protected readonly IJobManager<TResult, TStateData> JobManager;

	protected readonly ILogger<JobOrchestratorBase<TOptions, TResult, TStateData>> Logger;

	protected readonly ITelemetryService TelemetryService;

	protected readonly ICredentialsManager CredentialsManager;

	public abstract string JobType { get; }

	protected JobOrchestratorBase(IJobManager<TResult, TStateData> jobManager, ICredentialsManager credentialsManager, ITelemetryService telemetryService, ILogger<JobOrchestratorBase<TOptions, TResult, TStateData>>? logger = null)
	{
		JobManager = jobManager;
		CredentialsManager = credentialsManager;
		TelemetryService = telemetryService;
		Logger = logger ?? new NullLogger<JobOrchestratorBase<TOptions, TResult, TStateData>>();
	}

	protected abstract Task<TResult> StartJobAsync(TOptions options, JobContext<TStateData> jobContext);

	protected virtual Task OnLocalJobCompletedAsync(TResult result, TOptions options, JobContext<TStateData> jobContext)
	{
		return Task.CompletedTask;
	}

	public string StartJob(string migrationProjectId, TOptions options, Action<JobState<TStateData>> onStateChanged)
	{
		JobContext<TStateData> jobContext = JobManager.CreateJob(migrationProjectId, onStateChanged, CreateInitialState(options));
		string jobDescriptor = WriteJobDescriptor(migrationProjectId, jobContext.JobId);
		Logger.LogInformation("Created {JobDescriptor} (it has not started yet).", jobDescriptor);
		InitializeTelemetryServiceTags(migrationProjectId, jobContext, options);
		ReportTelemetryJobInitialState(jobContext);
		Task.Run(async delegate
		{
			Stopwatch stopwatch = Stopwatch.StartNew();
			try
			{
				_ = 1;
				try
				{
					Logger.LogInformation("Starting {JobDescriptor}.", jobDescriptor);
					jobContext.ReportStart();
					TResult result = await StartJobAsync(options, jobContext);
					await OnLocalJobCompletedAsync(result, options, jobContext);
					stopwatch.Stop();
					Logger.LogInformation("{JobDescriptor} has finished (status = {JobStatus}), results are being stored.", jobDescriptor, jobContext.State.Status);
					JobManager.StoreResult(jobContext.MigrationProjectId, jobContext.JobId, result);
					Logger.LogInformation("{JobDescriptor} has finished (status = {JobStatus}), results have been stored.", jobDescriptor, jobContext.State.Status);
					ReportTelemetryJobCompletedState(result, jobContext, stopwatch.ElapsedMilliseconds, success: true);
					jobContext.ReportFinish();
				}
				catch (OperationCanceledException)
				{
					stopwatch.Stop();
					Logger.LogWarning("{JobDescriptor} has been cancelled.", jobDescriptor);
					ReportTelemetryJobCompletedWithError(jobContext, stopwatch.ElapsedMilliseconds, "Cancelled", "Operation was cancelled");
					jobContext.ReportCancellation();
				}
				catch (Exception ex2)
				{
					stopwatch.Stop();
					Logger.LogError("{JobDescriptor} has failed. Exception: {Exception}", jobDescriptor, ex2);
					TelemetryService.TrackException(ex2, new { }, jobContext.JobTags);
					ReportTelemetryJobCompletedWithError(jobContext, stopwatch.ElapsedMilliseconds, ex2.GetType().Name, ErrorMessageSanitizer.Sanitize(ex2.Message));
					jobContext.ReportFailure(ex2.Message);
				}
			}
			finally
			{
				await TelemetryService.FlushAsync();
			}
		}, jobContext.CancellationToken);
		return jobContext.JobId;
	}

	public JobResult<JobState<TStateData>> GetJobState(string migrationProjectId, string jobId)
	{
		JobContext<TStateData> job = JobManager.GetJob(migrationProjectId, jobId);
		if (job != null)
		{
			return JobResult<JobState<TStateData>>.Success(job.State);
		}
		return JobResult<JobState<TStateData>>.Failure(JobErrorKind.JobNotFound);
	}

	public JobResult<TResult> GetJobResult(string migrationProjectId, string jobId)
	{
		if (!JobManager.TryGetResult(migrationProjectId, jobId, out var result))
		{
			JobContext<TStateData> job = JobManager.GetJob(migrationProjectId, jobId);
			if (job != null && job.State.Status == JobStatus.Failed)
			{
				return JobResult<TResult>.Failure(JobErrorKind.JobFailed, job.State.Message);
			}
			return JobResult<TResult>.Failure(JobErrorKind.JobNotFound);
		}
		if (result == null)
		{
			JobContext<TStateData> job2 = JobManager.GetJob(migrationProjectId, jobId);
			if (job2 != null && job2.State.Status == JobStatus.Failed)
			{
				string errorMessageFromState = GetErrorMessageFromState(job2);
				return JobResult<TResult>.Failure(JobErrorKind.JobFailed, errorMessageFromState);
			}
			return JobResult<TResult>.Failure(JobErrorKind.JobNotCompleted);
		}
		return JobResult<TResult>.Success(result);
	}

	protected virtual string GetErrorMessageFromState(JobContext<TStateData> jobContext)
	{
		if (!string.IsNullOrEmpty(jobContext.State.Message))
		{
			return jobContext.State.Message;
		}
		return "Job failed";
	}

	public JobResult<string> CancelJob(string migrationProjectId, string jobId)
	{
		JobContext<TStateData> job = JobManager.GetJob(migrationProjectId, jobId);
		if (job == null)
		{
			return JobResult<string>.Failure(JobErrorKind.JobNotFound);
		}
		try
		{
			TelemetryService.TrackEvent("jobCancellationRequested", new
			{
				JobId = job.JobId,
				MigrationProjectId = migrationProjectId
			}, job.JobTags);
			return JobManager.CancelJob(migrationProjectId, jobId) ? JobResult<string>.Success(job.JobId) : JobResult<string>.Failure(JobErrorKind.Internal, "Failed to cancel job");
		}
		catch (ObjectDisposedException)
		{
			return JobResult<string>.Failure(JobErrorKind.Internal, "Job cancellation source was already disposed");
		}
		catch (Exception ex2)
		{
			TelemetryService.TrackException(ex2, new
			{
				Message = "Failed to cancel job"
			}, job.JobTags);
			return JobResult<string>.Failure(JobErrorKind.Unexpected, "Failed to cancel job: " + ex2.Message);
		}
	}

	public abstract TStateData CreateInitialState(TOptions options);

	protected string WriteJobDescriptor(string migrationProjectId, string jobId)
	{
		return $"Job (Job ID = {jobId}, Type = {JobType}, Migration Project = {migrationProjectId})";
	}

	protected virtual object GetTelemetryJobInitialStatePayload(JobContext<TStateData> jobContext)
	{
		return jobContext.State.Data;
	}

	protected virtual object GetTelemetryJobCompletedStatePayload(TResult result)
	{
		return result;
	}

	protected virtual void AddJobTags(JobContext<TStateData> jobContext)
	{
	}

	protected virtual void OnInitializeTelemetryServiceTags(string migrationProjectId, JobContext<TStateData> jobContext, TOptions options)
	{
	}

	private void InitializeTelemetryServiceTags(string migrationProjectId, JobContext<TStateData> jobContext, TOptions options)
	{
		TelemetryService.CommonTags["jobType"] = JobType;
		TelemetryService.CommonTags["migrationProjectId"] = migrationProjectId;
		OnInitializeTelemetryServiceTags(migrationProjectId, jobContext, options);
		AddJobTags(jobContext);
	}

	private void ReportTelemetryJobInitialState(JobContext<TStateData> jobContext)
	{
		TelemetryService.TrackEvent("jobStarted", GetTelemetryJobInitialStatePayload(jobContext), jobContext.JobTags);
	}

	private void ReportTelemetryJobCompletedState(TResult result, JobContext<TStateData> jobContext, long durationMs, bool success)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>
		{
			["Success"] = success,
			["Duration"] = durationMs
		};
		object telemetryJobCompletedStatePayload = GetTelemetryJobCompletedStatePayload(result);
		if (telemetryJobCompletedStatePayload != null)
		{
			PropertyInfo[] properties = telemetryJobCompletedStatePayload.GetType().GetProperties();
			foreach (PropertyInfo propertyInfo in properties)
			{
				object value = propertyInfo.GetValue(telemetryJobCompletedStatePayload);
				if (value != null)
				{
					dictionary[propertyInfo.Name] = value;
				}
			}
		}
		TelemetryService.TrackEvent("jobCompleted", dictionary, jobContext.JobTags);
	}

	private void ReportTelemetryJobCompletedWithError(JobContext<TStateData> jobContext, long durationMs, string errorType, string errorMessage)
	{
		Dictionary<string, object> data = new Dictionary<string, object>
		{
			["Success"] = false,
			["Duration"] = durationMs,
			["ErrorType"] = errorType,
			["ErrorMessage"] = errorMessage
		};
		TelemetryService.TrackEvent("jobCompleted", data, jobContext.JobTags);
	}
}
