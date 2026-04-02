using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Databases.Abstractions.Models.CloudDataMigration;

public class ColumnTypeMappingDto
{
	[JsonProperty(PropertyName = "sourceType")]
	public string? SourceType { get; set; }

	[JsonProperty(PropertyName = "sourceColumnName")]
	public string? SourceColumnName { get; set; }

	[JsonProperty(PropertyName = "targetType", Required = Required.Always)]
	public required string TargetType { get; set; }
}
