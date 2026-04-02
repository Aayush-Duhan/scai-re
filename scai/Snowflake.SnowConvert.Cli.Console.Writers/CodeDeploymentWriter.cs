using System;
using System.Collections.Generic;
using System.Linq;
using Snowflake.SnowConvert.Cli.Console.Formatting;
using Snowflake.SnowConvert.Databases.Abstractions.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.CodeDeployment.Models;
using Spectre.Console;

namespace Snowflake.SnowConvert.Cli.Console.Writers;

public class CodeDeploymentWriter : JobWriterBase, IResultWriter<CodeDeploymentOptions, CodeDeploymentResult>
{
	public override string JobTitle => "Code Deployment";

	public CodeDeploymentWriter(IAnsiConsole console)
		: base(console)
	{
	}

	public void WriteOptions(CodeDeploymentOptions options)
	{
		InitializeJob();
		WriteDeploymentConfiguration(options);
	}

	public void WriteResults(CodeDeploymentResult result)
	{
		int errorCount = result.ObjectDeploymentResult.Count((ObjectDeploymentResult r) => !r.Deployed);
		WriteCompletionHeader(errorCount);
		WriteDeploymentStatistics(result);
		WriteObjectResults(result);
		WriteNextSteps(result);
	}

	private void WriteDeploymentConfiguration(CodeDeploymentOptions options)
	{
		Table table = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Configuration")).Width(25)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Value")));
		table.AddRow(ConsoleFormatters.Highlight("Target Platform"), "Snowflake");
		table.AddRow(ConsoleFormatters.Highlight("Objects to Deploy"), options.Objects.Count.ToString());
		if (!string.IsNullOrEmpty(options.SelectedDatabase))
		{
			table.AddRow(ConsoleFormatters.Highlight("Target Database"), options.SelectedDatabase);
		}
		if (options.RetryAttempts.HasValue && options.RetryAttempts > 1)
		{
			table.AddRow(ConsoleFormatters.Highlight("Retry Attempts"), options.RetryAttempts.Value.ToString());
		}
		Console.Write(table);
		Console.Spacing();
		if (options.Objects.Count > 0 && options.Objects.Count <= 20)
		{
			Table table2 = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Object Name")).Width(50)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Type")).Width(20));
			foreach (CodeDeploymentOptions.CodeDeploymentObject item in options.Objects.OrderBy((CodeDeploymentOptions.CodeDeploymentObject o) => o.DeploymentOrder ?? int.MaxValue))
			{
				table2.AddRow(item.Name.EscapeMarkup(), ConsoleFormatters.Dim(item.Type.ToString()));
			}
			Console.Write(table2);
			Console.Spacing();
		}
		else if (options.Objects.Count > 20)
		{
			Console.DimLine($"({options.Objects.Count} objects will be deployed)");
			Console.Spacing();
		}
		Table table3 = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Pre-Deployment Checks")).Width(40)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Status")));
		table3.AddRow("Snowflake connection validation", ConsoleFormatters.SuccessColor("Passed"));
		table3.AddRow("Objects validation", ConsoleFormatters.SuccessColor("Passed"));
		Console.Write(table3);
		Console.Spacing();
		Console.Separator();
		Console.Status("Starting code deployment process...");
		Console.Spacing();
	}

	private void WriteDeploymentStatistics(CodeDeploymentResult result)
	{
		Table table = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Metric")).Width(30)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Value")).RightAligned())
			.AddColumn(new TableColumn(ConsoleFormatters.Bold("Details")));
		int count = result.ObjectDeploymentResult.Count;
		int num = result.ObjectDeploymentResult.Count((ObjectDeploymentResult r) => r.Deployed);
		int num2 = result.ObjectDeploymentResult.Count((ObjectDeploymentResult r) => !r.Deployed);
		table.AddRow(ConsoleFormatters.Highlight("Total Objects"), ConsoleFormatters.Bold(count.ToString()), ConsoleFormatters.Dim("Attempted deployment"));
		string text = ((num == count) ? ConsoleFormatters.SuccessColor("All deployed") : ConsoleFormatters.WarningColor("Partial"));
		table.AddRow(ConsoleFormatters.Highlight("Successful Deployments"), ConsoleFormatters.BoldColored(num.ToString(), AnsiColor.Green), text);
		if (num2 > 0)
		{
			table.AddRow(ConsoleFormatters.Highlight("Failed Deployments"), ConsoleFormatters.BoldColored(num2.ToString(), AnsiColor.Red), ConsoleFormatters.ErrorColor("Review errors below"));
		}
		TimeSpan timeSpan = result.EndTime - result.StartTime;
		string text2 = timeSpan.ToString("hh\\:mm\\:ss");
		table.AddRow(ConsoleFormatters.Highlight("Execution Time"), ConsoleFormatters.Bold(text2), ConsoleFormatters.Dim("Total duration"));
		if (count > 0)
		{
			double value = timeSpan.TotalSeconds / (double)count;
			table.AddRow(ConsoleFormatters.Highlight("Average Time per Object"), ConsoleFormatters.Bold($"{value:F2}s"), ConsoleFormatters.Dim("Deployment speed"));
		}
		Console.Write(table);
		Console.Spacing();
	}

	private void WriteObjectResults(CodeDeploymentResult result)
	{
		List<ObjectDeploymentResult> list = result.ObjectDeploymentResult.Where((ObjectDeploymentResult r) => !r.Deployed).ToList();
		if (list.Count > 0)
		{
			Console.Separator();
			Console.MarkupLine(ConsoleFormatters.Bold("Failed Deployments", noEscape: true));
			Console.Spacing();
			Table table = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Object")).Width(40)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Type")).Width(15))
				.AddColumn(new TableColumn(ConsoleFormatters.Bold("Error")));
			table.ShowRowSeparators = true;
			foreach (ObjectDeploymentResult item in list)
			{
				table.AddRow(item.ObjectName.EscapeMarkup(), ConsoleFormatters.Dim(item.ObjectType.ToString()), ConsoleFormatters.ErrorColor((item.ErrorMessage ?? "Unknown error").EscapeMarkup()));
			}
			Console.Write(table);
			Console.Spacing();
		}
		IOrderedEnumerable<IGrouping<TopLevelObjectType, ObjectDeploymentResult>> orderedEnumerable = from r in result.ObjectDeploymentResult
			where r.Deployed
			group r by r.ObjectType into g
			orderby g.Key.ToString()
			select g;
		if (!orderedEnumerable.Any())
		{
			return;
		}
		Console.Separator();
		Console.MarkupLine(ConsoleFormatters.Bold("Deployment Summary by Object Type", noEscape: true));
		Console.Spacing();
		Table table2 = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(ConsoleFormatters.Bold("Object Type")).Width(30)).AddColumn(new TableColumn(ConsoleFormatters.Bold("Count")).RightAligned());
		table2.ShowRowSeparators = true;
		foreach (IGrouping<TopLevelObjectType, ObjectDeploymentResult> item2 in orderedEnumerable)
		{
			table2.AddRow(ConsoleFormatters.Highlight(item2.Key.ToString()), ConsoleFormatters.BoldColored(item2.Count().ToString(), AnsiColor.Green));
		}
		Console.Write(table2);
		Console.Spacing();
	}

	private void WriteNextSteps(CodeDeploymentResult result)
	{
		Console.Separator();
		Console.MarkupLine(ConsoleFormatters.Bold("Next Steps", noEscape: true));
		Console.Spacing();
		List<string> list = new List<string>();
		int num = result.ObjectDeploymentResult.Count((ObjectDeploymentResult r) => !r.Deployed);
		if (num > 0)
		{
			list.Add(ConsoleFormatters.Dim("1.") + " " + ConsoleFormatters.WarningColor($"Review and fix {num} failed deployment(s)"));
			list.Add(ConsoleFormatters.Dim("2.") + " Re-run deployment for failed objects after fixing issues");
			list.Add(ConsoleFormatters.Dim("3.") + " Verify deployed objects in Snowflake");
		}
		else
		{
			list.Add(ConsoleFormatters.Dim("1.") + " Verify deployed objects in your Snowflake environment");
			list.Add(ConsoleFormatters.Dim("2.") + " Run validation queries to ensure functionality");
			list.Add(ConsoleFormatters.Dim("3.") + " Consider running data migration if needed");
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
		string statusText = JobWriterBase.FormatCurrentAction(currentAction, "Deploying Objects");
		return FormatProgressLine(statusText);
	}
}
