using System.Collections.Generic;
using System.Linq;
using Mobilize.Common.Contracts.Licensing;
using Mobilize.Common.Controller.Model;
using Snowflake.SnowConvert.Cli.Services.TermsConditions;
using Snowflake.SnowConvert.Jobs.Controller.Utils;
using Snowflake.SnowConvert.Jobs.Infrastructure;
using Snowflake.SnowConvert.Jobs.Services.Git;
using Snowflake.SnowConvert.Jobs.Services.Git.Models;
using Snowflake.SnowConvert.Results;
using Spectre.Console;

namespace Snowflake.SnowConvert.Cli.Console.Formatting;

public static class ConsoleExtensions
{
	public static bool TryShowVersion(this IAnsiConsole console, string[] args)
	{
		if (args.Length != 1 || !IsVersionFlag(args[0]))
		{
			return false;
		}
		console.ShowVersionPanel();
		return true;
	}

	public static void ShowVersionPanel(this IAnsiConsole console)
	{
		AppVersionInfo versionInfo = new VersionInfoProvider().GetVersionInfo();
		Table table = ConsoleFormatters.CreateTable();
		table.Title("SnowConvert AI CLI Information");
		table.AddColumns("Component", "Version");
		table.AddRow("Application", versionInfo.AppVersion);
		table.AddRow("SQL Conversion Core", versionInfo.SqlConversionCoreVersion);
		table.AddRow("Support", "snowconvert-support@snowflake.com");
		console.Write(table);
	}

	public static void ShowTerms(this IAnsiConsole console)
	{
		Panel renderable = new Panel(new Markup(TermsConditionsContent.GetText()))
		{
			Header = new PanelHeader(" Terms and conditions [dim](v3.0.0)[/] ", Justify.Left),
			Border = BoxBorder.Rounded,
			BorderStyle = new Style(Color.Teal),
			Expand = true,
			Padding = new Padding(2, 1, 2, 1)
		};
		console.Write(renderable);
	}

	public static void Status(this IAnsiConsole console, string message)
	{
		console.MarkupLine(ConsoleFormatters.Highlight(message));
	}

	public static void DimLine(this IAnsiConsole console, string message)
	{
		console.MarkupLine(ConsoleFormatters.Dim(message));
	}

	public static void Success(this IAnsiConsole console, string message)
	{
		console.MarkupLine("[bold green]✓ " + message.EscapeMarkup() + "[/]");
	}

	public static void Warning(this IAnsiConsole console, string message)
	{
		console.MarkupLine("[yellow]⚠ " + message.EscapeMarkup() + "[/]");
	}

	public static void Error(this IAnsiConsole console, string message)
	{
		console.MarkupLine("[red]✗ " + message.EscapeMarkup() + "[/]");
	}

	public static void InfoLine(this IAnsiConsole console, string label, string value)
	{
		console.MarkupLine("[bold]" + label.EscapeMarkup() + ":[/] " + value.EscapeMarkup());
	}

	public static void Header(this IAnsiConsole console, string title)
	{
		Rule renderable = new Rule("[bold teal]" + title.EscapeMarkup() + "[/]")
		{
			Style = Style.Parse("teal"),
			Justification = Justify.Left
		};
		console.Write(renderable);
		console.WriteLine();
	}

	public static void Spacing(this IAnsiConsole console, int count = 1)
	{
		for (int i = 0; i < count; i++)
		{
			console.WriteLine();
		}
	}

	public static void Separator(this IAnsiConsole console)
	{
		console.MarkupLine("[dim]━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━[/]");
	}

	public static bool ConfirmRequired(this IAnsiConsole console, string prompt)
	{
		TextPrompt<bool> prompt2 = new TextPrompt<bool>(ConsoleFormatters.Bold(prompt)).AddChoice(choice: true).AddChoice(choice: false).WithConverter((bool choice) => (!choice) ? "n" : "y")
			.ChoicesStyle(new Style(Color.Silver));
		return console.Prompt(prompt2);
	}

	public static void WarningPanel(this IAnsiConsole console, string message, string? suggestion)
	{
		string content = "[yellow]⚠ " + message.EscapeMarkup() + "[/]" + ((suggestion != null) ? ("\n\n[dim]Suggestion:[/] " + suggestion.EscapeMarkup()) : "");
		Panel renderable = ConsoleFormatters.CreatePanel("Warning", content, Color.Yellow);
		console.Write(renderable);
		console.WriteLine();
	}

	public static void ErrorPanel(this IAnsiConsole console, string errorMessage, string? title = null)
	{
		string headerTitle = "Error" + ((!string.IsNullOrWhiteSpace(title)) ? (": " + title) : string.Empty);
		string content = "[red]✗ " + errorMessage.EscapeMarkup() + "[/]";
		WriteErrorPanel(console, content, headerTitle);
	}

