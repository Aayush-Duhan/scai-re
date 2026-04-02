using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Cli.Console.Formatting;
using Snowflake.SnowConvert.Cli.Console.Writers;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure;
using Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Interfaces;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Services.Credentials;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;
using Snowflake.SnowConvert.Jobs.Services.Git.Models;
using Snowflake.SnowConvert.Results;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands;

public abstract class JobCommandBase<TOptions, TState, TResult, TSettings> : CommandBase<TSettings> where TOptions : class where TState : class, ICloneable<TState> where TResult : class where TSettings : CommandSettings
{
	protected readonly IJobOrchestrator<TOptions, TResult, TState> Orchestrator;

	protected readonly IResultWriter<TOptions, TResult> Writer;

	protected readonly IGitService GitService;

	protected readonly ITomlCredentialsManager CredentialsManager;

	protected ProgressTask? ProgressTask;

	protected static readonly ProgressColumn[] IncrementalProgressColumns = new ProgressColumn[4]
	{
		new TaskDescriptionColumn(),
		new ProgressBarColumn(),
		new PercentageColumn(),
		new SpinnerColumn()
	};

	protected static readonly ProgressColumn[] InfiniteProgressColumns = new ProgressColumn[2]
	{
		new TaskDescriptionColumn(),
		new SpinnerColumn()
	};

	private string JobType => Orchestrator.JobType;

	protected override string CommandName => JobType;

	protected virtual GitStrategy GitStrategy => Snowflake.SnowConvert.Jobs.Services.Git.Models.GitStrategy.None;

	protected virtual bool ShowProgressBar => Writer.SupportsProgressBar;

	protected virtual SnowflakeConnectionRequirements SnowflakeRequirements => SnowflakeConnectionRequirements.Default;

	protected override bool RequiresSnowflakeAuthentication => SnowflakeRequirements.IsRequired;

	protected JobCommandBase(IJobOrchestrator<TOptions, TResult, TState> orchestrator, IResultWriter<TOptions, TResult> writer, CommandDependencies dependencies)
		: base(dependencies)
	{
		Orchestrator = orchestrator;
		Writer = writer;
		GitService = dependencies.GitService;
		CredentialsManager = dependencies.CredentialsManager;
	}

	public override async Task<int> ExecuteAsync(CommandContext context, TSettings settings, CancellationToken cancellationToken)
	{
		if (!ValidateTermsAndConditionsIfRequired())
		{
			return 1;
		}
		if (!ValidateNoUnknownArguments(context))
		{
			return 1;
		}
		bool flag = await NetworkConnectivityChecker.IsInternetAvailableAsync(CancellationToken.None);
		if (!flag && !SupportsOfflineMode)
		{
			DisplayAndLogError(Result.CreateError("INT0004"));
			return 1;
		}
		if (!ValidateProjectIfRequired())
		{
			return 1;
		}
		if (!flag)
		{
			if (!HandleOfflineMode())
			{
				return 1;
			}
		}
		else if (RequiresSnowflakeAuthentication && !(await ResolveSnowflakeConnectionAsync(settings)))
		{
			return 1;
		}
		Result<TOptions> result = await PrepareAndBuildOptionsAsync(settings);
		if (!result.Ok)
		{
			return 1;
		}
		return await ExecuteJobWithScopesAsync(result.Data);
	}

	protected override async Task<bool> ResolveSnowflakeConnectionAsync(TSettings settings)
	{
		string explicitConnectionName = CommandBase<TSettings>.GetConnectionNameFromSettings(settings);
		string connectionName = explicitConnectionName ?? base.ProjectMetadata?.SnowflakeConnection;
		Result<string> connectionResult = await ConnectionResolver.ResolveSnowflakeConnectionAsync(connectionName);
		if (!connectionResult.Ok)
		{
			DisplayAndLogError(connectionResult.Error, "Connection authentication failed");
			return false;
		}
		if (!(await CredentialsManager.LoadCredentialsAsync(new QualifiedCredentialsId
		{
			DbType = DbType.Snowflake,
			Id = connectionResult.Data
		}) is BaseSnowflakeCredentials snowflakeCredentials))
		{
			DisplayAndLogError(Result.CreateError("JOB0003", ("JobType", Orchestrator.JobType)), "Connection authentication failed");
			return false;
		}
		if (SnowflakeRequirements.IsRequired)
		{
			Result result = SnowflakeRequirements.Validate(snowflakeCredentials, Orchestrator.JobType);
			if (!result.Ok)
			{
				DisplayAndLogError(result.Error, "Connection authentication failed");
				return false;
			}
		}
		Result result2 = await ConnectionResolver.TestConnectionAsync(connectionResult.Data, DbType.Snowflake);
		if (!result2.Ok)
		{
			DisplayAndLogError(result2.Error, "Connection authentication failed");
			return false;
		}
		SetResolvedSnowflakeConnection(connectionResult.Data, !string.IsNullOrEmpty(explicitConnectionName), snowflakeCredentials);
		return true;
	}

	private async Task<Result<TOptions>> PrepareAndBuildOptionsAsync(TSettings settings)
	{
		Result result = await PrepareExecutionAsync(settings);
		if (!result.Ok)
		{
			DisplayAndLogError(result.Error, "Preparation");
			return Result<TOptions>.Failure(result.Error);
		}
		Result<TOptions> result2 = BuildOptions(settings);
		if (!result2.Ok)
		{
			DisplayAndLogError(result2.Error, "Configuration");
			return result2;
		}
		Writer.WriteOptions(result2.Data);
		return result2;
	}

