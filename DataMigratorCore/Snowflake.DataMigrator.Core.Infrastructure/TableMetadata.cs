using System;
using System.Collections.Generic;

namespace Snowflake.DataMigrator.Core.Infrastructure;

public class TableMetadata
{
	private readonly Dictionary<string, ColumnMetadata> _columnLookup = new Dictionary<string, ColumnMetadata>();

	public string Schema { get; }

	public string Name { get; }

	public string SourceDatabase { get; }

	public string TargetSchema { get; }

	public string TargetName { get; }

	public long TotalRows { get; }

	public string TargetDatabase { get; }

	public decimal AverageRowSizeInBytes { get; }

	public decimal TotalTableSizeInMb { get; }

	public IReadOnlyCollection<ColumnMetadata> Columns => _columnLookup.Values;

	public TableMetadata(string sourceDatabase, string schema, string name, long totalRows, decimal averageRowSizeInBytes, decimal totalTableSizeInMb, string? targetDatabase = null, string? targetSchema = null, string? targetName = null)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(sourceDatabase, "sourceDatabase");
		ArgumentException.ThrowIfNullOrWhiteSpace(schema, "schema");
		ArgumentException.ThrowIfNullOrWhiteSpace(name, "name");
		SourceDatabase = sourceDatabase;
		Schema = schema;
		Name = name;
		TargetDatabase = targetDatabase ?? sourceDatabase;
		TargetSchema = targetSchema ?? Schema;
		TargetName = targetName ?? Name;
		TotalRows = totalRows;
		AverageRowSizeInBytes = averageRowSizeInBytes;
		TotalTableSizeInMb = totalTableSizeInMb;
	}

	public TableMetadata(TableMetadata existingTableMetadata, string targetSchema, string targetName, string targetDatabase)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(targetSchema, "targetSchema");
		ArgumentException.ThrowIfNullOrWhiteSpace(targetDatabase, "targetDatabase");
		ArgumentException.ThrowIfNullOrWhiteSpace(targetName, "targetName");
		Schema = existingTableMetadata.Schema;
		Name = existingTableMetadata.Name;
		SourceDatabase = existingTableMetadata.SourceDatabase;
		TargetSchema = targetSchema;
		TargetName = targetName;
		TargetDatabase = targetDatabase;
		TotalRows = existingTableMetadata.TotalRows;
		AverageRowSizeInBytes = existingTableMetadata.AverageRowSizeInBytes;
		TotalTableSizeInMb = existingTableMetadata.TotalTableSizeInMb;
		AddColumnsRange(existingTableMetadata.Columns);
	}

	public void AddColumn(ColumnMetadata columnMetadata)
	{
		if (_columnLookup.TryAdd(columnMetadata.Name, columnMetadata))
		{
			_columnLookup[columnMetadata.Name] = columnMetadata;
		}
	}

	public void AddColumnsRange(IEnumerable<ColumnMetadata> columns)
	{
		foreach (ColumnMetadata column in columns)
		{
			AddColumn(column);
		}
	}

	public ColumnMetadata? GetColumn(string columnName)
	{
		if (!_columnLookup.TryGetValue(columnName, out ColumnMetadata value))
		{
			return null;
		}
		return value;
	}

	public override string ToString()
	{
		return Schema + "." + Name;
	}
}
