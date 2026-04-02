using System;
using Mobilize.Common.Utils.LoggerUtils;

namespace Snowflake.SnowConvertDesktop.Common.Utils;

public sealed class LoggerWrapper : ILogger, IDisposable
{
	private readonly bool autoFlush;

	private readonly LogLevel minimumEventRisingLevel;

	private readonly Action disposeOriginalLogger;

	private readonly bool requiresTimestamp;

	private readonly bool writeToStandardOutput;

	private ILogger? internalLogger;

	private bool disposedValue;

	public string LogFilePath { get; }

	public event LogEventOcurredHandler? LogEventOcurred;

	public LoggerWrapper(string logFilePath, bool autoFlush, LogLevel minimumEventRisingLevel, Action disposeOriginalLogger, bool requiresTimestamp = true, bool writeToStandardOutput = false)
	{
		LogFilePath = logFilePath;
		this.autoFlush = autoFlush;
		this.minimumEventRisingLevel = minimumEventRisingLevel;
		this.disposeOriginalLogger = disposeOriginalLogger;
		this.requiresTimestamp = requiresTimestamp;
		this.writeToStandardOutput = writeToStandardOutput;
		disposedValue = false;
	}

	public void Dispose()
	{
		if (!disposedValue)
		{
			disposedValue = true;
			internalLogger?.Dispose();
		}
	}

	public void LogDebug(string message, string? details = null)
	{
		UseInternalLogger(delegate(ILogger logger)
		{
			logger.LogDebug(message, details);
		});
	}

	public void LogDebug(Exception exception, string? details = null)
	{
		UseInternalLogger(delegate(ILogger logger)
		{
			logger.LogDebug(exception, details);
		});
	}

	public void LogInfo(string message, string? details = null)
	{
		UseInternalLogger(delegate(ILogger logger)
		{
			logger.LogInfo(message, details);
		});
	}

	public void LogInfo(Exception exception, string? details = null)
	{
		UseInternalLogger(delegate(ILogger logger)
		{
			logger.LogInfo(exception, details);
		});
	}

	public void LogWarning(string message, string? details = null)
	{
		UseInternalLogger(delegate(ILogger logger)
		{
			logger.LogWarning(message, details);
		});
	}

	public void LogWarning(Exception exception, string? details = null)
	{
		UseInternalLogger(delegate(ILogger logger)
		{
			logger.LogWarning(exception, details);
		});
	}

	public void LogError(string message, string? details = null)
	{
		UseInternalLogger(delegate(ILogger logger)
		{
			logger.LogError(message, details);
		});
	}

	public void LogError(Exception exception, string? details = null)
	{
		UseInternalLogger(delegate(ILogger logger)
		{
			logger.LogError(exception, details);
		});
	}

	public void LogCritical(string message, string? details = null)
	{
		UseInternalLogger(delegate(ILogger logger)
		{
			logger.LogCritical(message, details);
		});
	}

	public void LogCritical(Exception exception, string? details = null)
	{
		UseInternalLogger(delegate(ILogger logger)
		{
			logger.LogCritical(exception, details);
		});
	}

	public void CopyLogFile(string path)
	{
		UseInternalLogger(delegate(ILogger logger)
		{
			logger.CopyLogFile(path);
		});
	}

	private void UseInternalLogger(Action<ILogger> actionWithLogger)
	{
		try
		{
			if (internalLogger == null)
			{
				disposeOriginalLogger();
				internalLogger = InitializeLogger();
			}
			actionWithLogger(internalLogger);
		}
		catch
		{
		}
	}

	private ILogger InitializeLogger()
	{
		if (writeToStandardOutput)
		{
			return new Logger(LogFilePath, autoFlush, minimumEventRisingLevel, minimumEventRisingLevel, requiresTimestamp);
		}
		return new Logger(LogFilePath, autoFlush, minimumEventRisingLevel, requiresTimestamp);
	}
}
