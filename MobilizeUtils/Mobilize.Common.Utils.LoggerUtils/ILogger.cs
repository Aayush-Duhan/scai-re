using System;

namespace Mobilize.Common.Utils.LoggerUtils;

public interface ILogger : IDisposable
{
	string LogFilePath { get; }

	event LogEventOcurredHandler LogEventOcurred;

	void LogDebug(string message, string details = null);

	void LogDebug(Exception exception, string details = null);

	void LogInfo(string message, string details = null);

	void LogInfo(Exception exception, string details = null);

	void LogWarning(string message, string details = null);

	void LogWarning(Exception exception, string details = null);

	void LogError(string message, string details = null);

	void LogError(Exception exception, string details = null);

	void LogCritical(string message, string details = null);

	void LogCritical(Exception exception, string details = null);

	void CopyLogFile(string path);
}
