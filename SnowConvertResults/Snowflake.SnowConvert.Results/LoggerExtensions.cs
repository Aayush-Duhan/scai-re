using Microsoft.Extensions.Logging;

namespace Snowflake.SnowConvert.Results;

public static class LoggerExtensions
{
	public static void LogError(this ILogger logger, Error error)
	{
		var (message, args) = error.ToStructuredLog();
		logger.LogError(message, args);
	}

	public static void LogWarning(this ILogger logger, Error error)
	{
		var (message, args) = error.ToStructuredLog();
		logger.LogWarning(message, args);
	}
}
