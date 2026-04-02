using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Cli.Console.Writers;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Storage.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Mappers;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Storage;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Utils;
using Snowflake.SnowConvert.Jobs.Services.Project;
using Snowflake.SnowConvert.Results;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.AiVerification;

public class AiVerificationStatusCommand : SimpleCommandBase<AiVerificationStatusSettings>
{
	private readonly IAiVerificationOrchestrator orchestrator;

	private readonly AiVerificationWriter writer;

	private readonly AiVerificationJobStorageHelper storageHelper;

	protected override string CommandName => "AiVerificationStatus";

	public AiVerificationStatusCommand(CommandDependencies dependencies, IAiVerificationOrchestrator orchestrator, AiVerificationWriter writer, AiVerificationJobStorageHelper storageHelper)
		: base(dependencies)
	{
		this.orchestrator = orchestrator;
		this.writer = writer;
		this.storageHelper = storageHelper;
	}

	protected override object GetTelemetryPayloadForStartedEvent(AiVerificationStatusSettings settings)
	{
		return new
		{
			HasJobId = !string.IsNullOrEmpty(settings.JobId),
			WatchMode = settings.Watch
		};
	}

	protected override async Task<Result> ExecuteCommandAsync(CommandContext context, AiVerificationStatusSettings settings, CancellationToken cancellationToken)
	{
		string resolvedCredentialsId = base.ResolvedSnowflakeConnectionId;
		string projectId = base.ProjectMetadata.ProjectId;
		JobStatus localStatus = JobStatus.Pending;
		DateTime? localStartTime = null;
		AiVerificationLoadingOptions loadingOptions;
		if (!string.IsNullOrEmpty(settings.JobId))
		{
			Result<JobRecord<AiVerificationStoredJobOptions>> result = await storageHelper.GetJobRecordAsync(base.ProjectRoot, projectId, settings.JobId);
			if (result.Ok && result.Data != null)
			{
				JobRecord<AiVerificationStoredJobOptions> data = result.Data;
				localStatus = data.Status;
				localStartTime = data.StartTime;
				loadingOptions = data.Options.ToLoadingOptions(base.ProjectRoot, projectId, settings.JobId);
				if (base.UseExplicitSnowflakeConnection)
				{
					loadingOptions.CredentialsId = resolvedCredentialsId;
				}
			}
			else
			{
				ProjectPaths.GetAiVerificationPaths(base.ProjectRoot).Deconstruct(out string SourceCodePath, out string ConvertedCodePath, out string AiVerificationOutputPath);
				string sourceCodeDirectoryPath = SourceCodePath;
				string convertedCodeDirectoryPath = ConvertedCodePath;
				string targetCodeDirectoryPath = AiVerificationOutputPath;
				List<AiVerificationCodeUnit> allCodeUnits = SelectedObjectsInterpreter.GetAllCodeUnits(convertedCodeDirectoryPath);
				loadingOptions = new AiVerificationLoadingOptions
				{
					JobId = settings.JobId,
					CredentialsId = resolvedCredentialsId,
					ProjectGuid = projectId,
					SourceCodeDirectoryPath = sourceCodeDirectoryPath,
					ConvertedCodeDirectoryPath = convertedCodeDirectoryPath,
					TargetCodeDirectoryPath = targetCodeDirectoryPath,
					SelectedObjects = allCodeUnits
				};
			}
		}
		else
		{
			Result<JobRecord<AiVerificationStoredJobOptions>> result2 = await storageHelper.GetLastJobRecordAsync(base.ProjectRoot, projectId);
			if (!result2.Ok || result2.Data == null)
			{
				return Result.Failure(ScErrors.Jobs.JobNotFound("No job ID provided and no previous jobs found in storage."));
			}
			JobRecord<AiVerificationStoredJobOptions> data2 = result2.Data;
			localStatus = data2.Status;
			localStartTime = data2.StartTime;
			loadingOptions = data2.Options.ToLoadingOptions(base.ProjectRoot, projectId, data2.JobId);
			if (base.UseExplicitSnowflakeConnection)
			{
				loadingOptions.CredentialsId = resolvedCredentialsId;
			}
		}
		writer.WriteStatusHeader(loadingOptions);
		AiVerificationStateData stateData;
		if (localStatus.IsTerminal() && !settings.Watch)
		{
			Logger.LogInformation("Job {JobId} is already in terminal state {Status} in local storage. Skipping server status check.", loadingOptions.JobId, localStatus);
			stateData = AiVerificationStateData.FromSpcsState(projectId, loadingOptions.JobId, JobStateMapper.MapJobStatusToString(localStatus), string.Empty, loadingOptions.SelectedObjects, StateDataMapper.MapAgentJobMode(null), AiVerificationStateFetcher.CreateCodePaths(loadingOptions));
			stateData.StartTime = localStartTime;
		}
		else if (settings.Watch)
		{
			loadingOptions.DownloadDetailedResults = true;
			stateData = await WatchJobWithProgressAsync(projectId, loadingOptions);
		}
		else
		{
			loadingOptions.DownloadDetailedResults = false;
			Result<AiVerificationStateData> statusResult = null;
			await Console.Status().Spinner(Spinner.Known.Default).SpinnerStyle(Style.Parse("blue"))
				.StartAsync("Fetching job status...", async delegate
				{
					statusResult = await orchestrator.WatchJobAsync(projectId, loadingOptions.JobId, loadingOptions, delegate
					{
					}, startPolling: false);
				});
			if (statusResult == null || !statusResult.Ok)
			{
				return Result.Failure(statusResult?.Error ?? ScErrors.Jobs.FetchStatusFailed("Unknown error"));
			}
			stateData = statusResult.Data;
			if (stateData.HasFinished)
			{
				Logger.LogInformation("Job {JobId} is finished. Fetching detailed results...", loadingOptions.JobId);
				loadingOptions.DownloadDetailedResults = true;
				await Console.Status().Spinner(Spinner.Known.Default).SpinnerStyle(Style.Parse("green"))
					.StartAsync("Job finished - downloading results...", async delegate
					{
						statusResult = await orchestrator.WatchJobAsync(projectId, loadingOptions.JobId, loadingOptions, delegate
						{
						}, startPolling: false);
					});
				if (statusResult != null && statusResult.Ok)
				{
					stateData = statusResult.Data;
				}
			}
		}
		Logger.LogInformation("Status fetched for job {JobId}: Status={Status}, CodeUnitResults={ResultCount}, OutputPath={OutputPath}", loadingOptions.JobId, stateData.Status, stateData.CodeUnitResults.Count, loadingOptions.TargetCodeDirectoryPath);
		writer.WriteStatus(stateData);
		if (stateData.CodeUnitResults.Count > 0)
		{
			Result result3 = await storageHelper.SaveCodeUnitResultsAsync(base.ProjectRoot, projectId, loadingOptions.JobId, stateData.CodeUnitResults);
			if (!result3.Ok)
			{
				Logger.LogWarning("Failed to save code unit results to storage: {Error}", result3.Error?.Message);
			}
			else
			{
				Logger.LogDebug("Saved {Count} code unit results to local storage for job {JobId}", stateData.CodeUnitResults.Count, loadingOptions.JobId);
			}
		}
		if (stateData.HasFinished)
		{
			Result result4 = await storageHelper.UpdateJobStatusAsync(base.ProjectRoot, projectId, loadingOptions.JobId, stateData.Status, DateTime.UtcNow);
			if (!result4.Ok)
			{
				Logger.LogWarning("Failed to update job status in storage: {Error}", result4.Error?.Message);
			}
			else
			{
				Logger.LogDebug("Job {JobId} status updated to {Status} in storage", loadingOptions.JobId, stateData.Status);
			}
		}
		return (stateData.Status == JobStatus.Failed) ? Result.Failure(ScErrors.Jobs.FetchStatusFailed("Job " + loadingOptions.JobId + " failed with exit code: " + stateData.ExitCode)) : Result.Success();
	}

