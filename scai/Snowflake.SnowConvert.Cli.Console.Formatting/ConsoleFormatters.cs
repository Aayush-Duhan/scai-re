using System;
using System.IO;
using Spectre.Console;

namespace Snowflake.SnowConvert.Cli.Console.Formatting;

public static class ConsoleFormatters
{
	public static Table CreateTable()
	{
		return new Table().Border(TableBorder.Rounded).BorderColor(Color.Default);
	}

	public static Grid CreateGrid()
	{
		Grid grid = new Grid();
		grid.AddColumn(new GridColumn().NoWrap());
		return grid;
	}

	public static Panel CreatePanel(string header, string content, Color? color = null)
	{
		Style style;
		if (!color.HasValue)
		{
			Decoration? decoration = Decoration.Dim;
			style = new Style(null, null, decoration);
		}
		else
		{
			style = new Style(color.Value);
		}
		Style borderStyle = style;
		string text = "[] " + header.EscapeMarkup() + " [/]";
		return new Panel(new Markup(content))
		{
			Header = new PanelHeader(text, Justify.Left),
			Border = BoxBorder.Rounded,
			BorderStyle = borderStyle,
			Expand = true
		};
	}

	public static string FormatPath(string path)
	{
		try
		{
			return Path.GetFullPath(path).EscapeMarkup();
		}
		catch
		{
			return path.EscapeMarkup();
		}
	}

	public static string GetPathInfo(string path, string filePattern = "*.sql")
	{
		try
		{
			string fullPath = Path.GetFullPath(path);
			if (Directory.Exists(fullPath))
			{
				int value = new DirectoryInfo(fullPath).GetFiles(filePattern, SearchOption.AllDirectories).Length;
				string value2 = filePattern.Replace("*.", "").ToUpper();
				return Dim($"Directory ({value} {value2} files)");
			}
			if (File.Exists(fullPath))
			{
				double value3 = (double)new FileInfo(fullPath).Length / 1024.0;
				return Dim($"File ({value3:N1} KB)");
			}
			return WarningColor("Will be created");
		}
		catch
		{
			return Dim("Unknown");
		}
	}

	public static string TruncateText(string text, int maxLength, bool ellipsisAtStart = false)
	{
		if (string.IsNullOrEmpty(text) || text.Length <= maxLength)
		{
			return text;
		}
		if (maxLength <= 3)
		{
			return "...";
		}
		if (!ellipsisAtStart)
		{
			return text.Substring(0, maxLength - 3) + "...";
		}
		int num = text.Length - (maxLength - 3);
		return "..." + text.Substring(num, text.Length - num);
	}

	public static string FormatElapsedTime(TimeSpan elapsed)
	{
		if (elapsed.TotalMinutes >= 1.0)
		{
			return $"{(int)elapsed.TotalHours:D2}:{elapsed.Minutes:D2}:{elapsed.Seconds:D2}";
		}
		return $"{elapsed.Seconds}s";
	}

	public static string ToMarkupTag(this AnsiColor color)
	{
		return "[" + color.ToString().ToLowerInvariant() + "]";
	}

	public static string Highlight(string text, AnsiColor color = AnsiColor.Teal)
	{
		return color.ToMarkupTag() + text.EscapeMarkup() + "[/]";
	}

	public static string SuccessColor(string text)
	{
		return Highlight(text, AnsiColor.Green);
	}

	public static string WarningColor(string text)
	{
		return Highlight(text, AnsiColor.Yellow);
	}

	public static string ErrorColor(string text)
	{
		return Highlight(text, AnsiColor.Red);
	}

	public static string Dim(string text)
	{
		return "[dim]" + text.EscapeMarkup() + "[/]";
	}

	public static string Bold(string text, bool noEscape = false)
	{
		return "[bold]" + (noEscape ? text : text.EscapeMarkup()) + "[/]";
	}

	public static string BoldColored(string text, AnsiColor color)
	{
		return color.ToMarkupTag() + Bold(text, noEscape: true) + "[/]";
	}

	public static string Colored(string text, AnsiColor color)
	{
		return color.ToMarkupTag() + text.EscapeMarkup() + "[/]";
	}

	public static string Hyperlink(string text, string url, AnsiColor? color = null)
	{
		string value = text.EscapeMarkup();
		if (color.HasValue)
		{
			string value2 = color.Value.ToMarkupTag();
			return $"[link={url}]{value2}{value}[/][/]";
		}
		return $"[link={url}]{value}[/]";
	}
}
