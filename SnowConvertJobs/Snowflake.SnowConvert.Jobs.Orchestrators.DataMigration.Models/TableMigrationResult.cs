using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.DataMigration.Models;

public class TableMigrationResult
{
	[JsonProperty(PropertyName = "objectName", Required = Required.Always)]
	public string ObjectName { get; set; } = string.Empty;

	[JsonProperty(PropertyName = "sourceDatabase", Required = Required.Always)]
	public string SourceDatabase { get; set; } = string.Empty;

	[JsonProperty(PropertyName = "targetDatabase", Required = Required.Always)]
	public string TargetDatabase { get; set; } = string.Empty;

	[JsonProperty(PropertyName = "sourceSchemaName", Required = Required.Always)]
	public string SourceSchemaName { get; set; } = string.Empty;

	[JsonProperty(PropertyName = "targetSchemaName", Required = Required.Always)]
	public string TargetSchemaName { get; set; } = string.Empty;

	[JsonProperty(PropertyName = "sourceTableName", Required = Required.Always)]
	public string SourceTableName { get; set; } = string.Empty;

	[JsonProperty(PropertyName = "targetTableName", Required = Required.Always)]
	public string TargetTableName { get; set; } = string.Empty;

	[JsonProperty(PropertyName = "sourceTableRows", Required = Required.Always)]
	public long SourceTableRows { get; set; }

	[JsonProperty(PropertyName = "migratedTableRows", Required = Required.Always)]
	public long MigratedTableRows { get; set; }

	[JsonProperty(PropertyName = "migrated", Required = Required.Always)]
	public required bool Migrated { get; set; }

	[JsonProperty(PropertyName = "rowsMigrated", Required = Required.Always)]
	public long RowsMigrated { get; set; }

	[JsonProperty(PropertyName = "dataSizeBytes", Required = Required.Always)]
	public long DataSizeBytes { get; set; }

	[JsonProperty(PropertyName = "errorMessage", NullValueHandling = NullValueHandling.Ignore)]
	public string? ErrorMessage { get; set; }
}