	private async Task<AiVerificationStateData> WatchJobWithProgressAsync(string projectId, AiVerificationLoadingOptions loadingOptions)
	{
		TaskCompletionSource<AiVerificationStateData> completionSource = new TaskCompletionSource<AiVerificationStateData>();
		AiVerificationStateData latestState = null;
		await Console.Progress().AutoClear(enabled: false).HideCompleted(enabled: false)
			.Columns(new TaskDescriptionColumn(), new ProgressBarColumn(), new PercentageColumn(), new SpinnerColumn())
			.StartAsync(async delegate(ProgressContext ctx)
			{
				ProgressTask progressTask = ctx.AddTask("AI code conversion");
				Result<AiVerificationStateData> result = await orchestrator.WatchJobAsync(projectId, loadingOptions.JobId, loadingOptions, delegate(JobState<AiVerificationStateData> jobState)
				{
					AiVerificationStateData data = jobState.Data;
					if (data != null)
					{
						latestState = data;
						UpdateProgressFromState(progressTask, data);
						if (jobState.Status.IsTerminal())
						{
							progressTask.Value = 100.0;
							progressTask.StopTask();
							completionSource.TrySetResult(data);
						}
					}
				});
				if (!result.Ok)
				{
					Logger.LogError("Failed to watch job: {Error}", result.Error?.Message);
					progressTask.StopTask();
					AiVerificationStateData result2 = new AiVerificationStateData
					{
						Id = loadingOptions.JobId,
						MigrationProjectId = projectId,
						Status = JobStatus.Failed,
						ExitCode = string.Empty,
						CodeUnitResults = new List<AiVerificationCodeUnitStatus>()
					};
					completionSource.TrySetResult(result2);
				}
				else
				{
					if (!(latestState?.Status.IsTerminal() ?? false))
					{
						await completionSource.Task;
					}
					else
					{
						completionSource.TrySetResult(latestState);
					}
					orchestrator.StopPollingStateChanges(projectId, loadingOptions.JobId);
				}
			});
		return await completionSource.Task;
	}

	private static void UpdateProgressFromState(ProgressTask task, AiVerificationStateData state)
	{
		int num = state.TotalCodeUnits ?? 1;
		int processedCodeUnits = state.ProcessedCodeUnits;
		double value = ((num > 0) ? ((double)processedCodeUnits / (double)num * 100.0) : 0.0);
		task.Value = value;
		task.Description = $"Verified {processedCodeUnits}/{num} code units";
	}
}
