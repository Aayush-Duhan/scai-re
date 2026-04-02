using System;
using System.Collections.Generic;
using System.Linq;
using Snowflake.SnowConvert.Cli.Console.Formatting;
using Snowflake.SnowConvert.Cli.Services.Reports;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.DataValidation.Models;
using Spectre.Console;

namespace Snowflake.SnowConvert.Cli.Console.Writers;

public class LocalDataValidationWriter : JobWriterBase, IResultWriter<DataValidationOptions, DataValidationResult>
{
	private readonly IDataValidationReportReader reportReader;

	public override string JobTitle => "Data Validation";

	public LocalDataValidationWriter(IAnsiConsole console, IDataValidationReportReader reportReader)
		: base(console)
	{
		this.reportReader = reportReader;
	}

	public void WriteOptions(DataValidationOptions options)
	{
		InitializeJob();
		WriteValidationConfiguration(options);
	}

	public void WriteResults(DataValidationResult result)
	{
		int errors = result.Errors;
		WriteCompletionHeader(errors);
		WriteValidationStatistics(result);
		WriteNextSteps(result);
	}

	public string WriteProgressStatus(string? currentAction)
	{
		string statusText = JobWriterBase.FormatCurrentAction(currentAction, "Validating Tables");
		return FormatProgressLine(statusText);
	}

