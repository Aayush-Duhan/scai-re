using System.Collections.Generic;
using System.IO;
using System.Linq;
using Mobilize.Common.Contracts.Controller;
using Snowflake.SnowConvert.Cli.Console.Formatting;
using Snowflake.SnowConvert.Cli.Services.Reports;
using Snowflake.SnowConvert.Jobs.Orchestrators.CodeConversion.Models;
using Snowflake.SnowConvert.Results;
using Spectre.Console;

namespace Snowflake.SnowConvert.Cli.Console.Writers;

public class CodeConversionWriter : JobWriterBase, IResultWriter<CodeConversionOptions, ControllerExecutionResult>
{
	private readonly IAssessmentReportReader assessmentReportReader;

	private const int MaxFileNameLength = 30;

	private const int MaxActionTextLength = 40;

	private const int StatusTextWidth = 45;

	private const int MaxEwiDescriptionLength = 50;

	private int filesProcessedCount;

	private CodeConversionOptions? currentOptions;

	public override string JobTitle => "Code Conversion";

	public CodeConversionWriter(IAnsiConsole console, IAssessmentReportReader assessmentReportReader)
		: base(console)
	{
		this.assessmentReportReader = assessmentReportReader;
	}

	public void WriteOptions(CodeConversionOptions options)
	{
		filesProcessedCount = 0;
		currentOptions = options;
		InitializeJob();
		WriteCodeConversionConfiguration(options);
	}

	public void WriteResults(ControllerExecutionResult result)
	{
		WriteCompletionHeader(result.Errors);
		WriteControllerExecutionStatistics(result);
		WriteEwiSummaryTable();
		WriteControllerExecutionNextSteps(result);
	}

	private static void AddOptionalPathRow(Table table, string label, string? path)
	{
		if (!string.IsNullOrEmpty(path))
		{
			string pathInfo = ConsoleFormatters.GetPathInfo(path);
			table.AddRow(ConsoleFormatters.Highlight(label), ConsoleFormatters.FormatPath(path), pathInfo);
		}
	}

	private static void AddOptionalPathValidation(Table table, string label, string? path)
	{
		if (!string.IsNullOrEmpty(path))
		{
			string text = (Directory.Exists(path) ? ConsoleFormatters.SuccessColor("Passed") : ConsoleFormatters.WarningColor("Not passed - Directory not found"));
			table.AddRow(label, text);
		}
	}

