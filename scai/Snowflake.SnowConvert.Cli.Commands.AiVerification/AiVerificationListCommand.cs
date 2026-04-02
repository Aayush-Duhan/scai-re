using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Cli.Console.Writers;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Storage.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Storage;
using Snowflake.SnowConvert.Results;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.AiVerification;

public class AiVerificationListCommand : SimpleCommandBase<AiVerificationListSettings>
{
	private readonly AiVerificationWriter writer;

	private readonly AiVerificationJobStorageHelper storageHelper;

	private readonly IAiVerificationOrchestrator orchestrator;

	protected override string CommandName => "AiVerificationList";

	public AiVerificationListCommand(CommandDependencies dependencies, AiVerificationWriter writer, AiVerificationJobStorageHelper storageHelper, IAiVerificationOrchestrator orchestrator)
		: base(dependencies)
	{
		this.writer = writer;
		this.storageHelper = storageHelper;
		this.orchestrator = orchestrator;
	}

	protected override object GetTelemetryPayloadForStartedEvent(AiVerificationListSettings settings)
	{
		return new { settings.Limit, settings.ShowAll };
	}

	protected override async Task<Result> ExecuteCommandAsync(CommandContext context, AiVerificationListSettings settings, CancellationToken cancellationToken)
	{
		string projectId = base.ProjectMetadata.ProjectId;
		await TrySyncLastJobStatusAsync(projectId);
		if (!(await storageHelper.GetJobRecordsAsync(base.ProjectRoot, projectId, "DDL_VERIFICATION")).TryRead(out List<JobRecord<AiVerificationStoredJobOptions>> data, out Error error))
		{
			return Result.Failure(error);
		}
		int count = (settings.ShowAll ? data.Count : Math.Min(settings.Limit, data.Count));
		List<JobRecord<AiVerificationStoredJobOptions>> list = data.Take(count).ToList();
		writer.WriteJobList(list, data.Count, list.Count);
		return Result.Success();
	}

	private async Task TrySyncLastJobStatusAsync(string projectId)
	{
		try
		{
			Result<JobRecord<AiVerificationStoredJobOptions>> result = await storageHelper.GetLastJobRecordAsync(base.ProjectRoot, projectId);
			if (!result.Ok || result.Data == null || result.Data.Status.IsTerminal())
			{
				return;
			}
			JobRecord<AiVerificationStoredJobOptions> lastJobRecord = result.Data;
			AiVerificationLoadingOptions loadingOptions = lastJobRecord.Options.ToLoadingOptions(base.ProjectRoot, projectId, lastJobRecord.JobId);
			if (base.UseExplicitSnowflakeConnection)
			{
				loadingOptions.CredentialsId = base.ResolvedSnowflakeConnectionId;
			}
			AiVerificationStateData stateData = null;
			await Console.Status().Spinner(Spinner.Known.Default).SpinnerStyle(Style.Parse("blue"))
				.StartAsync("Checking Snowflake for updates on job " + lastJobRecord.JobId + "...", async delegate
				{
					Result<AiVerificationStateData> result2 = await orchestrator.WatchJobAsync(projectId, lastJobRecord.JobId, loadingOptions, delegate
					{
					}, startPolling: false);
					if (result2.Ok)
					{
						stateData = result2.Data;
					}
					else
					{
						Logger.LogDebug("Sync failed for job {JobId}: {Error}", lastJobRecord.JobId, result2.Error?.Message);
					}
				});
			if (stateData != null && stateData.Status != lastJobRecord.Status)
			{
				Logger.LogInformation("Job {JobId} status updated: {OldStatus} -> {NewStatus}", lastJobRecord.JobId, lastJobRecord.Status, stateData.Status);
				await storageHelper.UpdateJobStatusAsync(base.ProjectRoot, projectId, lastJobRecord.JobId, stateData.Status, stateData.HasFinished ? new DateTime?(DateTime.UtcNow) : ((DateTime?)null));
			}
		}
		catch (Exception exception)
		{
			Logger.LogDebug(exception, "Failed to sync last job status during list operation");
		}
	}
}