	private async Task<int> ExecuteJobWithScopesAsync(TOptions jobOptions)
	{
		Result<IGitScope> result = await GitService.BeginScopeAsync(GitStrategy);
		if (!result.Ok)
		{
			DisplayAndLogError(result.Error, "Git scope");
			return 1;
		}
		IGitScope scope = result.Data;
		string projectId = base.ProjectMetadata.ProjectId;
		InitializeTelemetryTags();
		int result2;
		try
		{
			int num;
			_ = num - 1;
			_ = 2;
			try
			{
				Logger.LogInformation("Starting {JobType} for project {ProjectId}", JobType, projectId);
				JobResult<TResult> jobResult = ((!ShowProgressBar) ? (await RunJobAsync(projectId, jobOptions)) : (await ExecuteWithProgressAsync(jobOptions)));
				JobResult<TResult> jobResult2 = jobResult;
				if (ProgressTask != null && !ProgressTask.IsFinished && IsJobCompleted(jobResult2))
				{
					ProgressTask.Value = 100.0;
					ProgressTask.StopTask();
				}
				if (jobResult2.Ok)
				{
					await scope.CompleteAsync(GitStrategy.CommitMessage);
				}
				result2 = HandleJobResult(jobResult2);
			}
			catch (Exception exception)
			{
				Logger.LogError(exception, "Unexpected error during {JobType} execution", JobType);
				TelemetryService.TrackException(exception, new
				{
					JobType = JobType,
					ProjectId = projectId
				}, GetTelemetryTags());
				result2 = 1;
			}
		}
		finally
		{
			await TelemetryService.FlushAsync();
			await scope.DisposeAsync();
			Console.DisplayGitScopeStatus(scope, GitStrategy);
			CleanupLogsAndDisplayLogFileLocation();
		}
		return result2;
	}

	protected virtual Task<Result> PrepareExecutionAsync(TSettings settings)
	{
		return Task.FromResult(Result.Success());
	}

	protected virtual async Task<JobResult<TResult>> ExecuteWithProgressAsync(TOptions jobOptions)
	{
		JobResult<TResult> result = null;
		await Console.Progress().AutoClear(enabled: false).Columns(IncrementalProgressColumns)
			.StartAsync(async delegate(ProgressContext ctx)
			{
				ProgressTask = ctx.AddTask("[green]" + JobType + "[/]");
				ProgressTask.StartTask();
				result = await RunJobAsync(base.ProjectMetadata.ProjectId, jobOptions);
			});
		return result;
	}

	protected abstract Result<TOptions> BuildOptions(TSettings settings);

	protected virtual async Task<JobResult<TResult>> RunJobAsync(string migrationProjectId, TOptions jobOptions)
	{
		return await RunOrchestratorAsync(Orchestrator, migrationProjectId, jobOptions, ProgressTask, ProcessStateChanged);
	}

	protected async Task<JobResult<TJobResult>> RunOrchestratorAsync<TJobOptions, TJobResult, TJobState>(IJobOrchestrator<TJobOptions, TJobResult, TJobState> orchestrator, string projectId, TJobOptions options, ProgressTask? progressTask, Action<JobState<TJobState>>? onStateChanged = null) where TJobOptions : class where TJobResult : class where TJobState : class, ICloneable<TJobState>
	{
		TaskCompletionSource completionSource = new TaskCompletionSource();
		string jobId = orchestrator.StartJob(projectId, options, delegate(JobState<TJobState> state)
		{
			if (onStateChanged != null)
			{
				onStateChanged(state);
			}
			else if (progressTask != null && !progressTask.IsIndeterminate)
			{
				progressTask.Value = state.Percentage;
			}
			if (state.Status.IsTerminal())
			{
				completionSource.TrySetResult();
			}
		});
		Logger.LogInformation("{JobType} job started: {JobId}", orchestrator.JobType, jobId);
		await completionSource.Task;
		progressTask?.StopTask();
		JobResult<TJobResult> jobResult = orchestrator.GetJobResult(projectId, jobId);
		if (jobResult.Ok)
		{
			Logger.LogInformation("{JobType} job completed successfully: {JobId}", orchestrator.JobType, jobId);
		}
		else
		{
			Logger.LogWarning("{JobType} job failed: {JobId} - {Error}", orchestrator.JobType, jobId, jobResult.Error?.Message);
		}
		return jobResult;
	}

	protected virtual bool IsJobCompleted(JobResult<TResult> result)
	{
		return true;
	}

	protected virtual int HandleJobResult(JobResult<TResult> result)
	{
		if (result.Ok)
		{
			Writer.WriteResults(result.Data);
			return 0;
		}
		string text = result.Error?.Message ?? "Unknown error";
		DisplayAndLogError(Writer.JobTitle + " failed: " + text, Writer.JobTitle);
		return 1;
	}

	protected abstract void ProcessStateChanged(JobState<TState> state);

	protected void UpdateProgress(double percentage, string? description = null)
	{
		if (ProgressTask != null && !ProgressTask.IsFinished)
		{
			double num = ((percentage <= 1.0) ? (percentage * 100.0) : percentage);
			if (num > 0.0 && num < 1.0)
			{
				num = 1.0;
			}
			num = Math.Clamp(num, 0.0, 100.0);
			ProgressTask.Value = num;
			if (!string.IsNullOrEmpty(description))
			{
				ProgressTask.Description = description;
			}
			if (num >= 100.0)
			{
				ProgressTask.StopTask();
			}
		}
	}

	protected virtual void InitializeTelemetryTags()
	{
		TelemetryService.CommonTags["jobType"] = JobType;
	}

	protected virtual Dictionary<string, string> GetTelemetryTags()
	{
		return new Dictionary<string, string> { ["jobType"] = JobType };
	}
}
