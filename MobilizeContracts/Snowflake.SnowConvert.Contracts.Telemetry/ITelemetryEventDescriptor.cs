using System.Collections.Generic;

namespace Snowflake.SnowConvert.Contracts.Telemetry;

public interface ITelemetryEventDescriptor
{
	string Message { get; }

	Dictionary<string, string> Properties { get; }

	event TelemetryTriggeredEventHandler TelemetryTriggered;

	void UpdateState(string message, Dictionary<string, string> properties);

	void UpdateState(string message);
}
