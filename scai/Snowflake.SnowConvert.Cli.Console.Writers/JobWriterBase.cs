using System;
using Snowflake.SnowConvert.Cli.Console.Formatting;
using Spectre.Console;

namespace Snowflake.SnowConvert.Cli.Console.Writers;

public abstract class JobWriterBase
{
	protected const int DefaultStatusTextWidth = 50;

	protected const int DefaultMaxTextLength = 45;

	protected readonly IAnsiConsole Console;

	protected DateTime? JobStartTime;

	public abstract string JobTitle { get; }

	public virtual bool SupportsProgressBar => true;

	protected JobWriterBase(IAnsiConsole console)
	{
		Console = console;
	}

	protected void InitializeJob()
	{
		JobStartTime = DateTime.UtcNow;
		WriteHeader();
	}

	protected void WriteHeader()
	{
		Console.Spacing();
		Console.Header("SnowConvert AI CLI - " + JobTitle);
	}

	protected void WriteCompletionHeader(int errorCount)
	{
		if (errorCount > 0)
		{
			Console.Warning($"{JobTitle} completed with {errorCount} error(s).");
		}
		else
		{
			Console.Success(JobTitle + " completed successfully!");
		}
		Console.Spacing();
	}

	protected void WriteCompletionMessage(int errorCount)
	{
		if (errorCount > 0)
		{
			Console.Warning($"{JobTitle} completed with {errorCount} error(s).");
		}
		else
		{
			Console.Success(JobTitle + " completed successfully!");
		}
		Console.Spacing();
	}

	protected TimeSpan GetElapsedTime()
	{
		if (!JobStartTime.HasValue)
		{
			return TimeSpan.Zero;
		}
		return DateTime.UtcNow - JobStartTime.Value;
	}

	protected string FormatProgressLine(string statusText, int statusWidth = 50)
	{
		string text = ConsoleFormatters.FormatElapsedTime(GetElapsedTime());
		return $"{ConsoleFormatters.SuccessColor(statusText.PadRight(statusWidth))} {ConsoleFormatters.Dim("|")} {ConsoleFormatters.WarningColor(text)}";
	}

	protected string FormatProgressLineWithMetric(string statusText, string additionalMetric, int statusWidth = 50)
	{
		string text = ConsoleFormatters.FormatElapsedTime(GetElapsedTime());
		return $"{ConsoleFormatters.SuccessColor(statusText.PadRight(statusWidth))} {ConsoleFormatters.Dim("|")} {ConsoleFormatters.Highlight(additionalMetric)} {ConsoleFormatters.Dim("|")} {ConsoleFormatters.WarningColor(text)}";
	}

	protected static string FormatCurrentAction(string? currentAction, string defaultText, int maxLength = 45)
	{
		if (string.IsNullOrEmpty(currentAction))
		{
			return defaultText;
		}
		return ConsoleFormatters.TruncateText(currentAction, maxLength);
	}
}
