using System.Collections.Generic;
using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Services.Telemetry.Models;

public class TelemetryMetric
{
	[JsonProperty(PropertyName = "name")]
	public string MetricName { get; set; } = string.Empty;

	[JsonProperty(PropertyName = "value")]
	public int Value { get; set; }

	[JsonProperty(PropertyName = "tags")]
	public Dictionary<string, string> Tags { get; set; } = new Dictionary<string, string>();
}
