using System;
using System.Diagnostics.CodeAnalysis;
using Mobilize.Common.Utils.LoggerUtils;

namespace Mobilize.Common.TelemetryMonitor.Utils;

[ExcludeFromCodeCoverage]
public class NullLogger : ILogger, IDisposable
{
	private bool disposedValue;

	public string LogFilePath => string.Empty;

	public event LogEventOcurredHandler LogEventOcurred;

	public void CopyLogFile(string path)
	{
	}

	public void LogCritical(string message, string details = null)
	{
	}

	public void LogCritical(Exception exception, string details = null)
	{
	}

	public void LogDebug(string message, string details = null)
	{
	}

	public void LogDebug(Exception exception, string details = null)
	{
	}

	public void LogError(string message, string details = null)
	{
	}

	public void LogError(Exception exception, string details = null)
	{
	}

	public void LogInfo(string message, string details = null)
	{
	}

	public void LogInfo(Exception exception, string details = null)
	{
	}

	public void LogWarning(string message, string details = null)
	{
	}

	public void LogWarning(Exception exception, string details = null)
	{
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!disposedValue)
		{
			disposedValue = true;
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
