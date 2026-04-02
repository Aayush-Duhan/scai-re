using System;
using System.Collections.Generic;
using System.Linq;

namespace Mobilize.Common.TelemetryMonitor.Models;

public class EventBatch : ITelemetryBatch<Event>
{
	private const long MaxSizeInBytes = 5242880L;

	private long approximateSizeInBytes;

	public Guid SessionGuid { get; set; }

	public string ProductName { get; set; }

	public string InstrumentationKey { get; set; }

	public List<Event> Events { get; set; }

	public EventBatch(Guid sessionGuid, string productName, string instrumentationKey)
	{
		SessionGuid = sessionGuid;
		ProductName = productName;
		InstrumentationKey = instrumentationKey;
		Events = new List<Event>();
		approximateSizeInBytes = 0L;
	}

	public bool TryAddEvent(Event nextEvent)
	{
		long num = CalculateApproximateSizeInBytes(nextEvent);
		if (Events.Any() && num + approximateSizeInBytes > 5242880)
		{
			return false;
		}
		approximateSizeInBytes += num;
		Events.Add(nextEvent);
		return true;
	}

	private static long CalculateApproximateSizeInBytes(Event @event)
	{
		long num = 0L;
		foreach (KeyValuePair<string, string> attribute in @event.Attributes)
		{
			if (attribute.Key != null)
			{
				num += attribute.Key.Length;
			}
			if (attribute.Value != null)
			{
				num += attribute.Value.Length;
			}
		}
		return num;
	}
}
