using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Snowflake.SnowConvert.Jobs.Services.Telemetry.Models;

public class TelemetryMessage
{
	[JsonProperty(PropertyName = "name")]
	public string EventName { get; set; } = string.Empty;

	[JsonProperty(PropertyName = "data")]
	public JObject Data { get; set; } = new JObject();

	[JsonProperty(PropertyName = "tags")]
	public Dictionary<string, string> Tags { get; set; } = new Dictionary<string, string>();
}
