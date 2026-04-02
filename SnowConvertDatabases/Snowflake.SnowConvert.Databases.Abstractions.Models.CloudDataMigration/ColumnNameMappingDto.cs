using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Databases.Abstractions.Models.CloudDataMigration;

public class ColumnNameMappingDto
{
	[JsonProperty(PropertyName = "sourceName", Required = Required.Always)]
	public required string SourceName { get; set; }

	[JsonProperty(PropertyName = "targetName", Required = Required.Always)]
	public required string TargetName { get; set; }
}
