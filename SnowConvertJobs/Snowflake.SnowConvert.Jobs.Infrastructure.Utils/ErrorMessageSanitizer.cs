using System.Text.RegularExpressions;

namespace Snowflake.SnowConvert.Jobs.Infrastructure.Utils;

public static class ErrorMessageSanitizer
{
	private const int MaxMessageLength = 200;

	private static readonly Regex WindowsPathPattern = new Regex("[A-Za-z]:\\\\[^\\s\"']+", RegexOptions.Compiled);

	private static readonly Regex UnixPathPattern = new Regex("/(?:Users|home|var|tmp)/[^\\s\"']+", RegexOptions.Compiled);

	public static string Sanitize(string? message)
	{
		if (string.IsNullOrEmpty(message))
		{
			return string.Empty;
		}
		string input = ((message.Length > 200) ? (message.Substring(0, 200) + "...") : message);
		input = WindowsPathPattern.Replace(input, "[PATH]");
		return UnixPathPattern.Replace(input, "[PATH]");
	}
}
