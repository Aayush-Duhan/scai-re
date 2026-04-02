using System.Collections.Generic;
using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;

public class JobError
{
	[JsonProperty(PropertyName = "kind", Required = Required.Always)]
	public required JobErrorKind Kind { get; set; }

	[JsonProperty(PropertyName = "message", Required = Required.Always)]
	public required string Message { get; set; }

	[JsonProperty(PropertyName = "details", NullValueHandling = NullValueHandling.Ignore)]
	public Dictionary<string, object>? Details { get; set; }
}
