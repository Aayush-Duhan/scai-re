using System;

namespace Snowflake.DataMigrator.Core.Infrastructure;

public class TableMetadataRedshift : TableMetadata
{
	public bool RequiresLoadTransformation { get; set; }

	public bool RequiresUnloadTransformation { get; set; }

	public bool IsSnowflakeCompatible { get; set; }

	public TableMetadataRedshift(string sourceDatabase, string schema, string name, long totalRows, decimal averageRowSizeInBytes, decimal totalTableSizeInMb, string? targetDatabase = null, string? targetSchema = null, string? targetName = null)
		: base(sourceDatabase, schema, name, totalRows, averageRowSizeInBytes, totalTableSizeInMb, targetDatabase, targetSchema, targetName)
	{
	}

	public TableMetadataRedshift(TableMetadataRedshift existingTableMetadata, string targetSchema, string targetName, string? targetDatabase = null)
		: base(existingTableMetadata.SourceDatabase, existingTableMetadata.Schema, existingTableMetadata.Name, existingTableMetadata.TotalRows, existingTableMetadata.AverageRowSizeInBytes, existingTableMetadata.TotalTableSizeInMb, targetDatabase, targetSchema, targetName)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(targetSchema, "targetSchema");
		ArgumentException.ThrowIfNullOrWhiteSpace(targetName, "targetName");
		RequiresUnloadTransformation = existingTableMetadata.RequiresUnloadTransformation;
		RequiresLoadTransformation = existingTableMetadata.RequiresLoadTransformation;
		IsSnowflakeCompatible = existingTableMetadata.IsSnowflakeCompatible;
		AddColumnsRange(existingTableMetadata.Columns);
	}
}
