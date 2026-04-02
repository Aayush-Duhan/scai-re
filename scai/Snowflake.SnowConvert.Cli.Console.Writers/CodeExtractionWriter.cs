using System;
using System.Collections.Generic;
using System.Linq;
using Snowflake.SnowConvert.Cli.Console.Formatting;
using Snowflake.SnowConvert.Databases.Abstractions.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.CodeExtraction.Models;
using Spectre.Console;

namespace Snowflake.SnowConvert.Cli.Console.Writers;

public class CodeExtractionWriter : JobWriterBase, IResultWriter<CodeExtractionOptions, CodeExtractionResult>
{
	public override string JobTitle => "Code Extraction";

	public CodeExtractionWriter(IAnsiConsole console)
		: base(console)
	{
	}

	public void WriteOptions(CodeExtractionOptions options)
	{
		InitializeJob();
		WriteExtractionConfiguration(options);
	}

	public void WriteResults(CodeExtractionResult result)
	{
		int count = result.ExtractedObjectFiles.Count;
		int num = result.ExtractedObjectFiles.Count((ObjectFileResult r) => r.Success);
		int num2 = count - num;
		WriteCompletionHeader(num2);
		WriteExtractionStatistics(result, num, count, num2);
		if (num2 > 0)
		{
			WriteFailedObjects(result.ExtractedObjectFiles.Where((ObjectFileResult r) => !r.Success));
		}
		WriteNextSteps(num2);
	}

	public string WriteProgressStatus(string? currentAction)
	{
		string statusText = JobWriterBase.FormatCurrentAction(currentAction, "Extracting Objects");
		return FormatProgressLine(statusText);
	}

	private void WriteExtractionStatistics(CodeExtractionResult result, int successful, int total, int failed)
	{
		TimeSpan timeSpan = result.EndTime - result.StartTime;
		Table table = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Metric")).Width(25)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Value")).RightAligned());
		table.AddRow(ConsoleFormatters.Highlight("Total Objects"), total.ToString());
		table.AddRow(ConsoleFormatters.Highlight("Successful"), ConsoleFormatters.BoldColored(successful.ToString(), AnsiColor.Green));
		if (failed > 0)
		{
			table.AddRow(ConsoleFormatters.Highlight("Failed"), ConsoleFormatters.BoldColored(failed.ToString(), AnsiColor.Red));
		}
		table.AddRow(ConsoleFormatters.Highlight("Execution Time"), timeSpan.ToString("hh\\:mm\\:ss"));
		List<IGrouping<TopLevelObjectType, ObjectFileResult>> list = (from r in result.ExtractedObjectFiles
			where r.Success
			group r by r.ObjectType into g
			orderby g.Count() descending
			select g).ToList();
		if (list.Count > 0)
		{
			table.AddRow(ConsoleFormatters.Highlight("By Type"), "");
			foreach (IGrouping<TopLevelObjectType, ObjectFileResult> item in list)
			{
				table.AddRow($"  {item.Key}", item.Count().ToString());
			}
		}
		Console.Write(table);
		Console.Spacing();
	}

	private void WriteExtractionConfiguration(CodeExtractionOptions options)
	{
		Table table = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Configuration")).Width(25)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Value")));
		table.AddRow(ConsoleFormatters.Highlight("Source Database"), options.DatabaseType.ToString());
		table.AddRow(ConsoleFormatters.Highlight("Connection Id"), options.CredentialsId);
		List<string> schemaFilters = options.SchemaFilters;
		if (schemaFilters != null && schemaFilters.Count > 0)
		{
			table.AddRow(ConsoleFormatters.Highlight("Schema Filter"), string.Join(", ", options.SchemaFilters));
		}
		TopLevelObjectType[] objectTypes = options.ObjectTypes;
		if (objectTypes != null && objectTypes.Length > 0)
		{
			string text = string.Join(", ", options.ObjectTypes.Select((TopLevelObjectType t) => t.ToString()));
			table.AddRow(ConsoleFormatters.Highlight("Object Type"), text);
		}
		Console.Write(table);
		Console.Spacing();
		Table table2 = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Pre-Extraction Checks")).Width(40)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Status")));
		table2.AddRow("Source connection validation", ConsoleFormatters.SuccessColor("Passed"));
		Console.Write(table2);
	}

	private void WriteFailedObjects(IEnumerable<ObjectFileResult> failedObjects)
	{
		List<ObjectFileResult> list = failedObjects.ToList();
		Console.Separator();
		Console.MarkupLine(ConsoleFormatters.Bold("Failed Extractions", noEscape: true));
		Console.Spacing();
		Table table = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Object")).Width(40)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Type")).Width(15))
			.AddColumn(new TableColumn(ConsoleFormatters.Bold("Error")));
		table.ShowRowSeparators = true;
		foreach (ObjectFileResult item in list)
		{
			table.AddRow(item.ObjectName.EscapeMarkup(), ConsoleFormatters.Dim(item.ObjectType.ToString()), ConsoleFormatters.ErrorColor((item.ErrorMessage ?? "Unknown error").EscapeMarkup()));
		}
		Console.Write(table);
		Console.Spacing();
	}

	private void WriteNextSteps(int failed)
	{
		Console.Separator();
		Console.Spacing();
		Console.MarkupLine(ConsoleFormatters.Bold("Next Steps", noEscape: true));
		Console.Spacing();
		List<string> list = new List<string>();
		if (failed > 0)
		{
			list.Add(ConsoleFormatters.Dim("1.") + " " + ConsoleFormatters.WarningColor($"Review and fix {failed} failed extraction(s)"));
			list.Add(ConsoleFormatters.Dim("2.") + " Re-run extraction for failed objects after fixing issues");
			list.Add(ConsoleFormatters.Dim("3.") + " Convert the extracted code using 'scai code convert'");
		}
		else
		{
			list.Add(ConsoleFormatters.Dim("1.") + " Review the extracted code in the 'source/' directory");
			list.Add(ConsoleFormatters.Dim("2.") + " Convert the extracted code using 'scai code convert'");
			list.Add(ConsoleFormatters.Dim("3.") + " Improve the converted code using AI with 'scai ai-convert start'");
			list.Add(ConsoleFormatters.Dim("4.") + " Deploy the converted code using 'scai code deploy'");
		}
		foreach (string item in list)
		{
			Console.MarkupLine("  " + item);
		}
	}
}
