using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Snowflake.SnowConvert.Databases.Abstractions;

[JsonConverter(typeof(StringEnumConverter))]
public enum SourceDialect
{
	[EnumMember(Value = "Unknown")]
	Unknown,
	[EnumMember(Value = "Oracle")]
	Oracle,
	[EnumMember(Value = "Teradata")]
	Teradata,
	[EnumMember(Value = "SqlServer")]
	SqlServer,
	[EnumMember(Value = "BigQuery")]
	BigQuery,
	[EnumMember(Value = "Redshift")]
	Redshift,
	[EnumMember(Value = "Greenplum")]
	Greenplum,
	[EnumMember(Value = "Sybase")]
	Sybase,
	[EnumMember(Value = "Postgresql")]
	Postgresql,
	[EnumMember(Value = "Netezza")]
	Netezza,
	[EnumMember(Value = "Databricks")]
	Databricks,
	[EnumMember(Value = "Spark")]
	Spark,
	[EnumMember(Value = "Vertica")]
	Vertica,
	[EnumMember(Value = "Hive")]
	Hive,
	[EnumMember(Value = "Db2")]
	Db2
}
