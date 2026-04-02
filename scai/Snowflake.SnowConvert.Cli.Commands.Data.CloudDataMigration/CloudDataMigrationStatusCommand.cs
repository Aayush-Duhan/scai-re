using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Cli.Console.Writers;
using Snowflake.SnowConvert.Cli.Services.Connection;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.DataMigration.Cloud;
using Snowflake.SnowConvert.Jobs.Orchestrators.DataMigration.Cloud.Models;
using Snowflake.SnowConvert.Results;
using Spectre.Console;
using Spectre.Console.Cli;
using Spectre.Console.Rendering;

namespace Snowflake.SnowConvert.Cli.Commands.Data.CloudDataMigration;

public class CloudDataMigrationStatusCommand : SimpleCommandBase<CloudDataMigrationStatusSettings>
{
	private readonly CloudDataMigrationOrchestrator orchestrator;

	private readonly IConnectionResolver connectionResolver;

	private readonly IResultWriter<CloudDataMigrationOptions, CloudDataMigrationState> writer;

	protected override string CommandName => "CloudDataMigrationStatus";

	public CloudDataMigrationStatusCommand(CommandDependencies commandDependencies, CloudDataMigrationOrchestrator orchestrator, IResultWriter<CloudDataMigrationOptions, CloudDataMigrationState> writer, IConnectionResolver connectionResolver)
		: base(commandDependencies)
	{
		this.orchestrator = orchestrator;
		this.writer = writer;
		this.connectionResolver = connectionResolver;
	}

	protected override async Task<Result> ExecuteCommandAsync(CommandContext context, CloudDataMigrationStatusSettings settings, CancellationToken cancellationToken)
	{
		Result<string> result = await connectionResolver.ResolveConnectionIdAsync(settings.ConnectionName, DbType.Snowflake);
		if (!result.Ok)
		{
			return Result.Failure(result.Error);
		}
		string data = result.Data;
		string projectId = base.ProjectMetadata.ProjectId;
		string workflowName = settings.WorkflowName;
		if (string.IsNullOrEmpty(workflowName))
		{
			return Result.Failure("DMG0005", ("workflowName", "No workflow name was provided"));
		}
		CloudDataMigrationLoadingOptions loadingOptions = new CloudDataMigrationLoadingOptions
		{
			CredentialsId = data,
			WorkflowName = workflowName
		};
		if (writer is CloudDataMigrationWriter cloudDataMigrationWriter)
		{
			cloudDataMigrationWriter.WriteStatusHeader(workflowName);
		}
		Result<CloudDataMigrationState> result2 = ((!settings.Watch) ? (await FetchStatusOnceAsync(projectId, loadingOptions)) : (await WatchWorkflowWithProgressAsync(projectId, loadingOptions)));
		if (!result2.TryRead(out CloudDataMigrationState data2, out Error error))
		{
			return Result.Failure(error);
		}
		if (writer is CloudDataMigrationWriter cloudDataMigrationWriter2)
		{
			cloudDataMigrationWriter2.WriteStatus(data2);
		}
		else
		{
			writer.WriteProgressStatus("Data Migration job finished.");
		}
		return Result.Success();
	}

	private async Task<Result<CloudDataMigrationState>> FetchStatusOnceAsync(string projectId, CloudDataMigrationLoadingOptions loadingOptions)
	{
		return await orchestrator.WatchJobAsync(projectId, loadingOptions.WorkflowName, loadingOptions, delegate
		{
		}, startPolling: false);
	}

	private async Task<Result<CloudDataMigrationState>> WatchWorkflowWithProgressAsync(string projectId, CloudDataMigrationLoadingOptions loadingOptions)
	{
		TaskCompletionSource<Result<CloudDataMigrationState>> completionSource = new TaskCompletionSource<Result<CloudDataMigrationState>>();
		CloudDataMigrationState latestState = null;
		if (writer is CloudDataMigrationWriter cloudDataMigrationWriter)
		{
			await cloudDataMigrationWriter.WriteLiveUpdates(async delegate(LiveDisplayContext ctx)
			{
				Result<CloudDataMigrationState> result = await orchestrator.WatchJobAsync(projectId, loadingOptions.WorkflowName, loadingOptions, delegate(JobState<CloudDataMigrationState> jobState)
				{
					CloudDataMigrationState data = jobState.Data;
					latestState = data;
					if (data.TotalTables > 0)
					{
						IRenderable target = CloudDataMigrationWriter.BuildPartitionProgressDisplay(data);
						ctx.UpdateTarget(target);
					}
					if (jobState.Status.IsTerminal())
					{
						completionSource.TrySetResult(Result<CloudDataMigrationState>.Success(data));
					}
				});
				if (!result.Ok)
				{
					Logger.LogError("Failed to watch workflow: {Error}", result.Error?.Message);
					Result<CloudDataMigrationState> result2 = Result<CloudDataMigrationState>.Failure("DMG0005", ("workflowName", loadingOptions.WorkflowName ?? "unknown"));
					completionSource.TrySetResult(result2);
				}
				else
				{
					if (!(latestState?.IsFinished ?? false))
					{
						await completionSource.Task;
					}
					else
					{
						completionSource.TrySetResult(Result<CloudDataMigrationState>.Success(latestState));
					}
					orchestrator.StopPollingStateChanges(projectId, loadingOptions.WorkflowName);
				}
			});
		}
		return await completionSource.Task;
	}
}
