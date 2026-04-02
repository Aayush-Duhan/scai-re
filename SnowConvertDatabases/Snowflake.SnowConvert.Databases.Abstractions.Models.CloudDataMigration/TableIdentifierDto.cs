using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Databases.Abstractions.Models.CloudDataMigration;

public class TableIdentifierDto
{
	[JsonProperty(PropertyName = "tableName", Required = Required.Always)]
	public required string TableName { get; set; }

	[JsonProperty(PropertyName = "schemaName", Required = Required.Always)]
	public required string SchemaName { get; set; }

	[JsonProperty(PropertyName = "databaseName", Required = Required.Always)]
	public required string DatabaseName { get; set; }
}
