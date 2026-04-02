using System;
using Mobilize.Common.TelemetryMonitor.Interfaces;

namespace Mobilize.Common.TelemetryMonitor.TelemetryProcessor;

public class TelemetryDataItem<T> where T : IEvent
{
	public int Id { get; set; }

	public int CurrentRetries { get; set; }

	public string Uuid { get; set; } = Guid.NewGuid().ToString();

	public T TelemetryData { get; set; }

	public ItemStatus Status { get; set; }

	public ItemType EventType { get; set; }

	public string ProductName { get; set; }

	public string SessionId { get; set; }

	public string InstrumentationKey { get; set; }

	public TelemetryDataItem(T telemetryData, string productName, string sessionId)
		: this(telemetryData, productName, sessionId, string.Empty)
	{
	}

	public TelemetryDataItem(T telemetryData, string productName, string sessionId, string instrumentationKey)
	{
		TelemetryData = telemetryData;
		EventType = ((!TelemetryData.IsException()) ? ItemType.EventTypeNormal : ItemType.EventTypeException);
		ProductName = productName;
		SessionId = sessionId;
		InstrumentationKey = instrumentationKey;
	}
}
