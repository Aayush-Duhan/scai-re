using System;
using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Databases.Abstractions.Models.CloudDataMigration;

public class TableMigrationConfigDto
{
	[JsonProperty(PropertyName = "source", Required = Required.Always)]
	public TableIdentifierDto? Source { get; set; }

	[JsonProperty(PropertyName = "target", Required = Required.Always)]
	public TableIdentifierDto? Target { get; set; }

	[JsonProperty(PropertyName = "columnNamesToPartitionBy", Required = Required.Always)]
	public string[]? ColumnNamesToPartitionBy { get; set; } = Array.Empty<string>();

	[JsonProperty(PropertyName = "columnNameMappings")]
	public ColumnNameMappingDto[] ColumnNameMappings { get; set; } = Array.Empty<ColumnNameMappingDto>();

	[JsonProperty(PropertyName = "columnTypeMappings")]
	public ColumnTypeMappingDto[]? ColumnTypeMappings { get; set; } = Array.Empty<ColumnTypeMappingDto>();

	[JsonProperty(PropertyName = "excludedColumnNames")]
	public string[]? ExcludedColumnNames { get; set; } = Array.Empty<string>();

	[JsonProperty(PropertyName = "whereClauseCriteria")]
	public string? WhereClauseCriteria { get; set; }
}
