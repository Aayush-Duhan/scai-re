using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Snowflake.SnowConvert.Jobs.Services.Telemetry.Models;

public class TelemetryErrorEvent
{
	[JsonProperty(PropertyName = "message")]
	public string Message { get; set; } = string.Empty;

	[JsonProperty(PropertyName = "error")]
	public JObject Error { get; set; } = new JObject();

	[JsonProperty(PropertyName = "tags")]
	public Dictionary<string, string> Tags { get; set; } = new Dictionary<string, string>();
}
