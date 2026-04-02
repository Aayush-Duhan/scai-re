using System;

namespace Mobilize.Common.Utils.LoggerUtils;

public class LogEventOcurredEventArgs : EventArgs
{
	public string Message { get; }

	public Exception Exception { get; }

	public string Details { get; }

	public LogEventOcurredEventArgs(string message, string details)
	{
		Message = message;
		Exception = null;
		Details = details;
	}

	public LogEventOcurredEventArgs(Exception exception, string details)
	{
		Message = null;
		Exception = exception;
		Details = details;
	}
}
