using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Databases.Abstractions.Models.CloudDataMigration;

public class CloudDataMigrationConfigDto
{
	[JsonProperty(PropertyName = "tables", Required = Required.Always)]
	public TableMigrationConfigDto[]? Tables { get; set; }

	[JsonProperty(PropertyName = "affinity")]
	public string? Affinity { get; set; }

	[JsonProperty(PropertyName = "schemaVersion")]
	public string? SchemaVersion { get; set; }

	[JsonProperty(PropertyName = "columnTypeMappings")]
	public ColumnTypeMappingDto[]? ColumnTypeMappings { get; set; }
}