	private void WriteValidationConfiguration(DataValidationOptions options)
	{
		Table table = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Configuration")).Width(25)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Value")));
		table.AddRow(ConsoleFormatters.Highlight("Source Platform"), options.SourceCredentialsId.DbType.ToString());
		table.AddRow(ConsoleFormatters.Highlight("Source Connection Id"), options.SourceCredentialsId.Id.EscapeMarkup());
		table.AddRow(ConsoleFormatters.Highlight("Target Connection Id"), options.TargetCredentialsId.Id.EscapeMarkup());
		if (!string.IsNullOrWhiteSpace(options.TargetDatabase))
		{
			table.AddRow(ConsoleFormatters.Highlight("Target Database"), options.TargetDatabase.EscapeMarkup());
		}
		table.AddRow(ConsoleFormatters.Highlight("Tables"), options.TableCount.ToString());
		Dictionary<string, string> dbMappings = options.DbMappings;
		if (dbMappings != null && dbMappings.Count > 0)
		{
			table.AddRow(ConsoleFormatters.Highlight("DB Mappings"), FormatMappings(options.DbMappings));
		}
		dbMappings = options.SchemaMappings;
		if (dbMappings != null && dbMappings.Count > 0)
		{
			table.AddRow(ConsoleFormatters.Highlight("Schema Mappings"), FormatMappings(options.SchemaMappings));
		}
		table.AddRow(ConsoleFormatters.Highlight("Output Path"), ConsoleFormatters.FormatPath(options.OutputPath));
		Console.Write(table);
		Console.Spacing();
		DataValidationTableSelector[] selectors = options.Selectors;
		if (selectors != null && selectors.Length > 0 && options.Selectors.Length <= 20)
		{
			Table table2 = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Source Table")).Width(50)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Target Table")).Width(30));
			selectors = options.Selectors;
			foreach (DataValidationTableSelector dataValidationTableSelector in selectors)
			{
				table2.AddRow(dataValidationTableSelector.FullyQualifiedName.EscapeMarkup(), ConsoleFormatters.Dim(dataValidationTableSelector.ShortTargetName));
			}
			Console.Write(table2);
			Console.Spacing();
		}
	}

	private void WriteValidationStatistics(DataValidationResult result)
	{
		DataValidationReportData dataValidationReportData = reportReader.ReadReportRows(result.OutputPath);
		if (dataValidationReportData != null && dataValidationReportData.Rows.Count > 0)
		{
			WriteValidationResultsTable(dataValidationReportData, result);
		}
		else
		{
			WriteBasicMetrics(result);
		}
	}

	private void WriteValidationResultsTable(DataValidationReportData reportData, DataValidationResult result)
	{
		var list = (from r in reportData.Rows
			group r by new { r.ValidationType, r.Table } into g
			select new
			{
				ValidationType = g.Key.ValidationType,
				Table = g.Key.Table,
				SuccessCount = g.Count((DataValidationReportRow r) => r.Status.Equals("SUCCESS", StringComparison.OrdinalIgnoreCase)),
				WarningCount = g.Count((DataValidationReportRow r) => r.Status.Equals("WARNING", StringComparison.OrdinalIgnoreCase)),
				FailureCount = g.Count((DataValidationReportRow r) => r.Status.Equals("FAILURE", StringComparison.OrdinalIgnoreCase))
			} into r
			orderby r.Table, r.ValidationType
			select r).ToList();
		Table table = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Validation Type")).Width(20)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Table")).Width(40))
			.AddColumn(new TableColumn(ConsoleFormatters.Bold("Success")).RightAligned().Width(10))
			.AddColumn(new TableColumn(ConsoleFormatters.Bold("Warnings")).RightAligned().Width(10))
			.AddColumn(new TableColumn(ConsoleFormatters.Bold("Failures")).RightAligned().Width(10));
		foreach (var item in list)
		{
			table.AddRow(item.ValidationType.EscapeMarkup(), item.Table.EscapeMarkup(), ConsoleFormatters.BoldColored(item.SuccessCount.ToString(), AnsiColor.Green), (item.WarningCount > 0) ? ConsoleFormatters.BoldColored(item.WarningCount.ToString(), AnsiColor.Yellow) : ConsoleFormatters.Dim(item.WarningCount.ToString()), (item.FailureCount > 0) ? ConsoleFormatters.BoldColored(item.FailureCount.ToString(), AnsiColor.Red) : ConsoleFormatters.Dim(item.FailureCount.ToString()));
		}
		Console.Write(table);
		Console.Spacing();
		WriteSummary(reportData, result);
	}

	private void WriteSummary(DataValidationReportData reportData, DataValidationResult result)
	{
		Table table = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Summary")).Width(25)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Value")).RightAligned());
		table.AddRow(ConsoleFormatters.Highlight("Job Status"), FormatStatus(result.Status));
		table.AddRow(ConsoleFormatters.Highlight("Total Rows"), reportData.Rows.Count.ToString());
		table.AddRow(ConsoleFormatters.Highlight("Success"), ConsoleFormatters.BoldColored(reportData.SuccessCount.ToString(), AnsiColor.Green));
		if (reportData.WarningCount > 0)
		{
			table.AddRow(ConsoleFormatters.Highlight("Warnings"), ConsoleFormatters.BoldColored(reportData.WarningCount.ToString(), AnsiColor.Yellow));
		}
		if (reportData.FailureCount > 0)
		{
			table.AddRow(ConsoleFormatters.Highlight("Failures"), ConsoleFormatters.BoldColored(reportData.FailureCount.ToString(), AnsiColor.Red));
		}
		Console.Write(table);
		Console.Spacing();
	}

	private void WriteBasicMetrics(DataValidationResult result)
	{
		Table table = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Metric")).Width(25)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Value")).RightAligned());
		table.AddRow(ConsoleFormatters.Highlight("Status"), FormatStatus(result.Status));
		table.AddRow(ConsoleFormatters.Highlight("Tables Validated"), result.Units.ToString());
		if (result.Errors > 0)
		{
			table.AddRow(ConsoleFormatters.Highlight("Errors"), ConsoleFormatters.BoldColored(result.Errors.ToString(), AnsiColor.Red));
		}
		else
		{
			table.AddRow(ConsoleFormatters.Highlight("Errors"), ConsoleFormatters.BoldColored(result.Errors.ToString(), AnsiColor.Green));
		}
		Console.Write(table);
		Console.Spacing();
	}

	private void WriteNextSteps(DataValidationResult result)
	{
		Console.Separator();
		Console.Spacing();
		Console.MarkupLine(ConsoleFormatters.Bold("Next Steps", noEscape: true));
		Console.Spacing();
		Console.MarkupLine("  " + ConsoleFormatters.Dim("1.") + " Review the data validation reports in:");
		Console.MarkupLine("     " + ConsoleFormatters.Highlight(result.OutputPath, AnsiColor.Aqua));
		if (result.Errors > 0)
		{
			Console.MarkupLine("  " + ConsoleFormatters.Dim("2.") + " " + ConsoleFormatters.WarningColor($"Resolve {result.Errors} validation error(s) and re-run if needed"));
		}
		Console.Spacing();
	}

	private static string FormatStatus(JobStatus status)
	{
		return status switch
		{
			JobStatus.Finished => ConsoleFormatters.SuccessColor(status.ToString()), 
			JobStatus.Failed => ConsoleFormatters.ErrorColor(status.ToString()), 
			JobStatus.Cancelled => ConsoleFormatters.WarningColor(status.ToString()), 
			_ => ConsoleFormatters.Dim(status.ToString()), 
		};
	}

	private static string FormatMappings(Dictionary<string, string> mappings, int maxItems = 3)
	{
		List<string> list = (from kvp in mappings.Take(maxItems)
			select kvp.Key + " -> " + kvp.Value into item
			select item.EscapeMarkup()).ToList();
		if (mappings.Count > maxItems)
		{
			list.Add($"(+{mappings.Count - maxItems} more)".EscapeMarkup());
		}
		return string.Join(", ", list);
	}
}
