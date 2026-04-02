using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Cli.Console.Writers;
using Snowflake.SnowConvert.Cli.Services.Connection;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Storage.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Mappers;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Storage;
using Snowflake.SnowConvert.Results;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.EtlVerification;

public class EtlVerificationStatusCommand : SimpleCommandBase<EtlVerificationStatusSettings>
{
	private readonly IAiVerificationOrchestrator orchestrator;

	private readonly IConnectionResolver connectionResolver;

	private readonly AiVerificationWriter writer;

	private readonly AiVerificationJobStorageHelper storageHelper;

	protected override string CommandName => "EtlVerificationStatus";

	public EtlVerificationStatusCommand(CommandDependencies dependencies, IAiVerificationOrchestrator orchestrator, AiVerificationWriter writer, IConnectionResolver connectionResolver, AiVerificationJobStorageHelper storageHelper)
		: base(dependencies)
	{
		this.orchestrator = orchestrator;
		this.writer = writer;
		this.connectionResolver = connectionResolver;
		this.storageHelper = storageHelper;
	}

	protected override async Task<Result> ExecuteCommandAsync(CommandContext context, EtlVerificationStatusSettings settings, CancellationToken cancellationToken)
	{
		Result<string> result = await connectionResolver.ResolveConnectionIdAsync(settings.ConnectionName, DbType.Snowflake);
		if (!result.Ok)
		{
			return Result.Failure(result.Error);
		}
		string credentialsId = result.Data;
		string projectId = base.ProjectMetadata.ProjectId;
		JobStatus status;
		DateTime? startTime;
		AiVerificationLoadingOptions loadingOptions;
		if (!string.IsNullOrEmpty(settings.JobId))
		{
			Result<JobRecord<AiVerificationStoredJobOptions>> result2 = await storageHelper.GetJobRecordAsync(base.ProjectRoot, projectId, settings.JobId);
			if (!result2.Ok || result2.Data == null)
			{
				return Result.Failure(Result.CreateError("JOB_NOT_FOUND", "ETL verification job " + settings.JobId + " not found"));
			}
			JobRecord<AiVerificationStoredJobOptions> data = result2.Data;
			status = data.Status;
			startTime = data.StartTime;
			loadingOptions = data.Options.ToLoadingOptions(base.ProjectRoot, projectId, settings.JobId);
			loadingOptions.CredentialsId = credentialsId;
		}
		else
		{
			Result<JobRecord<AiVerificationStoredJobOptions>> result3 = await storageHelper.GetLastJobRecordAsync(base.ProjectRoot, projectId);
			if (!result3.Ok || result3.Data == null)
			{
				return Result.Failure(result3.Error ?? Result.CreateError("NO_JOB_FOUND", "No ETL verification job found"));
			}
			JobRecord<AiVerificationStoredJobOptions> data2 = result3.Data;
			status = data2.Status;
			startTime = data2.StartTime;
			loadingOptions = data2.Options.ToLoadingOptions(base.ProjectRoot, projectId, data2.JobId);
			loadingOptions.CredentialsId = credentialsId;
		}
		writer.WriteStatusHeader(loadingOptions);
		AiVerificationStateData stateData = null;
		bool flag = false;
		if (status.IsTerminal() && !settings.Watch)
		{
			string targetCodeDirectoryPath = loadingOptions.TargetCodeDirectoryPath;
			if (Directory.Exists(targetCodeDirectoryPath) && Directory.EnumerateFileSystemEntries(targetCodeDirectoryPath).Any())
			{
				Logger.LogInformation("Job {JobId} is already in terminal state {Status} in local storage and results are present. Skipping server status check.", loadingOptions.JobId, status);
				stateData = AiVerificationStateData.FromSpcsState(projectId, loadingOptions.JobId, JobStateMapper.MapJobStatusToString(status), string.Empty, loadingOptions.SelectedObjects, StateDataMapper.MapAgentJobMode(null), AiVerificationStateFetcher.CreateCodePaths(loadingOptions));
				stateData.StartTime = startTime;
			}
			else
			{
				Logger.LogInformation("Job {JobId} is in terminal state {Status} in local storage, but results are missing. Fetching from server.", loadingOptions.JobId, status);
				flag = true;
			}
		}
		if (settings.Watch && !flag)
		{
			loadingOptions.DownloadDetailedResults = true;
			stateData = await WatchJobWithProgressAsync(projectId, loadingOptions);
		}
		else if (!status.IsTerminal() && !flag)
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
					.StartAsync("Job finished - downloading ETL verification results...", async delegate
					{
						statusResult = await orchestrator.WatchJobAsync(projectId, loadingOptions.JobId, loadingOptions, delegate
						{
						}, startPolling: false);
					});
				if (statusResult != null && statusResult.Ok)
				{
					stateData = statusResult.Data;
				}
				else
				{
					Logger.LogError("Failed to download ETL verification results: {Error}", statusResult?.Error?.Message);
					AnsiConsole.MarkupLine("[red]Failed to download ETL verification results. Check logs for details.[/]");
				}
			}
		}
		else if (flag)
		{
			Logger.LogInformation("Job {JobId} results are missing. Downloading...", loadingOptions.JobId);
			loadingOptions.DownloadDetailedResults = true;
			Result<AiVerificationStateData> statusResult2 = null;
			await Console.Status().Spinner(Spinner.Known.Default).SpinnerStyle(Style.Parse("green"))
				.StartAsync("Downloading ETL verification results...", async delegate
				{
					statusResult2 = await orchestrator.WatchJobAsync(projectId, loadingOptions.JobId, loadingOptions, delegate
					{
					}, startPolling: false);
				});
			if (statusResult2 == null || !statusResult2.Ok)
			{
				Logger.LogError("Failed to download ETL verification results: {Error}", statusResult2?.Error?.Message);
				return Result.Failure(statusResult2?.Error ?? ScErrors.Jobs.FetchStatusFailed("Failed to download results"));
			}
			stateData = statusResult2.Data;
		}
		Logger.LogInformation("Status fetched for job {JobId}: Status={Status}, OutputPath={OutputPath}", loadingOptions.JobId, stateData?.Status ?? JobStatus.Pending, loadingOptions.TargetCodeDirectoryPath);
		if (stateData == null)
		{
			return Result.Failure(ScErrors.Jobs.FetchStatusFailed("Failed to fetch job state"));
		}
		WriteEtlStatus(stateData);
		if (stateData.Status == JobStatus.Finished)
		{
			string targetCodeDirectoryPath2 = loadingOptions.TargetCodeDirectoryPath;
			if (Directory.Exists(targetCodeDirectoryPath2))
			{
				string[] files = Directory.GetFiles(targetCodeDirectoryPath2, "*", SearchOption.AllDirectories);
				long bytes = files.Sum((string f) => new FileInfo(f).Length);
				AnsiConsole.WriteLine();
				AnsiConsole.MarkupLine($"[green]Downloaded {files.Length} file(s) ({FormatFileSize(bytes)})[/]");
				AnsiConsole.WriteLine();
				string[] keyFiles = new string[5] { "diff_report_all.html", "stats.json", "exceptions.json", "combined.log", "run.log" };
				List<string> list = files.Where((string f) => keyFiles.Any((string kf) => Path.GetFileName(f).Equals(kf, StringComparison.OrdinalIgnoreCase))).ToList();
				if (list.Count > 0)
				{
					AnsiConsole.MarkupLine("[bold]Key files:[/]");
					foreach (string item in list)
					{
						FileInfo fileInfo = new FileInfo(item);
						AnsiConsole.MarkupLine($"  • [cyan]{Path.GetFileName(item)}[/] ({FormatFileSize(fileInfo.Length)})");
					}
				}
			}
			else
			{
				AnsiConsole.MarkupLine("[yellow]No files downloaded[/]");
			}
			DateTime utcNow = DateTime.UtcNow;
			await storageHelper.UpdateJobStatusAsync(base.ProjectRoot, projectId, loadingOptions.JobId, JobStatus.Finished, utcNow);
		}
		return Result.Success();
	}

	private async Task<AiVerificationStateData> WatchJobWithProgressAsync(string projectId, AiVerificationLoadingOptions loadingOptions)
	{
		AiVerificationStateData currentState = null;
		await AnsiConsole.Progress().Columns(new TaskDescriptionColumn(), new ProgressBarColumn(), new PercentageColumn(), new SpinnerColumn()).StartAsync(async delegate(ProgressContext ctx)
		{
			ProgressTask task = ctx.AddTask("[blue]Watching job " + loadingOptions.JobId + "...[/]");
			Result<AiVerificationStateData> result = await orchestrator.WatchJobAsync(projectId, loadingOptions.JobId, loadingOptions, delegate(JobState<AiVerificationStateData> state)
			{
				if (state.Data != null)
				{
					int num = state.Data.CodeUnitResults?.Count ?? 0;
					task.Value = num;
					task.Description = $"[blue]Processing ETL verification ({num} files processed)...[/]";
					currentState = state.Data;
				}
			});
			if (result.Ok)
			{
				currentState = result.Data;
				task.Value = 100.0;
				task.StopTask();
			}
		});
		return currentState ?? throw new InvalidOperationException("Failed to watch job");
	}

	private void WriteEtlStatus(AiVerificationStateData stateData)
	{
		string value = stateData.Status switch
		{
			JobStatus.Finished => "green", 
			JobStatus.Failed => "red", 
			JobStatus.Cancelled => "yellow", 
			JobStatus.InProgress => "blue", 
			_ => "white", 
		};
		Table table = new Table().Border(TableBorder.Rounded).AddColumn(new TableColumn("[bold]Property[/]").Width(20)).AddColumn(new TableColumn("[bold]Value[/]"));
		table.AddRow("Job ID", stateData.Id ?? "N/A");
		table.AddRow("Status", $"[{value}]{stateData.Status}[/]");
		table.AddRow("Last Updated", stateData.Timestamp.ToString("yyyy-MM-dd HH:mm:ss"));
		if (stateData.HasFinished && stateData.StartTime.HasValue)
		{
			TimeSpan duration = stateData.Timestamp - stateData.StartTime.Value;
			table.AddRow("Duration", FormatDuration(duration));
		}
		AnsiConsole.Write(table);
		AnsiConsole.WriteLine();
	}

	private static string FormatDuration(TimeSpan duration)
	{
		if (!(duration.TotalHours >= 1.0))
		{
			return $"{duration.Minutes}:{duration.Seconds:D2}";
		}
		return $"{(int)duration.TotalHours}:{duration.Minutes:D2}:{duration.Seconds:D2}";
	}

	private static string FormatFileSize(long bytes)
	{
		string[] array = new string[5] { "B", "KB", "MB", "GB", "TB" };
		double num = bytes;
		int num2 = 0;
		while (num >= 1024.0 && num2 < array.Length - 1)
		{
			num2++;
			num /= 1024.0;
		}
		return $"{num:0.##} {array[num2]}";
	}
}
