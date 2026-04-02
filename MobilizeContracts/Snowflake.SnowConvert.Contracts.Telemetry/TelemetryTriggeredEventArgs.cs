using System;

namespace Snowflake.SnowConvert.Contracts.Telemetry;

public class TelemetryTriggeredEventArgs : EventArgs
{
	public ITelemetryEventDescriptor TelemetryEvent { get; }

	public TelemetryTriggeredEventArgs(ITelemetryEventDescriptor telemetryEvent)
	{
		TelemetryEvent = telemetryEvent;
	}
}
