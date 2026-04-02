using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Cli.Console.Writers;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Storage;
using Snowflake.SnowConvert.Results;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.AiVerification;

public class AiVerificationCancelCommand : SimpleCommandBase<AiVerificationCancelSettings>
{
	private readonly IAiVerificationOrchestrator orchestrator;

	private readonly AiVerificationWriter writer;

	private readonly AiVerificationJobStorageHelper storageHelper;

	protected override string CommandName => "AiVerificationCancel";

	public AiVerificationCancelCommand(CommandDependencies dependencies, IAiVerificationOrchestrator orchestrator, AiVerificationWriter writer, AiVerificationJobStorageHelper storageHelper)
		: base(dependencies)
	{
		this.orchestrator = orchestrator;
		this.writer = writer;
		this.storageHelper = storageHelper;
	}

	protected override object GetTelemetryPayloadForStartedEvent(AiVerificationCancelSettings settings)
	{
		return new
		{
			HasJobId = !string.IsNullOrEmpty(settings.JobId)
		};
	}

	protected override async Task<Result> ExecuteCommandAsync(CommandContext context, AiVerificationCancelSettings settings, CancellationToken cancellationToken)
	{
		string resolvedCredentialsId = base.ResolvedSnowflakeConnectionId;
		string projectId = base.ProjectMetadata.ProjectId;
		string jobId;
		string credentialsId;
		if (!string.IsNullOrEmpty(settings.JobId))
		{
			jobId = settings.JobId;
			Result<AiVerificationLoadingOptions> result = await storageHelper.GetLastJobAsync(base.ProjectRoot, projectId);
			credentialsId = ((base.UseExplicitSnowflakeConnection || result.Data?.CredentialsId == null) ? resolvedCredentialsId : result.Data.CredentialsId);
		}
		else
		{
			Result<AiVerificationLoadingOptions> result2 = await storageHelper.GetLastJobAsync(base.ProjectRoot, projectId);
			if (!result2.Ok || result2.Data == null)
			{
				return Result.Failure(ScErrors.Jobs.JobNotFound("No job ID provided and no previous jobs found in storage."));
			}
			jobId = result2.Data.JobId;
			credentialsId = ((base.UseExplicitSnowflakeConnection || result2.Data.CredentialsId == null) ? resolvedCredentialsId : result2.Data.CredentialsId);
		}
		writer.WriteCancelHeader(jobId);
		Result cancelResult = Result.Success();
		await Console.Status().Spinner(Spinner.Known.Default).SpinnerStyle(Style.Parse("yellow"))
			.StartAsync("Cancelling AI code conversion job...", async delegate
			{
				cancelResult = await orchestrator.CancelAiVerificationJobAsync(projectId, jobId, credentialsId);
			});
		if (!cancelResult.Ok)
		{
			writer.WriteCancelFailed(jobId, cancelResult.Error?.Message ?? "Unknown error");
			return cancelResult;
		}
		Result result3 = await storageHelper.UpdateJobStatusAsync(base.ProjectRoot, projectId, jobId, JobStatus.Cancelled, DateTime.UtcNow);
		if (!result3.Ok)
		{
			Logger.LogWarning("Failed to update job status in storage: {Error}", result3.Error?.Message);
		}
		writer.WriteCancelSuccess(jobId);
		return Result.Success();
	}
}
