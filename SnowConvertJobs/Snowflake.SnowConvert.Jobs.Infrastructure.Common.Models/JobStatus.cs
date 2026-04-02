using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;

[JsonConverter(typeof(StringEnumConverter))]
public enum JobStatus
{
	[EnumMember(Value = "PENDING")]
	Pending,
	[EnumMember(Value = "IN_PROGRESS")]
	InProgress,
	[EnumMember(Value = "FINISHED")]
	Finished,
	[EnumMember(Value = "FAILED")]
	Failed,
	[EnumMember(Value = "CANCELLED")]
	Cancelled,
	[EnumMember(Value = "DISCONNECTED")]
	Disconnected
}
