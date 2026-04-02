using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;

[JsonConverter(typeof(StringEnumConverter))]
public enum JobErrorKind
{
	[JsonProperty("jobNotFound")]
	JobNotFound,
	[JsonProperty("jobNotCompleted")]
	JobNotCompleted,
	[JsonProperty("jobFailed")]
	JobFailed,
	[JsonProperty("invalidJobId")]
	InvalidJobId,
	[JsonProperty("connection")]
	Connection,
	[JsonProperty("authentication")]
	Authentication,
	[JsonProperty("configuration")]
	Configuration,
	[JsonProperty("internal")]
	Internal,
	[JsonProperty("timeout")]
	Timeout,
	[JsonProperty("unexpected")]
	Unexpected
}
