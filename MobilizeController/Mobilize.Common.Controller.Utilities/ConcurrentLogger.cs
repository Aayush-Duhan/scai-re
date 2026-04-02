using System;
using Mobilize.Common.Utils.LoggerUtils;

namespace Mobilize.Common.Controller.Utilities;

public sealed class ConcurrentLogger : ILogger, IDisposable
{
	private ILogger internalLogger;

	private bool internalLoggerIsDisposed;

	public string LogFilePath
	{
		get
		{
			lock (LockObject)
			{
				return internalLogger.LogFilePath;
			}
		}
	}

	public object LockObject { get; } = new object();

	public event LogEventOcurredHandler LogEventOcurred;

	public ConcurrentLogger(ILogger internalLogger)
	{
		this.internalLogger = internalLogger;
		this.internalLogger.LogEventOcurred += InternalLoggerOnLogEventOccurred;
	}

	private void InternalLoggerOnLogEventOccurred(object sender, LogEventOcurredEventArgs args)
	{
		this.LogEventOcurred?.Invoke(sender, args);
	}

	public void UpdateInternalLogger(ILogger newInternalLogger)
	{
		lock (LockObject)
		{
			internalLogger.LogEventOcurred -= InternalLoggerOnLogEventOccurred;
			internalLogger = newInternalLogger;
			internalLogger.LogEventOcurred += InternalLoggerOnLogEventOccurred;
			internalLoggerIsDisposed = false;
		}
	}

	public void Dispose()
	{
		lock (LockObject)
		{
			internalLoggerIsDisposed = true;
			internalLogger.Dispose();
		}
	}

	public void LogDebug(string message, string details = null)
	{
		TryWithInternalLogger(delegate(ILogger logger)
		{
			logger.LogDebug(message, details);
		});
	}

	public void LogDebug(Exception exception, string details = null)
	{
		TryWithInternalLogger(delegate(ILogger logger)
		{
			logger.LogDebug(exception, details);
		});
	}

	public void LogInfo(string message, string details = null)
	{
		TryWithInternalLogger(delegate(ILogger logger)
		{
			logger.LogInfo(message, details);
		});
	}

	public void LogInfo(Exception exception, string details = null)
	{
		TryWithInternalLogger(delegate(ILogger logger)
		{
			logger.LogInfo(exception, details);
		});
	}

	public void LogWarning(string message, string details = null)
	{
		TryWithInternalLogger(delegate(ILogger logger)
		{
			logger.LogWarning(message, details);
		});
	}

	public void LogWarning(Exception exception, string details = null)
	{
		TryWithInternalLogger(delegate(ILogger logger)
		{
			logger.LogWarning(exception, details);
		});
	}

	public void LogError(string message, string details = null)
	{
		TryWithInternalLogger(delegate(ILogger logger)
		{
			logger.LogError(message, details);
		});
	}

	public void LogError(Exception exception, string details = null)
	{
		TryWithInternalLogger(delegate(ILogger logger)
		{
			logger.LogError(exception, details);
		});
	}

	public void LogCritical(string message, string details = null)
	{
		TryWithInternalLogger(delegate(ILogger logger)
		{
			logger.LogCritical(message, details);
		});
	}

	public void LogCritical(Exception exception, string details = null)
	{
		TryWithInternalLogger(delegate(ILogger logger)
		{
			logger.LogCritical(exception, details);
		});
	}

	public void CopyLogFile(string path)
	{
		lock (LockObject)
		{
			internalLogger.CopyLogFile(path);
		}
	}

	private void TryWithInternalLogger(Action<ILogger> loggerAction)
	{
		lock (LockObject)
		{
			if (internalLoggerIsDisposed)
			{
				return;
			}
			try
			{
				loggerAction(internalLogger);
			}
			catch
			{
			}
		}
	}
}
