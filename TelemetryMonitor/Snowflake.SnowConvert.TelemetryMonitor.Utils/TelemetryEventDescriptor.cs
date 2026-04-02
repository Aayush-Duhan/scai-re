using System.Collections.Generic;
using Snowflake.SnowConvert.Contracts.Telemetry;

namespace Snowflake.SnowConvert.TelemetryMonitor.Utils;

public class TelemetryEventDescriptor : ITelemetryEventDescriptor
{
	public string Message { get; set; }

	public Dictionary<string, string> Properties { get; set; }

	public event TelemetryTriggeredEventHandler TelemetryTriggered;

	public TelemetryEventDescriptor()
	{
		Properties = new Dictionary<string, string>();
		Message = string.Empty;
	}

	public void UpdateState(string message, Dictionary<string, string> properties)
	{
		Update(message, properties);
	}

	public void UpdateState(string message)
	{
		Update(message, null);
	}

	private void Update(string? message, Dictionary<string, string>? properties)
	{
		if (message != null)
		{
			Message = message;
		}
		if (properties != null)
		{
			Properties = properties;
		}
		this.TelemetryTriggered?.Invoke(this, new TelemetryTriggeredEventArgs(this));
	}
}
