using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Snowflake.SnowConvert.Databases.Abstractions;

[JsonConverter(typeof(StringEnumConverter))]
public enum DbType
{
	[EnumMember(Value = "Snowflake")]
	Snowflake,
	[EnumMember(Value = "SqlServer")]
	SqlServer,
	[EnumMember(Value = "Redshift")]
	Redshift
}
