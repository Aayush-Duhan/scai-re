using System;
using System.Collections.Generic;

namespace Mobilize.Common.TelemetryMonitor.Models;

public class TelemetryOOBEvent
{
	private const string Log = "Log";

	private const string Metric = "Metric";

	public string Name { get; set; }

	public string UUID { get; set; }

	public DateTime CreatedOn { get; set; }

	public string Type { get; set; } = "Log";

	public object Value { get; set; }

	public bool Urgent { get; set; }

	public Dictionary<string, string> Tags { get; set; } = new Dictionary<string, string>();

	public TelemetryOOBEvent(string name, int metricValue)
	{
		Name = name;
		UUID = Guid.NewGuid().ToString();
		CreatedOn = DateTime.UtcNow;
		Type = "Metric";
		Value = metricValue;
	}

	public TelemetryOOBEvent(string name, object value)
	{
		Name = name;
		UUID = Guid.NewGuid().ToString();
		CreatedOn = DateTime.UtcNow;
		Type = "Log";
		Value = value;
	}
}
