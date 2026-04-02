using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Cli.Console.Formatting;
using Snowflake.SnowConvert.Cli.Console.Writers;
using Snowflake.SnowConvert.Cli.Services.AiVerification;
using Snowflake.SnowConvert.Jobs.Infrastructure;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Storage.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Storage;
using Snowflake.SnowConvert.Results;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.AiVerification;

public class AiVerificationAcceptCommand : SimpleCommandBase<AiVerificationAcceptSettings>
{
	private readonly AiVerificationJobStorageHelper storageHelper;

	private readonly AiVerificationWriter writer;

	private readonly IAiVerificationSelectorResolver selectorResolver;

	private readonly IAiVerificationFileService fileService;

	private readonly IGitService gitService;

	protected override string CommandName => "AiVerificationAccept";

	public AiVerificationAcceptCommand(CommandDependencies dependencies, AiVerificationWriter writer, AiVerificationJobStorageHelper storageHelper, IAiVerificationSelectorResolver selectorResolver, IAiVerificationFileService fileService, IGitService gitService)
		: base(dependencies)
	{
		this.writer = writer;
		this.storageHelper = storageHelper;
		this.selectorResolver = selectorResolver;
		this.fileService = fileService;
		this.gitService = gitService;
	}

	protected override object GetTelemetryPayloadForStartedEvent(AiVerificationAcceptSettings settings)
	{
		return new
		{
			HasJobId = !string.IsNullOrEmpty(settings.JobId),
			Mode = (settings.Interactive ? "interactive" : (settings.Summary ? "summary" : "all")),
			HasSelector = !string.IsNullOrEmpty(settings.SelectorPath),
			JsonOutput = settings.Json
		};
	}

	protected override async Task<Result> ExecuteCommandAsync(CommandContext context, AiVerificationAcceptSettings settings, CancellationToken cancellationToken)
	{
		if (!settings.Interactive && !settings.All && !settings.Summary)
		{
			settings.Summary = true;
		}
		string projectId = base.ProjectMetadata.ProjectId;
		var (text, aiVerificationStateData) = await LoadJobDataAsync(settings.JobId, projectId);
		if (text == null || aiVerificationStateData == null)
		{
			return Result.Failure(ScErrors.Jobs.JobNotFound(string.IsNullOrEmpty(settings.JobId) ? "No job ID provided and no previous jobs found in storage." : ("Job " + settings.JobId + " not found in storage.")));
		}
		writer.WriteAcceptHeader(text);
		if (!HasLocalResults(aiVerificationStateData))
		{
			return Result.Failure("AIV0022");
		}
		Logger.LogInformation("Using local state for job {JobId}", aiVerificationStateData.Id);
		if (aiVerificationStateData.Status != JobStatus.Finished)
		{
			writer.WriteAcceptJobStatusWarning(aiVerificationStateData.Status);
		}
		Result<List<AiVerificationCodeUnitStatus>> suggestedFixes = selectorResolver.GetSuggestedFixes(aiVerificationStateData, base.ProjectRoot, settings.SelectorPath);
		if (!suggestedFixes.Ok)
		{
			return Result.Failure(suggestedFixes.Error);
		}
		List<AiVerificationCodeUnitStatus> data = suggestedFixes.Data;
		if (data.Count == 0)
		{
			writer.WriteAcceptWarning("No code units with suggested AI fixes found.");
			writer.WriteAcceptStatusBreakdown(aiVerificationStateData);
			return Result.Success();
		}
		writer.WriteAcceptFoundFixes(data.Count);
		bool summary = settings.Summary;
		bool interactive = settings.Interactive;
		return summary ? ExecuteSummaryMode(aiVerificationStateData, data, settings.Json) : ((!interactive) ? AcceptAll(data) : (await ExecuteInteractiveModeAsync(data, cancellationToken)));
	}

	private async Task<(string? JobId, AiVerificationStateData? LocalState)> LoadJobDataAsync(string? jobId, string projectId)
	{
		Result<JobRecord<AiVerificationStoredJobOptions>> result = ((!string.IsNullOrEmpty(jobId)) ? (await storageHelper.GetJobRecordAsync(base.ProjectRoot, projectId, jobId)) : (await storageHelper.GetLastJobRecordAsync(base.ProjectRoot, projectId)));
		Result<JobRecord<AiVerificationStoredJobOptions>> result2 = result;
		if (!result2.Ok || result2.Data?.Options == null)
		{
			return (JobId: null, LocalState: null);
		}
		JobRecord<AiVerificationStoredJobOptions> data = result2.Data;
		AiVerificationStateData item = data.Options.ToStateData(base.ProjectRoot, data);
		return (JobId: data.JobId, LocalState: item);
	}

	private static bool HasLocalResults(AiVerificationStateData stateData)
	{
		return stateData.CodeUnitResults.Any((AiVerificationCodeUnitStatus r) => r.UiStatus != "PENDING");
	}

	private static InteractiveChoice ParseInteractiveChoice(string input)
	{
		return InteractiveChoiceExtensions.Parse(input);
	}

	private Result ExecuteSummaryMode(AiVerificationStateData stateData, List<AiVerificationCodeUnitStatus> suggestedFixes, bool jsonOutput)
	{
		if (jsonOutput)
		{
			writer.WriteAcceptJsonSummary(stateData, suggestedFixes);
		}
		else
		{
			writer.WriteAcceptSuggestedFixesSummary(suggestedFixes);
			writer.WriteAcceptStatusBreakdown(stateData);
			writer.WriteAcceptHints();
		}
		return Result.Success();
	}

