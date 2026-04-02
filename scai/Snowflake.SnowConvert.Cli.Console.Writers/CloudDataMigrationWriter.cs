using System;
using System.Text;
using System.Threading.Tasks;
using Snowflake.SnowConvert.Cli.Console.Formatting;
using Snowflake.SnowConvert.Databases.Abstractions.Models.CloudDataMigration;
using Snowflake.SnowConvert.Jobs.Orchestrators.DataMigration.Cloud.Models;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace Snowflake.SnowConvert.Cli.Console.Writers;

public class CloudDataMigrationWriter(IAnsiConsole console) : IResultWriter<CloudDataMigrationOptions, CloudDataMigrationState>
{
	public string JobTitle => "Data Migration";

	public bool SupportsProgressBar => true;

	public void WriteOptions(CloudDataMigrationOptions options)
	{
		console.Header("Snowflake SnowConvert CLI - " + JobTitle);
		Table table = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Configuration")).Width(20)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Value")));
		table.AddRow(ConsoleFormatters.Highlight("Source Platform"), options.SourcePlatform.ToString());
		table.AddRow(ConsoleFormatters.Highlight("Compute Pool"), options.ComputePool);
		if (!string.IsNullOrEmpty(options.Warehouse))
		{
			table.AddRow(ConsoleFormatters.Highlight("Warehouse"), options.Warehouse);
		}
		console.Write(table);
		console.Spacing();
		console.Separator();
		console.Status("Starting data migration process...");
		console.Spacing();
	}

	public void WriteResults(CloudDataMigrationState state)
	{
		console.Spacing();
		bool hasFailures = state.AggregatedCounts.HasFailures;
		if (state.IsFinished)
		{
			if (!hasFailures)
			{
				console.Success("Data migration completed successfully!");
			}
			else
			{
				console.Warning("Data migration completed with errors.");
			}
			return;
		}
		console.Success("Data migration workflow created successfully!");
		console.Spacing();
		if (!string.IsNullOrEmpty(state.WorkflowName))
		{
			console.MarkupLine("[bold]Workflow Name:[/] " + state.WorkflowName.EscapeMarkup());
			console.Spacing();
			console.MarkupLine(ConsoleFormatters.Dim("The workflow is now running on Snowflake."));
			console.MarkupLine(ConsoleFormatters.Dim("To check progress, run: scai data migrate-status " + state.WorkflowName.EscapeMarkup()));
			console.MarkupLine(ConsoleFormatters.Dim("To watch until completion: scai data migrate-status " + state.WorkflowName.EscapeMarkup() + " --watch"));
		}
	}

	public void WriteStatusHeader(string workflowName)
	{
		console.Header("Snowflake SnowConvert CLI - " + JobTitle + " Status");
		Table table = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Property")).Width(20)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Value")));
		table.AddRow(ConsoleFormatters.Highlight("Workflow Name"), workflowName);
		console.Write(table);
		console.Spacing();
		console.Separator();
		console.Spacing();
	}

	public void WriteStatus(CloudDataMigrationState state)
	{
		AnsiColor statusColor = GetStatusColor(state.WorkflowStatus);
		Table table = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Metric")).Width(24)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Value")));
		table.AddRow(ConsoleFormatters.Highlight("Status"), ConsoleFormatters.Highlight(state.WorkflowStatus.ToString(), statusColor));
		string text = (state.AllTablesPreprocessed ? $"{state.PreprocessedTables} / {state.TotalTables}  [green]✓[/]" : $"{state.PreprocessedTables} / {state.TotalTables}");
		table.AddRow(ConsoleFormatters.Highlight("Tables Preprocessed"), text);
		table.AddRow(ConsoleFormatters.Highlight("Last Updated"), state.Timestamp.ToString("yyyy-MM-dd HH:mm:ss UTC"));
		console.Write(table);
		console.Spacing();
		WritePartitionProgressBreakdown(state);
		if (state != null && !state.AllTablesPreprocessed && state.TotalTables > 0)
		{
			console.Warning("Total partitions may increase as more tables are preprocessed.");
			console.Spacing();
		}
		if (state.IsFinished)
		{
			AggregatedPartitionCounts aggregatedCounts = state.AggregatedCounts;
			if (aggregatedCounts.HasFailures)
			{
				double value = ((aggregatedCounts.TotalPartitions > 0) ? ((double)aggregatedCounts.LoadedPartitions / (double)aggregatedCounts.TotalPartitions * 100.0) : 0.0);
				console.MarkupLine($"[yellow]Data migration completed with errors.[/] ({aggregatedCounts.LoadedPartitions:N0} loaded, [red]{aggregatedCounts.FailedPartitions:N0} failed[/] - {value:F1}% success rate)");
			}
			else
			{
				console.Success("Data migration completed successfully!");
			}
		}
		else
		{
			console.MarkupLine(ConsoleFormatters.Highlight("Workflow is still running on Snowflake.", AnsiColor.Grey));
		}
	}

	private void WritePartitionProgressBreakdown(CloudDataMigrationState state)
	{
		AggregatedPartitionCounts aggregatedCounts = state.AggregatedCounts;
		console.MarkupLine($"[bold]Partition Progress[/] - {aggregatedCounts.TotalPartitions:N0} total partitions");
		console.Spacing();
		if (aggregatedCounts.TotalPartitions == 0)
		{
			console.MarkupLine("[dim]No partitions available yet.[/]");
			console.Spacing();
			return;
		}
		Markup renderable = BuildColoredProgressBar(aggregatedCounts, 60, state.IsFinished);
		console.Write(renderable);
		console.Spacing();
		Table table = new Table().Border(TableBorder.None).HideHeaders().AddColumn(new TableColumn("").NoWrap())
			.AddColumn(new TableColumn("").NoWrap())
			.AddColumn(new TableColumn("").NoWrap())
			.AddColumn(new TableColumn("").NoWrap())
			.AddColumn(new TableColumn("").NoWrap());
		if (state.IsFinished && aggregatedCounts.HasFailures)
		{
			table.AddRow(new Markup($"[dim]■[/] Pending: {aggregatedCounts.PendingPartitions:N0}"), new Markup($"[blue]■[/] Extracting: {aggregatedCounts.ExtractingPartitions:N0}"), new Markup($"[yellow]■[/] Loading: {aggregatedCounts.LoadingPartitions:N0}"), new Markup($"[green]■[/] Loaded: {aggregatedCounts.LoadedPartitions:N0}"), new Markup($"[red]■[/] Failed: {aggregatedCounts.FailedPartitions:N0}"));
		}
		else
		{
			table.AddRow(new Markup($"[dim]■[/] Pending: {aggregatedCounts.PendingPartitions:N0}"), new Markup($"[blue]■[/] Extracting: {aggregatedCounts.ExtractingPartitions:N0}"), new Markup($"[yellow]■[/] Loading: {aggregatedCounts.LoadingPartitions:N0}"), new Markup($"[green]■[/] Loaded: {aggregatedCounts.LoadedPartitions:N0}"), Text.Empty);
		}
		console.Write(table);
		console.Spacing();
	}

	private static Markup BuildColoredProgressBar(AggregatedPartitionCounts counts, int totalWidth, bool isFinished)
	{
		if (counts.TotalPartitions == 0)
		{
			return new Markup("[dim]" + new string('░', totalWidth) + "[/] 0%");
		}
		int num = (int)Math.Round((double)counts.LoadedPartitions / (double)counts.TotalPartitions * (double)totalWidth);
		int num2 = ((isFinished && counts.HasFailures) ? ((int)Math.Round((double)counts.FailedPartitions / (double)counts.TotalPartitions * (double)totalWidth)) : 0);
		int num3 = (int)Math.Round((double)counts.LoadingPartitions / (double)counts.TotalPartitions * (double)totalWidth);
		int num4 = (int)Math.Round((double)counts.ExtractingPartitions / (double)counts.TotalPartitions * (double)totalWidth);
		int num5 = totalWidth - num - num2 - num3 - num4;
		if (counts.LoadedPartitions > 0 && num == 0)
		{
			num = 1;
		}
		if (isFinished && counts.FailedPartitions > 0 && num2 == 0)
		{
			num2 = 1;
		}
		if (counts.LoadingPartitions > 0 && num3 == 0)
		{
			num3 = 1;
		}
		if (counts.ExtractingPartitions > 0 && num4 == 0)
		{
			num4 = 1;
		}
		if (num5 < 0)
		{
			num5 = 0;
		}
		int num6 = num + num2 + num3 + num4 + num5;
		if (num6 > totalWidth && num5 > 0)
		{
			num5 -= num6 - totalWidth;
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (num > 0)
		{
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(10, 1, stringBuilder2);
			handler.AppendLiteral("[green]");
			handler.AppendFormatted(new string('█', num));
			handler.AppendLiteral("[/]");
			stringBuilder3.Append(ref handler);
		}
		if (num2 > 0)
		{
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder4 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(8, 1, stringBuilder2);
			handler.AppendLiteral("[red]");
			handler.AppendFormatted(new string('█', num2));
			handler.AppendLiteral("[/]");
			stringBuilder4.Append(ref handler);
		}
		if (num3 > 0)
		{
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(11, 1, stringBuilder2);
			handler.AppendLiteral("[yellow]");
			handler.AppendFormatted(new string('█', num3));
			handler.AppendLiteral("[/]");
			stringBuilder5.Append(ref handler);
		}
		if (num4 > 0)
		{
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
			handler.AppendLiteral("[blue]");
			handler.AppendFormatted(new string('█', num4));
			handler.AppendLiteral("[/]");
			stringBuilder6.Append(ref handler);
		}
		if (num5 > 0)
		{
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder7 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(8, 1, stringBuilder2);
			handler.AppendLiteral("[dim]");
			handler.AppendFormatted(new string('░', num5));
			handler.AppendLiteral("[/]");
			stringBuilder7.Append(ref handler);
		}
		double value = (double)counts.LoadedPartitions / (double)counts.TotalPartitions * 100.0;
		return new Markup($"{stringBuilder} [bold]{value:F1}%[/]");
	}

	private static AnsiColor GetStatusColor(DataMigrationWorkflow.WorkflowStatus status)
	{
		return status switch
		{
			DataMigrationWorkflow.WorkflowStatus.Finished => AnsiColor.Green, 
			DataMigrationWorkflow.WorkflowStatus.Running => AnsiColor.Blue, 
			DataMigrationWorkflow.WorkflowStatus.Pending => AnsiColor.Yellow, 
			_ => AnsiColor.Grey, 
		};
	}

	public string WriteProgressStatus(string? currentAction)
	{
		return ConsoleFormatters.Highlight((string.IsNullOrEmpty(currentAction) ? "Migrating Data" : ConsoleFormatters.TruncateText(currentAction, 45)).PadRight(50), AnsiColor.Green);
	}

	public async Task WriteLiveUpdates(Func<LiveDisplayContext, Task> action)
	{
		await console.Live(new Text("Initializing Cloud Data Migration...")).AutoClear(enabled: true).StartAsync(action);
		console.WriteLine();
	}

	internal static IRenderable BuildPartitionProgressDisplay(CloudDataMigrationState state)
	{
		Grid grid = new Grid();
		grid.AddColumn();
		grid.AddRow(new Markup($"[dim]Last updated: {state.Timestamp:HH:mm:ss}[/]"));
		grid.AddRow(Text.Empty);
		if (!state.AllTablesPreprocessed)
		{
			string text = $"[cyan]Preprocessing tables:[/] {state.PreprocessedTables}/{state.TotalTables} ({state.TablePreprocessingPercentage:F1}%)";
			grid.AddRow(new Markup(text));
		}
		else
		{
			grid.AddRow(new Markup($"[green]✓[/] All {state.TotalTables} tables preprocessed"));
		}
		grid.AddRow(Text.Empty);
		AggregatedPartitionCounts aggregatedCounts = state.AggregatedCounts;
		grid.AddRow(new Markup($"[bold]Partition Progress[/] - {aggregatedCounts.TotalPartitions:N0} total partitions"));
		grid.AddRow(Text.Empty);
		Markup markup = BuildColoredProgressBar(aggregatedCounts, 60, state.IsFinished);
		grid.AddRow(markup);
		grid.AddRow(Text.Empty);
		Table table = new Table().Border(TableBorder.None).HideHeaders().AddColumn(new TableColumn("").NoWrap())
			.AddColumn(new TableColumn("").NoWrap())
			.AddColumn(new TableColumn("").NoWrap())
			.AddColumn(new TableColumn("").NoWrap())
			.AddColumn(new TableColumn("").NoWrap());
		if (state.IsFinished && aggregatedCounts.HasFailures)
		{
			table.AddRow(new Markup($"[dim]■[/] Pending: {aggregatedCounts.PendingPartitions:N0}"), new Markup($"[blue]■[/] Extracting: {aggregatedCounts.ExtractingPartitions:N0}"), new Markup($"[yellow]■[/] Loading: {aggregatedCounts.LoadingPartitions:N0}"), new Markup($"[green]■[/] Loaded: {aggregatedCounts.LoadedPartitions:N0}"), new Markup($"[red]■[/] Failed: {aggregatedCounts.FailedPartitions:N0}"));
		}
		else
		{
			table.AddRow(new Markup($"[dim]■[/] Pending: {aggregatedCounts.PendingPartitions:N0}"), new Markup($"[blue]■[/] Extracting: {aggregatedCounts.ExtractingPartitions:N0}"), new Markup($"[yellow]■[/] Loading: {aggregatedCounts.LoadingPartitions:N0}"), new Markup($"[green]■[/] Loaded: {aggregatedCounts.LoadedPartitions:N0}"), Text.Empty);
		}
		grid.AddRow(table);
		grid.AddRow(Text.Empty);
		if (state.IsFinished && aggregatedCounts.HasFailures)
		{
			double value = ((aggregatedCounts.TotalPartitions > 0) ? ((double)aggregatedCounts.LoadedPartitions / (double)aggregatedCounts.TotalPartitions * 100.0) : 0.0);
			grid.AddRow(new Markup($"[bold]Completed:[/] {aggregatedCounts.LoadedPartitions:N0} loaded, [red]{aggregatedCounts.FailedPartitions:N0} failed[/] ({value:F1}% success rate)"));
		}
		else
		{
			double value2 = ((aggregatedCounts.TotalPartitions > 0) ? ((double)aggregatedCounts.LoadedPartitions / (double)aggregatedCounts.TotalPartitions * 100.0) : 0.0);
			string value3 = (state.AllTablesPreprocessed ? "" : "+");
			grid.AddRow(new Markup($"[bold]Overall Progress:[/] {value2:F1}%{value3} complete"));
		}
		Color color = ((state.IsFinished && aggregatedCounts.HasFailures) ? Color.Red : Color.Blue);
		string text2 = ((state.IsFinished && aggregatedCounts.HasFailures) ? "red" : "blue");
		return new Panel(grid).Header("[bold " + text2 + "]Cloud Data Migration[/]").Border(BoxBorder.Rounded).BorderColor(color);
	}
}
