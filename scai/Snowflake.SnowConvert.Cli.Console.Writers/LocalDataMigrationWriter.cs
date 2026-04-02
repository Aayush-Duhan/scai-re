using System.Collections.Generic;
using System.Linq;
using Snowflake.DataMigrator.Core.Infrastructure.Dtos;
using Snowflake.SnowConvert.Cli.Console.Formatting;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Jobs.Orchestrators.DataMigration.Models;
using Spectre.Console;

namespace Snowflake.SnowConvert.Cli.Console.Writers;

public class LocalDataMigrationWriter : JobWriterBase, IResultWriter<DataMigrationOptions, DataMigrationResult>
{
	public override string JobTitle => "Local Data Migration";

	public LocalDataMigrationWriter(IAnsiConsole console)
		: base(console)
	{
	}

	public void WriteOptions(DataMigrationOptions options)
	{
		InitializeJob();
		WriteMigrationConfiguration(options);
	}

	public void WriteResults(DataMigrationResult result)
	{
		int errorCount = result.TableResults.Count((TableMigrationResult r) => !r.Migrated);
		WriteCompletionHeader(errorCount);
		WriteMigrationStatistics(result);
		WriteTableResults(result);
		WriteNextSteps(result);
	}

	private void WriteMigrationConfiguration(DataMigrationOptions options)
	{
		string platform = options.MigrationSettings.Platform;
		SourceDialect? sourceDialect = SourceDialectExtensions.ParseDialect(platform);
		Table table = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Configuration")).Width(25)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Value")));
		table.AddRow(ConsoleFormatters.Highlight("Source Platform"), sourceDialect.ToString() ?? platform);
		table.AddRow(ConsoleFormatters.Highlight("Tables to Migrate"), options.MigrationSettings.Tables.Count.ToString());
		Console.Write(table);
		Console.Spacing();
		IReadOnlyCollection<TableDto> tables = options.MigrationSettings.Tables;
		if (tables.Count > 0 && tables.Count <= 10)
		{
			Table table2 = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Source Table")).Width(40)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Target Table")).Width(40));
			foreach (TableDto item in tables)
			{
				string text = (item.Schema + "." + item.Name).EscapeMarkup();
				string text2 = (item.TargetSchema + "." + item.TargetName).EscapeMarkup();
				table2.AddRow(text, ConsoleFormatters.Dim(text2));
			}
			Console.Write(table2);
			Console.Spacing();
		}
		else
		{
			Console.DimLine($"({tables.Count} tables will be migrated)");
			Console.Spacing();
		}
		Table table3 = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Pre-Migration Checks")).Width(40)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Status")));
		table3.AddRow("Source connection validation", ConsoleFormatters.SuccessColor("Passed"));
		table3.AddRow("Target connection validation", ConsoleFormatters.SuccessColor("Passed"));
		table3.AddRow("Table selector validation", ConsoleFormatters.SuccessColor("Passed"));
		Console.Write(table3);
		Console.Spacing();
		Console.Separator();
		Console.Status("Starting data migration process...");
		Console.Spacing();
	}

	private void WriteMigrationStatistics(DataMigrationResult result)
	{
		Table table = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Metric")).Width(30)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Value")).RightAligned())
			.AddColumn(new TableColumn(ConsoleFormatters.Bold("Details")));
		int count = result.TableResults.Count;
		int num = result.TableResults.Count((TableMigrationResult r) => r.Migrated);
		int num2 = result.TableResults.Count((TableMigrationResult r) => !r.Migrated);
		table.AddRow(ConsoleFormatters.Highlight("Total Tables"), ConsoleFormatters.Bold(count.ToString()), ConsoleFormatters.Dim("Attempted migration"));
		string text = ((num == count) ? ConsoleFormatters.SuccessColor("All migrated") : ConsoleFormatters.WarningColor("Partial"));
		table.AddRow(ConsoleFormatters.Highlight("Successful Tables"), ConsoleFormatters.BoldColored(num.ToString(), AnsiColor.Green), text);
		if (num2 > 0)
		{
			table.AddRow(ConsoleFormatters.Highlight("Failed Tables"), ConsoleFormatters.BoldColored(num2.ToString(), AnsiColor.Red), ConsoleFormatters.ErrorColor("Review errors below"));
		}
		table.AddRow(ConsoleFormatters.Highlight("Total Rows Migrated"), ConsoleFormatters.Bold(result.TotalRowsMigrated.ToString("N0")), ConsoleFormatters.Dim("Across all tables"));
		string text2 = FormatDataSize(result.TotalDataSizeBytes);
		table.AddRow(ConsoleFormatters.Highlight("Data Transferred"), ConsoleFormatters.Bold(text2), ConsoleFormatters.Dim("Total data size"));
		string text3 = (result.EndTime - result.StartTime).ToString("hh\\:mm\\:ss");
		table.AddRow(ConsoleFormatters.Highlight("Execution Time"), ConsoleFormatters.Bold(text3), ConsoleFormatters.Dim("Total duration"));
		Console.Write(table);
		Console.Spacing();
	}

	private void WriteTableResults(DataMigrationResult result)
	{
		List<TableMigrationResult> list = result.TableResults.Where((TableMigrationResult r) => !r.Migrated).ToList();
		if (list.Count > 0 && list.Count <= 10)
		{
			Console.Separator();
			Console.MarkupLine(ConsoleFormatters.Bold("Failed Migrations", noEscape: true));
			Console.Spacing();
			Table table = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Table")).Width(35)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Rows")).RightAligned().Width(15))
				.AddColumn(new TableColumn(ConsoleFormatters.Bold("Error")));
			table.ShowRowSeparators = true;
			foreach (TableMigrationResult item in list)
			{
				string text = (item.SourceSchemaName + "." + item.SourceTableName).EscapeMarkup();
				string text2 = $"{item.MigratedTableRows:N0}/{item.SourceTableRows:N0}";
				table.AddRow(text, ConsoleFormatters.WarningColor(text2), ConsoleFormatters.ErrorColor((item.ErrorMessage ?? "Unknown error").EscapeMarkup()));
			}
			Console.Write(table);
			Console.Spacing();
		}
		else
		{
			Console.DimLine($"({list.Count} failed tables)");
			Console.Spacing();
		}
		List<TableMigrationResult> list2 = result.TableResults.Where((TableMigrationResult r) => r.Migrated).ToList();
		if (list2.Count > 0 && list2.Count <= 10)
		{
			Console.Separator();
			Console.MarkupLine(ConsoleFormatters.Bold("Migration Summary", noEscape: true));
			Console.Spacing();
			List<TableMigrationResult> list3 = list2.OrderByDescending((TableMigrationResult t) => t.RowsMigrated).Take(10).ToList();
			Table table2 = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Table")).Width(40)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Rows")).RightAligned().Width(15))
				.AddColumn(new TableColumn(ConsoleFormatters.Bold("Size")).RightAligned().Width(15));
			foreach (TableMigrationResult item2 in list3)
			{
				string text3 = (item2.SourceSchemaName + "." + item2.SourceTableName).EscapeMarkup();
				table2.AddRow(text3, ConsoleFormatters.BoldColored(item2.RowsMigrated.ToString("N0"), AnsiColor.Green), ConsoleFormatters.Dim(FormatDataSize(item2.DataSizeBytes)));
			}
			Console.Write(table2);
			Console.Spacing();
		}
		else
		{
			Console.DimLine($"({list2.Count} migrated tables)");
			Console.Spacing();
		}
	}

	private void WriteNextSteps(DataMigrationResult result)
	{
		Console.Separator();
		Console.MarkupLine(ConsoleFormatters.Bold("Next Steps", noEscape: true));
		Console.Spacing();
		List<string> list = new List<string>();
		int num = result.TableResults.Count((TableMigrationResult r) => !r.Migrated);
		if (num > 0)
		{
			list.Add(ConsoleFormatters.Dim("1.") + " " + ConsoleFormatters.WarningColor($"Review and fix {num} failed migration(s)"));
			list.Add(ConsoleFormatters.Dim("2.") + " Re-run migration for failed tables after fixing issues");
			list.Add(ConsoleFormatters.Dim("3.") + " Verify data integrity in Snowflake");
		}
		else
		{
			list.Add(ConsoleFormatters.Dim("1.") + " Verify migrated data in your Snowflake environment");
			list.Add(ConsoleFormatters.Dim("2.") + " Run validation queries to ensure data integrity");
			list.Add(ConsoleFormatters.Dim("3.") + " Update application connections to use Snowflake");
		}
		foreach (string item in list)
		{
			Console.MarkupLine("  " + item);
		}
		Console.Spacing();
		Console.Separator();
		WriteCompletionMessage(num);
	}

	public string WriteProgressStatus(string? currentAction)
	{
		string statusText = JobWriterBase.FormatCurrentAction(currentAction, "Migrating tables");
		return FormatProgressLine(statusText);
	}

	private static string FormatDataSize(long bytes)
	{
		string[] array = new string[5] { "B", "KB", "MB", "GB", "TB" };
		int num = 0;
		double num2 = bytes;
		while (num2 >= 1024.0 && num < array.Length - 1)
		{
			num++;
			num2 /= 1024.0;
		}
		return $"{num2:0.##} {array[num]}";
	}
}
