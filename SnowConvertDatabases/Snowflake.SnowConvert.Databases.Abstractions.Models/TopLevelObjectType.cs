using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Snowflake.SnowConvert.Databases.Abstractions.Models;

[JsonConverter(typeof(StringEnumConverter))]
public enum TopLevelObjectType
{
	[EnumMember(Value = "database")]
	Database,
	[EnumMember(Value = "schema")]
	Schema,
	[EnumMember(Value = "table")]
	Table,
	[EnumMember(Value = "view")]
	View,
	[EnumMember(Value = "materialized-view")]
	MaterializedView,
	[EnumMember(Value = "function")]
	Function,
	[EnumMember(Value = "procedure")]
	Procedure,
	[EnumMember(Value = "stage")]
	Stage,
	[EnumMember(Value = "udf-helper")]
	UdfHelper,
	[EnumMember(Value = "other")]
	Other,
	[EnumMember(Value = "sequence")]
	Sequence,
	[EnumMember(Value = "table-type")]
	TableType,
	[EnumMember(Value = "trigger")]
	Trigger
}