	private async Task<Result> ExecuteInteractiveModeAsync(List<AiVerificationCodeUnitStatus> suggestedFixes, CancellationToken cancellationToken)
	{
		if (!Console.Profile.Capabilities.Interactive)
		{
			Logger.LogError("Interactive mode requested but terminal does not support interactive input");
			return Result.Failure("AIV0023");
		}
		return await RunInteractiveModeAsync(suggestedFixes, cancellationToken);
	}

	private async Task<Result> RunInteractiveModeAsync(List<AiVerificationCodeUnitStatus> suggestedFixes, CancellationToken cancellationToken)
	{
		int acceptedCount = 0;
		int verifiedCount = 0;
		int skippedCount = 0;
		writer.WriteAcceptInteractiveHeader();
		for (int i = 0; i < suggestedFixes.Count; i++)
		{
			if (cancellationToken.IsCancellationRequested)
			{
				writer.WriteAcceptCancelled();
				break;
			}
			AiVerificationCodeUnitStatus codeUnit = suggestedFixes[i];
			writer.WriteAcceptCodeUnitDetails(codeUnit, i + 1, suggestedFixes.Count);
			while (true)
			{
				TextPrompt<string> prompt = new TextPrompt<string>("> " + ConsoleFormatters.Bold("Your choice:")).AllowEmpty();
				string text = Console.Prompt(prompt).ToLowerInvariant();
				switch (string.IsNullOrEmpty(text) ? InteractiveChoice.Invalid : ParseInteractiveChoice(text))
				{
				case InteractiveChoice.Accept:
				{
					Result result = fileService.AcceptFix(codeUnit);
					string errorMessage;
					AcceptAction action;
					if (!result.Ok)
					{
						string text2 = result.Error?.Message;
						errorMessage = text2;
						action = AcceptAction.Failed;
					}
					else
					{
						action = AcceptAction.Accepted;
						errorMessage = null;
					}
					writer.WriteAcceptActionResult(action, errorMessage);
					if (result.Ok)
					{
						acceptedCount++;
					}
					goto end_IL_0098;
				}
				case InteractiveChoice.Verify:
					writer.WriteAcceptActionResult(AcceptAction.Verified);
					verifiedCount++;
					goto end_IL_0098;
				case InteractiveChoice.Diff:
					await HandleDiffAsync(codeUnit);
					break;
				case InteractiveChoice.Skip:
					writer.WriteAcceptActionResult(AcceptAction.Skipped);
					skippedCount++;
					goto end_IL_0098;
				case InteractiveChoice.Quit:
					writer.WriteAcceptQuitting();
					writer.WriteAcceptInteractiveSummary(acceptedCount, verifiedCount, skippedCount);
					return Result.Success();
				default:
					writer.WriteAcceptInvalidChoice();
					break;
				}
				continue;
				end_IL_0098:
				break;
			}
			Console.WriteLine();
		}
		writer.WriteAcceptInteractiveSummary(acceptedCount, verifiedCount, skippedCount);
		return Result.Success();
	}

	private async Task HandleDiffAsync(AiVerificationCodeUnitStatus codeUnit)
	{
		string convertedCodePath = codeUnit.ConvertedCodePath;
		string fixedCodePath = codeUnit.FixedCodePath;
		string fixedPath = fixedCodePath;
		string convertedPath = convertedCodePath;
		if (string.IsNullOrEmpty(convertedPath) || string.IsNullOrEmpty(fixedPath))
		{
			writer.WriteAcceptDiffMissingPaths();
			return;
		}
		if (fileService.FilesAreIdentical(fixedPath, convertedPath))
		{
			writer.WriteAcceptDiffFilesIdentical();
			return;
		}
		writer.WriteAcceptOpeningDiff();
		Result result = await gitService.OpenDiffToolAsync(fixedPath, convertedPath);
		if (!result.Ok)
		{
			writer.WriteAcceptDiffError(result.Error?.Message ?? "Unknown error", convertedPath, fixedPath);
		}
	}

	private Result AcceptAll(List<AiVerificationCodeUnitStatus> suggestedFixes)
	{
		writer.WriteAcceptBatchStart(suggestedFixes.Count);
		List<(AiVerificationCodeUnitStatus, Result)> list = suggestedFixes.Select((AiVerificationCodeUnitStatus codeUnit) => (codeUnit: codeUnit, result: fileService.AcceptFix(codeUnit))).ToList();
		foreach (var (aiVerificationCodeUnitStatus, result) in list.Where<(AiVerificationCodeUnitStatus, Result)>(((AiVerificationCodeUnitStatus codeUnit, Result result) r) => !r.result.Ok))
		{
			Logger.LogWarning("Failed to accept {CodeUnit}: {Error}", aiVerificationCodeUnitStatus.Id, result.Error?.Message);
		}
		int num = list.Count<(AiVerificationCodeUnitStatus, Result)>(((AiVerificationCodeUnitStatus codeUnit, Result result) r) => r.result.Ok);
		writer.WriteAcceptBatchResult(num, list.Count - num);
		return Result.Success();
	}
}
