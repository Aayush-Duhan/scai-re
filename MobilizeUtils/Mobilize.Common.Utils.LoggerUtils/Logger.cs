using System;
using System.IO;
using System.Text;

namespace Mobilize.Common.Utils.LoggerUtils;

public class Logger : ILogger, IDisposable
{
	private readonly object lockObj;

	private readonly bool requiresTimestamp;

	private readonly bool useConsole;

	private readonly LogLevel minimumConsoleLevel;

	private readonly LogLevel minimumEventRaisingLevel;

	private StreamWriter writer;

	public string LogFilePath { get; }

	public event LogEventOcurredHandler LogEventOcurred;

	public Logger(string logFilePath, bool autoFlush, LogLevel minimumEventRaisingLevel, bool requiresTimestamp = true)
		: this(logFilePath, autoFlush, requiresTimestamp)
	{
		useConsole = false;
		this.minimumEventRaisingLevel = minimumEventRaisingLevel;
	}

	public Logger(string logFilePath, bool autoFlush, LogLevel minimumEventRaisingLevel, LogLevel minimumConsoleLevel, bool requiresTimestamp = true)
		: this(logFilePath, autoFlush, requiresTimestamp)
	{
		useConsole = true;
		this.minimumConsoleLevel = minimumConsoleLevel;
		this.minimumEventRaisingLevel = minimumEventRaisingLevel;
	}

	private Logger(string logFilePath, bool autoFlush, bool requiresTimestamp = true)
	{
		lockObj = new object();
		writer = new StreamWriter(logFilePath)
		{
			AutoFlush = autoFlush
		};
		LogFilePath = logFilePath;
		this.requiresTimestamp = requiresTimestamp;
	}

	public void LogDebug(string message, string details = null)
	{
		Log(message, LogLevel.Debug, details);
	}

	public void LogDebug(Exception exception, string details = null)
	{
		Log(exception, LogLevel.Debug, details);
	}

	public void LogInfo(string message, string details = null)
	{
		Log(message, LogLevel.Info, details);
	}

	public void LogInfo(Exception exception, string details = null)
	{
		Log(exception, LogLevel.Info, details);
	}

	public void LogWarning(string message, string details = null)
	{
		Log(message, LogLevel.Warning, details);
	}

	public void LogWarning(Exception exception, string details = null)
	{
		Log(exception, LogLevel.Warning, details);
	}

	public void LogError(string message, string details = null)
	{
		Log(message, LogLevel.Error, details);
	}

	public void LogError(Exception exception, string details = null)
	{
		Log(exception, LogLevel.Error, details);
	}

	public void LogCritical(string message, string details = null)
	{
		Log(message, LogLevel.Critical, details);
	}

	public void LogCritical(Exception exception, string details = null)
	{
		Log(exception, LogLevel.Critical, details);
	}

	public void CopyLogFile(string path)
	{
		lock (lockObj)
		{
			writer.Dispose();
			string fileName = Path.GetFileName(LogFilePath);
			File.Copy(LogFilePath, Path.Combine(path, fileName));
			writer = new StreamWriter(LogFilePath, append: true);
		}
	}

	public void Dispose()
	{
		writer.Dispose();
	}

	protected virtual string CreateExceptionMessage(Exception exception)
	{
		return exception.ToString();
	}

	private void Log(string message, LogLevel logLevel, string details = null)
	{
		lock (lockObj)
		{
			string value = CreateEntry(logLevel, message, details);
			writer.WriteLine(value);
			if (useConsole && logLevel >= minimumConsoleLevel)
			{
				WriteToConsole(logLevel, message, details);
			}
			if (logLevel >= minimumEventRaisingLevel)
			{
				this.LogEventOcurred?.Invoke(this, new LogEventOcurredEventArgs(message, details));
			}
		}
	}

	private void Log(Exception exception, LogLevel logLevel, string details = null)
	{
		lock (lockObj)
		{
			string value = CreateEntry(logLevel, CreateExceptionMessage(exception), details);
			writer.WriteLine(value);
			if (useConsole && logLevel >= minimumConsoleLevel)
			{
				WriteToConsole(logLevel, "Exception ocurred: " + exception.Message, details);
			}
			if (logLevel >= minimumEventRaisingLevel)
			{
				this.LogEventOcurred?.Invoke(this, new LogEventOcurredEventArgs(exception, details));
			}
		}
	}

	private void WriteToConsole(LogLevel logLevel, string message, string details = null)
	{
		ConsoleColor foregroundColor = Console.ForegroundColor;
		switch (logLevel)
		{
		case LogLevel.Error:
		case LogLevel.Critical:
			Console.ForegroundColor = ConsoleColor.Red;
			break;
		case LogLevel.Warning:
			Console.ForegroundColor = ConsoleColor.Yellow;
			break;
		}
		Console.WriteLine(CreateEntry(logLevel, message, details));
		Console.ForegroundColor = foregroundColor;
	}

	private string CreateEntry(LogLevel logLevel, string message, string details = null)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (requiresTimestamp)
		{
			stringBuilder.Append("[");
			stringBuilder.Append(DateTime.Now);
			stringBuilder.Append("] ");
		}
		stringBuilder.Append(logLevel.ToString());
		stringBuilder.Append(": ");
		stringBuilder.Append(message);
		if (details != null)
		{
			stringBuilder.AppendLine();
			stringBuilder.Append("Details: ");
			stringBuilder.Append(details);
		}
		return stringBuilder.ToString();
	}
}
