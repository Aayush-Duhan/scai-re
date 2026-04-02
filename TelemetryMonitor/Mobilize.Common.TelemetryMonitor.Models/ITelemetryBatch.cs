using System;
using System.Collections.Generic;

namespace Mobilize.Common.TelemetryMonitor.Models;

public interface ITelemetryBatch<TEventType>
{
	Guid SessionGuid { get; set; }

	string ProductName { get; set; }

	string InstrumentationKey { get; set; }

	List<TEventType> Events { get; set; }

	bool TryAddEvent(TEventType nextEvent);
}