	private void WriteCodeConversionConfiguration(CodeConversionOptions options)
	{
		string pathInfo = ConsoleFormatters.GetPathInfo(options.InputPath);
		string pathInfo2 = ConsoleFormatters.GetPathInfo(options.OutputPath);
		Table table = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Configuration")).Width(20)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Value")));
		table.AddRow(ConsoleFormatters.Highlight("Source Language"), options.SourceLanguage.ToString());
		table.AddRow(ConsoleFormatters.Highlight("Target Platform"), "Snowflake");
		Console.Write(table);
		Console.Spacing();
		Table table2 = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Path")).Width(20)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Location")).Width(60))
			.AddColumn(new TableColumn(ConsoleFormatters.Bold("Details")));
		table2.AddRow(ConsoleFormatters.Highlight("Input Path"), ConsoleFormatters.FormatPath(options.InputPath), pathInfo);
		table2.AddRow(ConsoleFormatters.Highlight("Output Path"), ConsoleFormatters.FormatPath(options.OutputPath), pathInfo2);
		AddOptionalPathRow(table2, "ETL Replatform Path", options.EtlReplatformSourcesPath);
		AddOptionalPathRow(table2, "Power BI Path", options.InputRepointing);
		Console.Write(table2);
		Console.Spacing();
		Table table3 = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Pre-Conversion Checks")).Width(40)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Status")));
		table3.AddRow("Input path validation", ConsoleFormatters.SuccessColor("Passed"));
		table3.AddRow("Output path validation", ConsoleFormatters.SuccessColor("Passed"));
		table3.AddRow("Code conversion engine activation", ConsoleFormatters.SuccessColor("Passed"));
		AddOptionalPathValidation(table3, "ETL Replatform path validation", options.EtlReplatformSourcesPath);
		AddOptionalPathValidation(table3, "Power BI path validation", options.InputRepointing);
		Console.Write(table3);
		Console.Spacing();
		Console.Separator();
		Console.Status("Starting code conversion process...");
		Console.Spacing();
	}

	private void WriteControllerExecutionStatistics(ControllerExecutionResult executionResult)
	{
		Table table = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Metric")).Width(30)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Value")).RightAligned())
			.AddColumn(new TableColumn(ConsoleFormatters.Bold("Details")));
		table.AddRow(ConsoleFormatters.Highlight("Files Processed"), ConsoleFormatters.Bold(executionResult.Files.ToString()), (executionResult.Files > 0) ? ConsoleFormatters.SuccessColor("OK") : ConsoleFormatters.WarningColor("Warning"));
		table.AddRow(ConsoleFormatters.Highlight("Code Units Converted"), ConsoleFormatters.Bold(executionResult.Units.ToString()), ConsoleFormatters.Dim(executionResult.UnitsType));
		string text = ((executionResult.Errors == 0) ? ConsoleFormatters.SuccessColor("No errors") : ((executionResult.Errors < 10) ? ConsoleFormatters.WarningColor("Review needed") : ConsoleFormatters.ErrorColor("High error count")));
		table.AddRow(ConsoleFormatters.Highlight("Conversion Errors"), (executionResult.Errors > 0) ? ConsoleFormatters.BoldColored(executionResult.Errors.ToString(), AnsiColor.Yellow) : ConsoleFormatters.BoldColored("0", AnsiColor.Green), text);
		string text2 = executionResult.ExecutionTime.ToString("hh\\:mm\\:ss");
		table.AddRow(ConsoleFormatters.Highlight("Execution Time"), ConsoleFormatters.Bold(text2), ConsoleFormatters.Dim("Total duration"));
		if (executionResult.Files > 0)
		{
			double value = executionResult.ExecutionTime.TotalSeconds / (double)executionResult.Files;
			table.AddRow(ConsoleFormatters.Highlight("Average Time per File"), ConsoleFormatters.Bold($"{value:F2}s"), ConsoleFormatters.Dim("Processing speed"));
		}
		Console.Write(table);
		Console.Spacing();
	}

	private void WriteEwiSummaryTable()
	{
		if (currentOptions == null || string.IsNullOrEmpty(currentOptions.OutputPath))
		{
			return;
		}
		Result<EwiSummary> ewiSummary = assessmentReportReader.GetEwiSummary(currentOptions.OutputPath);
		if (ewiSummary.Ok && ewiSummary.Data != null && ewiSummary.Data.HasEntries)
		{
			if (currentOptions.ShowDetailedEwis)
			{
				WriteDetailedEwiTables(ewiSummary.Data);
			}
			else
			{
				WriteEwiSummaryStats(ewiSummary.Data);
			}
		}
	}

	private void WriteEwiSummaryStats(EwiSummary summary)
	{
		Table table = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Issue Type")).Width(30)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Unique")).RightAligned())
			.AddColumn(new TableColumn(ConsoleFormatters.Bold("Total")).RightAligned())
			.AddColumn(new TableColumn(ConsoleFormatters.Bold("Status")));
		if (summary.Ewis.Count > 0)
		{
			int num = summary.Ewis.Count((EwiSummaryEntry e) => e.Severity >= EwiSeverity.High);
			string text = ((num > 0) ? ConsoleFormatters.WarningColor($"{num} high/critical") : ConsoleFormatters.SuccessColor("No critical issues"));
			table.AddRow(ConsoleFormatters.Highlight("Conversion Issues (EWIs)"), ConsoleFormatters.Bold(summary.Ewis.Count.ToString()), summary.TotalEwiInstances.ToString(), text);
		}
		if (summary.Fdms.Count > 0)
		{
			table.AddRow(ConsoleFormatters.Highlight("Functional Differences (FDMs)"), ConsoleFormatters.Bold(summary.Fdms.Count.ToString()), summary.TotalFdmInstances.ToString(), ConsoleFormatters.Dim("Review recommended"));
		}
		if (summary.Prfs.Count > 0)
		{
			table.AddRow(ConsoleFormatters.Highlight("Performance Remarks (PRFs)"), ConsoleFormatters.Bold(summary.Prfs.Count.ToString()), summary.TotalPrfInstances.ToString(), ConsoleFormatters.Dim("Optimization suggested"));
		}
		if (summary.Ooss.Count > 0)
		{
			table.AddRow(ConsoleFormatters.Highlight("Out of Scope (OOS)"), ConsoleFormatters.Bold(summary.Ooss.Count.ToString()), summary.TotalOosInstances.ToString(), ConsoleFormatters.Dim("Manual review needed"));
		}
		Console.Write(table);
		Console.MarkupLine(ConsoleFormatters.Dim("Use --show-ewis (-x) for detailed breakdown"));
		Console.Spacing();
	}

	private void WriteDetailedEwiTables(EwiSummary summary)
	{
		if (summary.Ewis.Count > 0)
		{
			WriteEwisTable(summary.Ewis, summary.TotalEwiInstances);
		}
		if (summary.Fdms.Count > 0)
		{
			WriteFdmsTable(summary.Fdms, summary.TotalFdmInstances);
		}
		if (summary.Prfs.Count > 0)
		{
			WritePrfsTable(summary.Prfs, summary.TotalPrfInstances);
		}
		if (summary.Ooss.Count > 0)
		{
			WriteOosTable(summary.Ooss, summary.TotalOosInstances);
		}
	}

	private void WriteEwisTable(IReadOnlyList<EwiSummaryEntry> ewis, int totalInstances)
	{
		Console.MarkupLine(ConsoleFormatters.Bold("Conversion Issues (EWIs)", noEscape: true));
		Console.Spacing();
		Table table = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Code")).Width(20)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Description")).Width(50))
			.AddColumn(new TableColumn(ConsoleFormatters.Bold("Count")).RightAligned())
			.AddColumn(new TableColumn(ConsoleFormatters.Bold("Severity")));
		foreach (EwiSummaryEntry ewi in ewis)
		{
			table.AddRow(ConsoleFormatters.Highlight(ewi.ErrorCode), Markup.Escape(ConsoleFormatters.TruncateText(ewi.Description, 50)), ConsoleFormatters.Bold(ewi.Instances.ToString()), FormatSeverity(ewi.Severity));
		}
		Console.Write(table);
		Console.MarkupLine(ConsoleFormatters.Dim($"Total EWI instances: {totalInstances}"));
		Console.Spacing();
	}

	private void WriteFdmsTable(IReadOnlyList<EwiSummaryEntry> fdms, int totalInstances)
	{
		Console.MarkupLine(ConsoleFormatters.Bold("Functional Differences (FDMs)", noEscape: true));
		Console.Spacing();
		Table table = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Code")).Width(20)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Description")).Width(55))
			.AddColumn(new TableColumn(ConsoleFormatters.Bold("Count")).RightAligned());
		foreach (EwiSummaryEntry fdm in fdms)
		{
			table.AddRow(ConsoleFormatters.Highlight(fdm.ErrorCode), Markup.Escape(ConsoleFormatters.TruncateText(fdm.Description, 50)), ConsoleFormatters.Bold(fdm.Instances.ToString()));
		}
		Console.Write(table);
		Console.MarkupLine(ConsoleFormatters.Dim($"Total FDM instances: {totalInstances}"));
		Console.Spacing();
	}

	private void WritePrfsTable(IReadOnlyList<EwiSummaryEntry> prfs, int totalInstances)
	{
		Console.MarkupLine(ConsoleFormatters.Bold("Performance Remarks (PRFs)", noEscape: true));
		Console.Spacing();
		Table table = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Code")).Width(20)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Description")).Width(55))
			.AddColumn(new TableColumn(ConsoleFormatters.Bold("Count")).RightAligned());
		foreach (EwiSummaryEntry prf in prfs)
		{
			table.AddRow(ConsoleFormatters.Highlight(prf.ErrorCode), Markup.Escape(ConsoleFormatters.TruncateText(prf.Description, 50)), ConsoleFormatters.Bold(prf.Instances.ToString()));
		}
		Console.Write(table);
		Console.MarkupLine(ConsoleFormatters.Dim($"Total PRF instances: {totalInstances}"));
		Console.Spacing();
	}

	private void WriteOosTable(IReadOnlyList<EwiSummaryEntry> ooss, int totalInstances)
	{
		Console.MarkupLine(ConsoleFormatters.Bold("Out of Scope (OOS)", noEscape: true));
		Console.Spacing();
		Table table = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Code")).Width(20)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Description")).Width(55))
			.AddColumn(new TableColumn(ConsoleFormatters.Bold("Count")).RightAligned());
		foreach (EwiSummaryEntry item in ooss)
		{
			table.AddRow(ConsoleFormatters.Highlight(item.ErrorCode), Markup.Escape(ConsoleFormatters.TruncateText(item.Description, 50)), ConsoleFormatters.Bold(item.Instances.ToString()));
		}
		Console.Write(table);
		Console.MarkupLine(ConsoleFormatters.Dim($"Total OOS instances: {totalInstances}"));
		Console.Spacing();
	}

	private static string FormatSeverity(EwiSeverity severity)
	{
		return severity switch
		{
			EwiSeverity.Critical => ConsoleFormatters.ErrorColor("Critical"), 
			EwiSeverity.High => ConsoleFormatters.BoldColored("High", AnsiColor.Red), 
			EwiSeverity.Medium => ConsoleFormatters.WarningColor("Medium"), 
			EwiSeverity.Low => ConsoleFormatters.Highlight("Low", AnsiColor.Grey), 
			_ => ConsoleFormatters.Dim("None"), 
		};
	}

	private void WriteControllerExecutionNextSteps(ControllerExecutionResult executionResult)
	{
		Console.Separator();
		Console.MarkupLine(ConsoleFormatters.Bold("Next Steps", noEscape: true));
		Console.Spacing();
		List<string> list = new List<string>
		{
			ConsoleFormatters.Dim("1.") + " Review the converted SQL code in the 'converted' directory",
			ConsoleFormatters.Dim("2.") + " Check the reports for detailed conversion analysis"
		};
		if (executionResult.Errors > 0)
		{
			list.Add(ConsoleFormatters.Dim("3.") + " " + ConsoleFormatters.WarningColor($"Address {executionResult.Errors} conversion error(s) identified in the logs"));
			list.Add(ConsoleFormatters.Dim("4.") + " Improve the converted code using AI with 'scai ai-convert start'");
			list.Add(ConsoleFormatters.Dim("5.") + " Deploy the converted code using 'scai code deploy'");
		}
		else
		{
			list.Add(ConsoleFormatters.Dim("3.") + " Improve the converted code using AI with 'scai ai-convert start'");
			list.Add(ConsoleFormatters.Dim("4.") + " Deploy the converted code using 'scai code deploy'");
		}
		foreach (string item in list)
		{
			Console.MarkupLine("  " + item);
		}
		Console.Spacing();
		Console.Separator();
		WriteCompletionMessage(executionResult.Errors);
	}

	public string WriteProgressStatus(string? currentAction)
	{
		if (!string.IsNullOrEmpty(currentAction) && (currentAction.Contains('/') || currentAction.Contains('\\')))
		{
			filesProcessedCount++;
		}
		string statusText = "Code Conversion";
		if (!string.IsNullOrEmpty(currentAction))
		{
			if (currentAction.Contains('/') || currentAction.Contains('\\'))
			{
				string fileName = Path.GetFileName(currentAction);
				fileName = ConsoleFormatters.TruncateText(fileName, 30, ellipsisAtStart: true);
				statusText = "Converting " + fileName;
			}
			else
			{
				statusText = ConsoleFormatters.TruncateText(currentAction, 40);
			}
		}
		return FormatProgressLineWithMetric(statusText, $"{filesProcessedCount} files", 45);
	}
}