	public static void ErrorPanel(this IAnsiConsole console, Error error, string? title = null)
	{
		string headerTitle = "Error" + ((!string.IsNullOrWhiteSpace(title)) ? (": " + title) : string.Empty);
		string text = error.GetSuggestion(SuggestionContext.Cli) ?? error.GetSuggestion();
		string text2 = ((error.Category == ErrorCategory.Internal) ? ("\n\n" + ConsoleFormatters.Dim("Need help? Contact:") + " snowconvert-support@snowflake.com") : "");
		string content = ConsoleFormatters.ErrorColor("✗ " + error.Message) + "\n\n" + ((text != null) ? (ConsoleFormatters.Highlight("Suggestion:") + " " + text.EscapeMarkup() + "\n\n") : "") + ConsoleFormatters.Dim("Error Code:") + " " + error.Code + ((error.Context.Count > 0) ? ("\n\n" + ConsoleFormatters.Dim("Details:") + "\n" + FormatErrorContext(error.Context)) : "") + text2;
		WriteErrorPanel(console, content, headerTitle);
	}

	private static void WriteErrorPanel(IAnsiConsole console, string content, string headerTitle)
	{
		Panel renderable = ConsoleFormatters.CreatePanel(headerTitle, content, Color.Red);
		console.Write(renderable);
		console.WriteLine();
	}

	private static string FormatErrorContext(IReadOnlyDictionary<string, object> context)
	{
		return string.Join("\n", context.Select<KeyValuePair<string, object>, string>((KeyValuePair<string, object> kvp) => $"  [dim]{kvp.Key.EscapeMarkup()}:[/] [default]{kvp.Value?.ToString()?.EscapeMarkup() ?? ""}[/]"));
	}

	public static void NextSteps(this IAnsiConsole console, params string[] steps)
	{
		console.WriteLine();
		console.MarkupLine("[bold teal]Next Steps:[/]");
		for (int i = 0; i < steps.Length; i++)
		{
			console.MarkupLine("  " + ConsoleFormatters.Highlight($"{i + 1}.") + " " + steps[i].EscapeMarkup());
		}
	}

	public static void DisplayGitScopeStatus(this IAnsiConsole console, IGitScope scope, GitStrategy strategy)
	{
		if (strategy.FlowType == GitFlowType.None || scope is NoOpGitScope)
		{
			return;
		}
		if (scope.IsCompleted)
		{
			console.WriteLine();
			console.MarkupLine(ConsoleFormatters.Dim("Git:"));
			string text = scope.BaselineBranch ?? "current branch";
			console.MarkupLine(ConsoleFormatters.Dim("  ✓ Committed to '" + text + "'"));
			if (strategy.FlowType == GitFlowType.VendorBranchUpdate && scope.OriginalBranch != null)
			{
				console.MarkupLine(ConsoleFormatters.Dim("  ✓ Merged into '" + scope.OriginalBranch + "'"));
			}
		}
		else if (scope.HasMergeInProgress)
		{
			console.WarningPanel("Merge has conflicts that require manual resolution.", "Run 'git status' to see conflicts, resolve them, then 'git add . && git commit'. To abort: 'git merge --abort'");
		}
		else if (scope.HasPendingChanges)
		{
			console.WarningPanel("Git transaction incomplete. Uncommitted changes remain.", "Run 'git status' to review. To save: 'git stash'. To discard ALL uncommitted changes (not just this operation): 'git reset --hard'");
		}
	}

	public static void DisplayLicenseInformation(this IAnsiConsole console, ILicenseModel licenseModel)
	{
		Table table = ConsoleFormatters.CreateTable().AddColumn(new TableColumn(string.Empty)).AddColumn(new TableColumn(string.Empty).RightAligned());
		table.ShowHeaders = false;
		table.ShowRowSeparators = false;
		HasTableBorderExtensions.NoBorder(table);
		table.AddRow("Created by:", licenseModel.CreatedBy ?? "N/A");
		table.AddRow("Issued at:", licenseModel.DateIssued.ToString("M/d/yyyy h:mm:ss tt") ?? "N/A");
		table.AddRow("Expires at:", licenseModel.EndDate.ToString("M/d/yyyy h:mm:ss tt") ?? "N/A");
		Panel renderable = HasBoxBorderExtensions.RoundedBorder(new Panel(table).Header(ConsoleFormatters.Bold("License information")));
		console.Write(renderable);
	}

	private static bool IsVersionFlag(string arg)
	{
		if (arg == "-v" || arg == "--version")
		{
			return true;
		}
		return false;
	}
}
