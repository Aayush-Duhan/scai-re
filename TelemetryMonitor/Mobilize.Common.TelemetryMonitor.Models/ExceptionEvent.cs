using System;
using System.Collections.Generic;
using Mobilize.Common.TelemetryMonitor.Interfaces;

namespace Mobilize.Common.TelemetryMonitor.Models;

public class ExceptionEvent : IEvent
{
	public Exception Exception { get; set; }

	public DateTime Timestamp { get; set; }

	public long SequenceNumber { get; set; }

	public Dictionary<string, string> Attributes { get; set; }

	public ExceptionEvent(Exception exception, long sequenceNumber, Dictionary<string, string> attributes)
	{
		Exception = exception;
		Timestamp = DateTime.Now;
		SequenceNumber = sequenceNumber;
		Attributes = attributes;
	}

	public bool IsException()
	{
		return true;
	}
}
