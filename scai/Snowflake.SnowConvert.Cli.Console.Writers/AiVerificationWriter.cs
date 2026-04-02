using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Snowflake.SnowConvert.Cli.Console.Formatting;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Storage.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Storage;
using Spectre.Console;

namespace Snowflake.SnowConvert.Cli.Console.Writers;

public class AiVerificationWriter : IResultWriter<AiVerificationStartingOptions, AiVerificationStateData>, IDisclaimerWriter
{
	private readonly IAnsiConsole console;

	private DateTime? startTime;

	public string JobTitle => "AI code conversion";

	public bool SupportsProgressBar => true;

	public AiVerificationWriter(IAnsiConsole console)
	{
		this.console = console;
	}

	public bool ShowDisclaimersAndPrompt(bool acceptedViaFlag)
	{
		WriteDisclaimerPanel();
		if (acceptedViaFlag)
		{
			console.MarkupLine(ConsoleFormatters.Dim("Disclaimers accepted via --accept-disclaimers flag."));
			console.Spacing();
			return true;
		}
		if (!console.Profile.Capabilities.Interactive)
		{
			console.ErrorPanel("AI code conversion requires explicit disclaimer acceptance.\n\nUse --accept-disclaimers (-y) flag in non-interactive mode.", "Confirmation Required");
			return false;
		}
		console.MarkupLine(ConsoleFormatters.Dim("Tip: Use --accept-disclaimers or -y to skip this prompt next time."));
		bool result = console.Confirm("[bold]Do you acknowledge and accept these disclaimers to proceed?[/]", defaultValue: false);
		console.Spacing();
		return result;
	}

	private void WriteDisclaimerPanel()
	{
		console.MarkupLine("⚠ " + ConsoleFormatters.BoldColored("AI code conversion - Important Disclaimers", AnsiColor.Yellow));
		Table table = ConsoleFormatters.CreateTable().AddColumn(new TableColumn("[bold]Acknowledgment[/]").Width(50)).AddColumn(new TableColumn("[bold]Details[/]"));
		table.AddRow(ConsoleFormatters.Highlight("1.") + " I will connect to a " + ConsoleFormatters.Bold("testing") + " Snowflake account", ConsoleFormatters.Dim("Avoid production accounts. Objects will be created during AI code conversion."));
		table.AddRow(ConsoleFormatters.Highlight("2.") + " The PUBLIC role has " + ConsoleFormatters.Bold("no sensitive privileges"), ConsoleFormatters.Dim("Ensure no access to production data or operations like CREATE USER."));
		table.AddRow(ConsoleFormatters.Highlight("3.") + " I will " + ConsoleFormatters.Bold("review AI-generated code") + " before deploying", ConsoleFormatters.Dim("AI-generated code may contain errors and requires human review."));
		table.AddRow(ConsoleFormatters.Highlight("4.") + " AI processing " + ConsoleFormatters.Bold("consumes Snowflake credits"), ConsoleFormatters.Dim("Subject to Snowflake AI terms: docs.snowflake.com/cortex"));
		console.Write(table);
		console.Spacing();
	}

