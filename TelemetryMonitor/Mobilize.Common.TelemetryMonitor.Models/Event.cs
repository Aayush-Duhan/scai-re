using System;
using System.Collections.Generic;
using Mobilize.Common.TelemetryMonitor.Interfaces;

namespace Mobilize.Common.TelemetryMonitor.Models;

public class Event : IEvent
{
	public string Name { get; set; }

	public DateTime Timestamp { get; set; }

	public long SequenceNumber { get; set; }

	public Dictionary<string, string> Attributes { get; set; }

	public Event(string name, long sequenceNumber, Dictionary<string, string> attributes)
	{
		Name = name;
		Timestamp = DateTime.Now;
		SequenceNumber = sequenceNumber;
		Attributes = attributes;
	}

	public bool IsException()
	{
		return false;
	}
}
