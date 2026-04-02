using System;
using Mobilize.Common.Utils.LoggerUtils;

namespace Mobilize.Common.TelemetryMonitor.Utils;

public sealed class RobustLogger : ILogger, IDisposable
{
	private readonly ILogger internalLogger;

	private bool disposed;

	public string LogFilePath => internalLogger.LogFilePath;

	public event LogEventOcurredHandler? LogEventOcurred;

	public RobustLogger(ILogger internalLogger)
	{
		this.internalLogger = internalLogger;
		this.internalLogger.LogEventOcurred += delegate(object sender, LogEventOcurredEventArgs args)
		{
			this.LogEventOcurred?.Invoke(sender, args);
		};
	}

	public void Dispose()
	{
		if (!disposed)
		{
			disposed = true;
			internalLogger.Dispose();
		}
	}

	public void LogDebug(string message, string? details = null)
	{
		TryWithInternalLogger(delegate(ILogger logger)
		{
			logger.LogDebug(message, details);
		});
	}

	public void LogDebug(Exception exception, string? details = null)
	{
		TryWithInternalLogger(delegate(ILogger logger)
		{
			logger.LogDebug(exception, details);
		});
	}

	public void LogInfo(string message, string? details = null)
	{
		TryWithInternalLogger(delegate(ILogger logger)
		{
			logger.LogInfo(message, details);
		});
	}

	public void LogInfo(Exception exception, string? details = null)
	{
		TryWithInternalLogger(delegate(ILogger logger)
		{
			logger.LogInfo(exception, details);
		});
	}

	public void LogWarning(string message, string? details = null)
	{
		TryWithInternalLogger(delegate(ILogger logger)
		{
			logger.LogWarning(message, details);
		});
	}

	public void LogWarning(Exception exception, string? details = null)
	{
		TryWithInternalLogger(delegate(ILogger logger)
		{
			logger.LogWarning(exception, details);
		});
	}

	public void LogError(string message, string? details = null)
	{
		TryWithInternalLogger(delegate(ILogger logger)
		{
			logger.LogError(message, details);
		});
	}

	public void LogError(Exception exception, string? details = null)
	{
		TryWithInternalLogger(delegate(ILogger logger)
		{
			logger.LogError(exception, details);
		});
	}

	public void LogCritical(string message, string? details = null)
	{
		TryWithInternalLogger(delegate(ILogger logger)
		{
			logger.LogCritical(message, details);
		});
	}

	public void LogCritical(Exception exception, string? details = null)
	{
		TryWithInternalLogger(delegate(ILogger logger)
		{
			logger.LogCritical(exception, details);
		});
	}

	public void CopyLogFile(string path)
	{
		TryWithInternalLogger(delegate(ILogger logger)
		{
			logger.CopyLogFile(path);
		});
	}

	private void TryWithInternalLogger(Action<ILogger> action)
	{
		if (disposed)
		{
			return;
		}
		try
		{
			action(internalLogger);
		}
		catch
		{
		}
	}
}