	public void WriteOptions(AiVerificationStartingOptions options)
	{
		startTime = DateTime.Now;
		console.Header("Snowflake SnowConvert CLI - " + JobTitle);
		Table table = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Configuration")).Width(20)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Value")));
		table.AddRow(ConsoleFormatters.Highlight("Source Dialect"), options.SourceDialect ?? "Unknown");
		table.AddRow(ConsoleFormatters.Highlight("Target Platform"), "Snowflake");
		table.AddRow(ConsoleFormatters.Highlight("Code Units"), options.SelectedObjects.Count.ToString());
		if (!string.IsNullOrEmpty(options.SpecFilePath))
		{
			table.AddRow(ConsoleFormatters.Highlight("Instructions File"), ConsoleFormatters.FormatPath(options.SpecFilePath));
		}
		console.Write(table);
		console.Spacing();
		string pathInfo = ConsoleFormatters.GetPathInfo(options.SourceCodeDirectoryPath);
		string pathInfo2 = ConsoleFormatters.GetPathInfo(options.ConvertedCodeDirectoryPath);
		string pathInfo3 = ConsoleFormatters.GetPathInfo(options.TargetCodeDirectoryPath);
		Table table2 = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Path")).Width(20)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Location")).Width(60))
			.AddColumn(new TableColumn(ConsoleFormatters.Bold("Details")));
		table2.AddRow(ConsoleFormatters.Highlight("Source Path"), ConsoleFormatters.FormatPath(options.SourceCodeDirectoryPath), pathInfo);
		table2.AddRow(ConsoleFormatters.Highlight("Converted Path"), ConsoleFormatters.FormatPath(options.ConvertedCodeDirectoryPath), pathInfo2);
		table2.AddRow(ConsoleFormatters.Highlight("Output Path"), ConsoleFormatters.FormatPath(options.TargetCodeDirectoryPath), pathInfo3);
		console.Write(table2);
		console.Spacing();
		Table table3 = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Pre-AI-Conversion Checks")).Width(40)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Status")));
		table3.AddRow("Source path validation", ConsoleFormatters.SuccessColor("Passed"));
		table3.AddRow("Converted code validation", ConsoleFormatters.SuccessColor("Passed"));
		table3.AddRow("Snowflake connection", ConsoleFormatters.SuccessColor("Passed"));
		if (!string.IsNullOrEmpty(options.SpecFilePath))
		{
			table3.AddRow("Instructions file validation", ConsoleFormatters.SuccessColor("Passed"));
		}
		console.Write(table3);
		console.Spacing();
		console.Separator();
		console.Status("Starting AI code conversion process...");
		console.Spacing();
	}

	public void WriteResults(AiVerificationStateData result)
	{
		console.Spacing();
		WriteStatus(result);
	}

	public void WriteStatusHeader(AiVerificationLoadingOptions options)
	{
		console.Header("Snowflake SnowConvert CLI - " + JobTitle + " Status");
		string pathInfo = ConsoleFormatters.GetPathInfo(options.SourceCodeDirectoryPath);
		string pathInfo2 = ConsoleFormatters.GetPathInfo(options.ConvertedCodeDirectoryPath);
		string pathInfo3 = ConsoleFormatters.GetPathInfo(options.TargetCodeDirectoryPath);
		Table table = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Path")).Width(20)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Location")).Width(60))
			.AddColumn(new TableColumn(ConsoleFormatters.Bold("Details")));
		table.AddRow(ConsoleFormatters.Highlight("Source Path"), ConsoleFormatters.FormatPath(options.SourceCodeDirectoryPath), pathInfo);
		table.AddRow(ConsoleFormatters.Highlight("Converted Path"), ConsoleFormatters.FormatPath(options.ConvertedCodeDirectoryPath), pathInfo2);
		table.AddRow(ConsoleFormatters.Highlight("Output Path"), ConsoleFormatters.FormatPath(options.TargetCodeDirectoryPath), pathInfo3);
		console.Write(table);
		console.Spacing();
		console.Separator();
		console.Spacing();
	}

	public void WriteInitialJobInfo(AiVerificationStateData stateData)
	{
		AnsiColor statusColor = GetStatusColor(stateData.Status);
		Table table = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Property")).Width(20)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Value")));
		table.AddRow(ConsoleFormatters.Highlight("Job ID"), stateData.Id ?? "N/A");
		table.AddRow(ConsoleFormatters.Highlight("Status"), ConsoleFormatters.Highlight(stateData.Status.ToString(), statusColor));
		table.AddRow(ConsoleFormatters.Highlight("Testing Mode"), FormatModeDisplay(stateData.Mode));
		console.Write(table);
		console.Spacing();
		console.MarkupLine(ConsoleFormatters.Highlight("Watching job progress...", AnsiColor.Grey));
		console.Spacing();
	}

	public void WriteStatus(AiVerificationStateData stateData)
	{
		int valueOrDefault = stateData.TotalCodeUnits.GetValueOrDefault();
		int verifiedCodeUnits = stateData.VerifiedCodeUnits;
		AnsiColor statusColor = GetStatusColor(stateData.Status);
		Table table = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Property")).Width(20)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Value")));
		table.AddRow(ConsoleFormatters.Highlight("Job ID"), stateData.Id ?? "N/A");
		table.AddRow(ConsoleFormatters.Highlight("Status"), ConsoleFormatters.Highlight(stateData.Status.ToString(), statusColor));
		table.AddRow(ConsoleFormatters.Highlight("Progress"), $"{stateData.ProcessedCodeUnits}/{valueOrDefault} code units processed, {verifiedCodeUnits} verified");
		table.AddRow(ConsoleFormatters.Highlight("Testing Mode"), FormatModeDisplay(stateData.Mode));
		table.AddRow(ConsoleFormatters.Highlight("Last Updated"), stateData.Timestamp.ToString("yyyy-MM-dd HH:mm:ss"));
		if (stateData.HasFinished && stateData.StartTime.HasValue)
		{
			TimeSpan elapsed = stateData.Timestamp - stateData.StartTime.Value;
			table.AddRow(ConsoleFormatters.Highlight("Duration"), ConsoleFormatters.FormatElapsedTime(elapsed));
		}
		if (stateData.HasFinished && !string.IsNullOrEmpty(stateData.ExitCode))
		{
			string exitCodeDescription = GetExitCodeDescription(stateData.ExitCode);
			table.AddRow(ConsoleFormatters.Highlight("Exit Code"), stateData.ExitCode + " - " + exitCodeDescription);
		}
		console.Write(table);
		console.Spacing();
		if (stateData.LastError != null)
		{
			console.MarkupLine(ConsoleFormatters.Highlight("Error Details:", AnsiColor.Red) ?? "");
			console.MarkupLine("  " + Markup.Escape(stateData.LastError.GenerateMessageForLog()));
			console.Spacing();
		}
		if (stateData.Status == JobStatus.Failed && stateData.LastError == null)
		{
			console.MarkupLine(ConsoleFormatters.Highlight("Note:", AnsiColor.Yellow) + " No detailed error information available.");
			console.MarkupLine(ConsoleFormatters.Highlight("The job failed before writing progress data. Check Snowflake logs for details.", AnsiColor.Grey));
			console.Spacing();
		}
		if (stateData.HasFinished && stateData.CodeUnitResults.Count > 0)
		{
			int num = stateData.CodeUnitResults.Count((AiVerificationCodeUnitStatus r) => !string.IsNullOrEmpty(r.FixedCodePath));
			int num2 = stateData.CodeUnitResults.Count((AiVerificationCodeUnitStatus r) => r.Tests.Any((AiVerificationRegressionTestResult t) => t.Outcome != "PENDING"));
			Table table2 = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Results Summary")).Width(30)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Count")));
			table2.AddRow("Total Code Units", stateData.CodeUnitResults.Count.ToString());
			table2.AddRow("With AI Fixes", ConsoleFormatters.Highlight(num.ToString(), (num > 0) ? AnsiColor.Green : AnsiColor.Grey));
			table2.AddRow("With Tests", num2.ToString());
			console.Write(table2);
			console.Spacing();
		}
		else if (stateData.HasFinished)
		{
			console.MarkupLine(ConsoleFormatters.Highlight("Results:", AnsiColor.Yellow) + " No code unit results downloaded");
			console.Spacing();
		}
		if (stateData.HasFinished)
		{
			if (stateData.Status == JobStatus.Finished)
			{
				console.Success("AI code conversion completed successfully!");
				WriteNextSteps(stateData);
			}
			else if (stateData.Status == JobStatus.Failed)
			{
				console.MarkupLine(ConsoleFormatters.Highlight("AI code conversion failed.", AnsiColor.Red));
			}
			else if (stateData.Status == JobStatus.Cancelled)
			{
				console.MarkupLine(ConsoleFormatters.Highlight("AI code conversion was cancelled.", AnsiColor.Yellow));
			}
		}
		else
		{
			console.MarkupLine(ConsoleFormatters.Highlight("Job is still running on Snowflake.", AnsiColor.Grey));
		}
	}

	private void WriteNextSteps(AiVerificationStateData stateData)
	{
		console.Spacing();
		console.MarkupLine(ConsoleFormatters.Bold("Next Steps:"));
		console.MarkupLine("  • Review verification results in the output directory:");
		console.MarkupLine(ConsoleFormatters.Highlight("    " + (stateData.TargetCodeDirectoryPath ?? "ai-converted/"), AnsiColor.Aqua));
		console.MarkupLine("  • Move verification results to converted code");
		console.MarkupLine("  • Deploy the converted code using 'scai code deploy'");
		console.Spacing();
	}

	private static AnsiColor GetStatusColor(JobStatus status)
	{
		return status switch
		{
			JobStatus.Finished => AnsiColor.Green, 
			JobStatus.Failed => AnsiColor.Red, 
			JobStatus.Cancelled => AnsiColor.Yellow, 
			JobStatus.InProgress => AnsiColor.Blue, 
			_ => AnsiColor.Grey, 
		};
	}

	private static string GetExitCodeDescription(string exitCode)
	{
		return exitCode switch
		{
			"AIV0" => "Job completed successfully", 
			"AIV1" => "Unhandled error occurred", 
			"AIV10" => "No progress was reported by the job", 
			"AIV11" => "Job timed out waiting for progress updates", 
			"AIV12" => "SPCS environment is not healthy", 
			"AIV13" => "Polling failures exceeded maximum allowed", 
			"UNKNOWN" => "Unknown exit code", 
			"" => "Not yet available", 
			_ => "Unknown", 
		};
	}

	public string WriteProgressStatus(string? currentAction)
	{
		TimeSpan elapsed = (startTime.HasValue ? (DateTime.Now - startTime.Value) : TimeSpan.Zero);
		string text = (string.IsNullOrEmpty(currentAction) ? "Verifying Code Units" : ConsoleFormatters.TruncateText(currentAction, 45));
		return $"{ConsoleFormatters.Highlight(text.PadRight(50), AnsiColor.Green)} {ConsoleFormatters.Dim("|")} {ConsoleFormatters.Highlight(ConsoleFormatters.FormatElapsedTime(elapsed), AnsiColor.Yellow)}";
	}

	public void WriteCancelHeader(string jobId)
	{
		console.Header("Snowflake SnowConvert CLI - " + JobTitle + " Cancel");
		Table table = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Property")).Width(20)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Value")));
		table.AddRow(ConsoleFormatters.Highlight("Job ID"), jobId);
		console.Write(table);
		console.Spacing();
		console.Separator();
		console.Spacing();
	}

	public void WriteCancelSuccess(string jobId)
	{
		console.Spacing();
		console.MarkupLine(ConsoleFormatters.Highlight("Successfully cancelled AI code conversion job: " + jobId, AnsiColor.Green));
		console.Spacing();
		console.MarkupLine(ConsoleFormatters.Bold("Next Steps:"));
		console.MarkupLine("  • Start a new AI code conversion job: " + ConsoleFormatters.Highlight("scai ai-convert start", AnsiColor.Grey));
		console.MarkupLine("  • Check job status: " + ConsoleFormatters.Highlight("scai ai-convert status " + jobId, AnsiColor.Grey));
		console.Spacing();
	}

	public void WriteCancelFailed(string jobId, string errorMessage)
	{
		console.Spacing();
		console.MarkupLine(ConsoleFormatters.Highlight("Failed to cancel AI code conversion job: " + jobId, AnsiColor.Red));
		console.MarkupLine("  " + ConsoleFormatters.Highlight("Error:", AnsiColor.Red) + " " + Markup.Escape(errorMessage));
		console.Spacing();
	}

	public void WriteJobList(List<JobRecord<AiVerificationStoredJobOptions>> jobs, int totalCount, int displayedCount)
	{
		console.Header("Snowflake SnowConvert CLI - " + JobTitle + " Jobs");
		if (jobs.Count == 0)
		{
			console.MarkupLine(ConsoleFormatters.Highlight("No AI code conversion jobs found for this project.", AnsiColor.Yellow));
			console.Spacing();
			console.MarkupLine(ConsoleFormatters.Bold("Get started:"));
			console.MarkupLine("  • Start a new AI code conversion job: " + ConsoleFormatters.Highlight("scai ai-convert start", AnsiColor.Grey));
			console.Spacing();
			return;
		}
		Table table = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Job ID")).Width(30)).AddColumn(AlignableExtensions.Centered(new TableColumn(ConsoleFormatters.Bold("Status")).Width(12)))
			.AddColumn(new TableColumn(ConsoleFormatters.Bold("Started")).Width(20))
			.AddColumn(AlignableExtensions.Centered(new TableColumn(ConsoleFormatters.Bold("Duration")).Width(12)))
			.AddColumn(AlignableExtensions.Centered(new TableColumn(ConsoleFormatters.Bold("Objects")).Width(8)));
		foreach (JobRecord<AiVerificationStoredJobOptions> job in jobs)
		{
			AnsiColor statusColor = GetStatusColor(job.Status);
			string text = job.StartTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
			TimeSpan? timeSpan = (job.EndTime.HasValue ? new TimeSpan?(job.EndTime.Value - job.StartTime) : ((TimeSpan?)null));
			string text2 = (timeSpan.HasValue ? ConsoleFormatters.FormatElapsedTime(timeSpan.Value) : "-");
			string text3 = job.Options?.Objects?.Count.ToString() ?? "-";
			table.AddRow(job.JobId, ConsoleFormatters.Highlight(job.Status.ToString(), statusColor), text, text2, text3);
		}
		console.Write(table);
		console.Spacing();
		if (totalCount > displayedCount)
		{
			console.MarkupLine(ConsoleFormatters.Highlight($"Showing {displayedCount} of {totalCount} jobs. Use --all to show all jobs.", AnsiColor.Grey));
			console.Spacing();
		}
		console.MarkupLine(ConsoleFormatters.Bold("Quick actions:"));
		console.MarkupLine("  • View job status: " + ConsoleFormatters.Highlight("scai ai-convert status <JOB_ID>", AnsiColor.Grey));
		console.MarkupLine("  • Cancel a job: " + ConsoleFormatters.Highlight("scai ai-convert cancel <JOB_ID>", AnsiColor.Grey));
		console.Spacing();
		console.DimLine("Tip: Run 'scai ai-convert status <job-id>' to refresh job status from Snowflake.");
		console.Spacing();
	}

	private static string FormatModeDisplay(AiVerificationAgentJobMode mode)
	{
		return mode switch
		{
			AiVerificationAgentJobMode.OneSided => "Default", 
			AiVerificationAgentJobMode.TwoSided => "Source System Verification", 
			_ => mode.ToString(), 
		};
	}

	public void WriteAcceptHeader(string jobId)
	{
		console.Header("Snowflake SnowConvert CLI - " + JobTitle + " Accept");
		Table table = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Property")).Width(20)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Value")));
		table.AddRow(ConsoleFormatters.Highlight("Job ID"), jobId);
		console.Write(table);
		console.Spacing();
		console.Separator();
		console.Spacing();
	}

	public void WriteAcceptInteractiveHeader()
	{
	}

	public void WriteAcceptInteractivePanel(AiVerificationCodeUnitStatus codeUnit, int current, int total)
	{
		Table table = new Table().Border(TableBorder.None).HideHeaders().AddColumn(new TableColumn("Prop").NoWrap())
			.AddColumn(new TableColumn("Val").Padding(2, 0, 0, 0));
		table.AddRow(ConsoleFormatters.Bold("Code Unit:"), codeUnit.Id.EscapeMarkup() + " (" + codeUnit.Type.EscapeMarkup() + ")");
		table.AddRow(ConsoleFormatters.Bold("Status:"), ConsoleFormatters.Highlight("SUGGESTED_FIXES_WITH_AI"));
		table.AddRow(string.Empty, string.Empty);
		table.AddRow(ConsoleFormatters.Bold("Files:"), string.Empty);
		table.AddRow("  " + ConsoleFormatters.Dim("Converted:"), ConsoleFormatters.FormatPath(codeUnit.ConvertedCodePath ?? "N/A"));
		table.AddRow("  " + ConsoleFormatters.Dim("Fixed:"), ConsoleFormatters.FormatPath(codeUnit.FixedCodePath ?? "N/A"));
		table.AddRow(string.Empty, string.Empty);
		int num = 0;
		int num2 = 0;
		foreach (AiVerificationRegressionTestResult test in codeUnit.Tests)
		{
			switch (test.RepairedTestComparison?.Outcome ?? test.TargetTestComparison?.Outcome)
			{
			case "PASS":
			case "PASS_PARTIAL":
				num++;
				continue;
			default:
				if (!(test.Outcome == "TEST_REPAIR_FAILURE") && !(test.Outcome == "TEST_GENERATION_FAILURE"))
				{
					continue;
				}
				break;
			case "FAIL":
				break;
			}
			num2++;
		}
		table.AddRow(ConsoleFormatters.Bold("Tests:"), ConsoleFormatters.SuccessColor($"{num} passed") + ", " + ConsoleFormatters.ErrorColor($"{num2} failed"));
		table.AddRow(string.Empty, string.Empty);
		double num3 = (double)current / (double)total;
		int num4 = 20;
		int num5 = (int)(num3 * (double)num4);
		string value = new string('█', num5) + new string('░', num4 - num5);
		string value2 = $"[[{current}/{total}]]";
		table.AddRow(ConsoleFormatters.Bold("Progress:"), $"{value2} {value} {num3:P0}");
		table.AddRow(string.Empty, string.Empty);
		table.AddRow(ConsoleFormatters.Bold("Actions:"), string.Empty);
		table.AddRow(string.Empty, "[[d]] " + ConsoleFormatters.Dim("Diff   - Open diff tool to compare"));
		table.AddRow(string.Empty, "[[v]] " + ConsoleFormatters.Dim("Verify - Mark as reviewed (you applied changes manually)"));
		table.AddRow(string.Empty, "[[a]] " + ConsoleFormatters.Dim("Accept - Replace converted file with entire AI-fixed file"));
		table.AddRow(string.Empty, "[[s]] " + ConsoleFormatters.Dim("Skip   - Decide later"));
		table.AddRow(string.Empty, "[[q]] " + ConsoleFormatters.Dim("Quit   - Exit (accepted files are already saved)"));
		Panel renderable = new Panel(table)
		{
			Header = new PanelHeader(" AI Verification - Review Changes "),
			BorderStyle = new Style(Color.Grey),
			Padding = new Padding(1, 0, 1, 0)
		};
		console.Write(renderable);
	}

	public void WriteAcceptCodeUnitDetails(AiVerificationCodeUnitStatus codeUnit, int current, int total)
	{
		WriteAcceptInteractivePanel(codeUnit, current, total);
	}

	public void WriteAcceptActionResult(AcceptAction action, string? errorMessage = null)
	{
		switch (action)
		{
		case AcceptAction.Accepted:
			console.MarkupLine("  " + ConsoleFormatters.SuccessColor("Accepted") + " - Converted file replaced with entire AI-fixed file");
			break;
		case AcceptAction.Verified:
			console.MarkupLine("  " + ConsoleFormatters.SuccessColor("Verified") + " - Marked as reviewed (you applied changes manually)");
			break;
		case AcceptAction.Skipped:
			console.MarkupLine("  " + ConsoleFormatters.Dim("Skipped"));
			break;
		case AcceptAction.Failed:
			console.MarkupLine("  " + ConsoleFormatters.ErrorColor("Failed:") + " " + errorMessage);
			break;
		}
	}

	public void WriteAcceptInvalidChoice()
	{
		console.MarkupLine("  " + ConsoleFormatters.ErrorColor("Invalid choice. Use: d, v, a, s, or q"));
	}

	public void WriteAcceptSuggestedFixesSummary(List<AiVerificationCodeUnitStatus> suggestedFixes, int maxToShow = 25)
	{
		console.MarkupLine(ConsoleFormatters.Bold("Summary - Code units with AI-suggested fixes:"));
		console.Spacing();
		Table table = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Name")).Width(40)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Type")).Width(15))
			.AddColumn(AlignableExtensions.Centered(new TableColumn(ConsoleFormatters.Bold("Tests")).Width(10)))
			.AddColumn(new TableColumn(ConsoleFormatters.Bold("Fixed File")).Width(30));
		foreach (AiVerificationCodeUnitStatus item in suggestedFixes.Take(maxToShow))
		{
			int num = item.Tests.Count((AiVerificationRegressionTestResult t) => (t.RepairedTestComparison?.Outcome ?? t.TargetTestComparison?.Outcome) == "PASS" || (t.RepairedTestComparison?.Outcome ?? t.TargetTestComparison?.Outcome) == "PASS_PARTIAL");
			int count = item.Tests.Count;
			string text = $"{ConsoleFormatters.SuccessColor(num.ToString())}/{count}";
			string text2 = ((!string.IsNullOrEmpty(item.FixedCodePath)) ? Path.GetFileName(item.FixedCodePath).EscapeMarkup() : ConsoleFormatters.Dim("N/A"));
			table.AddRow(item.Id.EscapeMarkup(), item.Type.EscapeMarkup(), text, text2);
		}
		console.Write(table);
		if (suggestedFixes.Count > maxToShow)
		{
			console.MarkupLine(ConsoleFormatters.Dim($"... and {suggestedFixes.Count - maxToShow} more"));
		}
		console.Spacing();
	}

	public void WriteAcceptStatusBreakdown(AiVerificationStateData stateData)
	{
		List<IGrouping<string, AiVerificationCodeUnitStatus>> list = (from r in stateData.CodeUnitResults
			group r by r.UiStatus into g
			orderby g.Key
			select g).ToList();
		console.MarkupLine(ConsoleFormatters.Bold("Status breakdown:"));
		foreach (IGrouping<string, AiVerificationCodeUnitStatus> item in list)
		{
			string value = item.Key switch
			{
				"SUGGESTED_FIXES_WITH_AI" => ConsoleFormatters.Highlight("Suggested Fixes"), 
				"VERIFIED_BY_AI" => ConsoleFormatters.SuccessColor("Verified"), 
				"WITH_ISSUES" => ConsoleFormatters.WarningColor("With Issues"), 
				"COULD_NOT_BE_PROCESSED" => ConsoleFormatters.ErrorColor("Could Not Process"), 
				"PENDING" => ConsoleFormatters.Dim("Pending"), 
				"IN_PROGRESS" => ConsoleFormatters.Highlight("In Progress", AnsiColor.Blue), 
				_ => ConsoleFormatters.Dim(item.Key), 
			};
			console.MarkupLine($"  {value}: {item.Count()}");
		}
	}

	public void WriteAcceptInteractiveSummary(int accepted, int verified, int skipped)
	{
		console.Spacing();
		console.Write(new Rule("Summary"));
		console.MarkupLine($"  {ConsoleFormatters.SuccessColor("Accepted:")} {accepted}");
		console.MarkupLine($"  {ConsoleFormatters.SuccessColor("Verified:")} {verified}");
		console.MarkupLine($"  {ConsoleFormatters.Dim("Skipped:")} {skipped}");
	}

	public void WriteAcceptBatchResult(int successCount, int failCount)
	{
		if (failCount == 0)
		{
			console.MarkupLine(ConsoleFormatters.SuccessColor($"Successfully accepted {successCount} code unit(s)."));
		}
		else
		{
			console.MarkupLine($"{ConsoleFormatters.WarningColor("Completed:")} {successCount} accepted, {failCount} failed.");
		}
	}

	public void WriteAcceptHints()
	{
		console.Spacing();
		console.MarkupLine(ConsoleFormatters.Dim("This is a summary (default). To apply changes use --interactive, --all, or --selector. Use --help for details."));
	}

	public void WriteAcceptWarning(string message)
	{
		console.MarkupLine(ConsoleFormatters.WarningColor(message));
	}

	public void WriteAcceptFoundFixes(int count)
	{
		console.MarkupLine("Found " + ConsoleFormatters.Highlight(count.ToString()) + " code unit(s) with AI-suggested fixes.");
		console.Spacing();
	}

	public void WriteAcceptBatchStart(int count)
	{
		console.MarkupLine(ConsoleFormatters.Bold("Replacing") + " " + ConsoleFormatters.Highlight(count.ToString()) + " converted file(s) with their AI-fixed versions...");
		console.Spacing();
	}

	public void WriteAcceptOpeningDiff()
	{
		console.MarkupLine("  " + ConsoleFormatters.Highlight("Opening diff tool...", AnsiColor.Blue) + " " + ConsoleFormatters.Dim("(Please close the diff tool to continue)"));
	}

	public void WriteAcceptDiffError(string errorMessage, string convertedPath, string fixedPath)
	{
		console.MarkupLine("  " + ConsoleFormatters.ErrorColor("Failed to open diff tool: " + errorMessage));
		console.MarkupLine("  " + ConsoleFormatters.Dim("You can manually compare:"));
		console.MarkupLine("  " + ConsoleFormatters.Dim("  Converted: " + convertedPath));
		console.MarkupLine("  " + ConsoleFormatters.Dim("  AI Fixed:  " + fixedPath));
	}

	public void WriteAcceptDiffMissingPaths()
	{
		console.MarkupLine("  " + ConsoleFormatters.ErrorColor("Cannot compare: missing file paths"));
	}

	public void WriteAcceptDiffFilesNotFound()
	{
		console.MarkupLine("  " + ConsoleFormatters.ErrorColor("Cannot compare: one or more files not found"));
	}

	public void WriteAcceptDiffFilesIdentical()
	{
		console.MarkupLine("  " + ConsoleFormatters.WarningColor("Files are identical - fix may have already been accepted."));
	}

	public void WriteAcceptQuitting()
	{
		console.MarkupLine(ConsoleFormatters.WarningColor("Quitting interactive mode."));
	}

	public void WriteAcceptCancelled()
	{
		console.MarkupLine(ConsoleFormatters.WarningColor("Cancelled by user."));
	}

	public void WriteAcceptValidationError()
	{
		console.MarkupLine(ConsoleFormatters.WarningColor("You must specify one of: --interactive (-i), --all, or --summary"));
		console.MarkupLine(ConsoleFormatters.Dim("Use --interactive to review each suggestion, --all to accept all, or --summary to preview."));
	}

	public void WriteAcceptJobStatusWarning(JobStatus status)
	{
		console.MarkupLine(ConsoleFormatters.WarningColor("Warning:") + " Job has status " + ConsoleFormatters.Bold(status.ToString()) + ". Accept command works best on finished jobs.");
	}

	public void WriteAcceptJsonSummary(AiVerificationStateData stateData, List<AiVerificationCodeUnitStatus> suggestedFixes)
	{
		System.Console.WriteLine(JsonConvert.SerializeObject(new
		{
			jobId = stateData.Id,
			status = stateData.Status.ToString(),
			summary = new
			{
				totalCodeUnits = stateData.CodeUnitResults.Count,
				suggestedFixesCount = suggestedFixes.Count,
				byStatus = (from r in stateData.CodeUnitResults
					group r by r.UiStatus).ToDictionary((IGrouping<string, AiVerificationCodeUnitStatus> g) => g.Key, (IGrouping<string, AiVerificationCodeUnitStatus> g) => g.Count())
			},
			suggestedFixes = suggestedFixes.Select((AiVerificationCodeUnitStatus fix) => new
			{
				id = fix.Id,
				type = fix.Type,
				convertedPath = fix.ConvertedCodePath,
				fixedPath = fix.FixedCodePath,
				uiStatus = fix.UiStatus
			}).ToList()
		}, Newtonsoft.Json.Formatting.Indented));
	}
}
