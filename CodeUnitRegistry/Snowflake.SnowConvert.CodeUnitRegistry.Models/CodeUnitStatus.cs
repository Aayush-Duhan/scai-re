using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Snowflake.SnowConvert.CodeUnitRegistry.Models;

[JsonConverter(typeof(JsonStringEnumConverter<CodeUnitStatus>))]
public enum CodeUnitStatus
{
	[EnumMember(Value = "pending")]
	Pending,
	[EnumMember(Value = "completed")]
	Completed,
	[EnumMember(Value = "failed")]
	Failed,
	[EnumMember(Value = "excluded")]
	Excluded
}
