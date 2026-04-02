using System;

namespace Snowflake.DataMigrator.Core.Infrastructure.Dtos;

public class TableDataMigrationProgressDto
{
	public string SourceDatabase { get; }

	public string SourceTableName { get; }

	public string SourceSchemaName { get; }

	public string TargetDatabase { get; }

	public string TargetTableName { get; }

	public string TargetSchemaName { get; }

	public long SourceTableRows { get; }

	public long MigratedTableRows { get; }

	public string? ErrorMessage { get; }

	public bool IsTableMigrated { get; }

	public decimal TableSizeInMb { get; }

	public TableDataMigrationProgressDto(string sourceDatabase, string sourceTableName, string sourceSchemaName, string targetDatabase = "", string targetTableName = "", string targetSchemaName = "", long migratedTableRows = 0L, bool isTableMigrated = false, string? errorMessage = null, long sourceTableRows = 0L, decimal tableSizeInMb = 0m)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(sourceTableName, "sourceTableName");
		ArgumentException.ThrowIfNullOrWhiteSpace(sourceSchemaName, "sourceSchemaName");
		ArgumentException.ThrowIfNullOrWhiteSpace(sourceDatabase, "sourceDatabase");
		SourceDatabase = sourceDatabase;
		SourceTableName = sourceTableName;
		SourceSchemaName = sourceSchemaName;
		TargetDatabase = targetDatabase ?? sourceDatabase;
		TargetTableName = targetTableName;
		TargetSchemaName = targetSchemaName;
		ArgumentOutOfRangeException.ThrowIfLessThan(sourceTableRows, 0L, "sourceTableRows");
		SourceTableRows = sourceTableRows;
		ArgumentOutOfRangeException.ThrowIfLessThan(migratedTableRows, 0L, "migratedTableRows");
		MigratedTableRows = migratedTableRows;
		ErrorMessage = errorMessage;
		IsTableMigrated = isTableMigrated;
		TableSizeInMb = tableSizeInMb;
	}

	public override bool Equals(object? obj)
	{
		if (obj is TableDataMigrationProgressDto other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(SourceTableName, SourceSchemaName, TargetTableName, TargetSchemaName, MigratedTableRows, SourceTableRows, IsTableMigrated, ErrorMessage);
	}

	private bool Equals(TableDataMigrationProgressDto other)
	{
		if (SourceSchemaName.Equals(other.SourceSchemaName) && SourceTableName.Equals(other.SourceTableName) && TargetSchemaName.Equals(other.TargetSchemaName) && TargetTableName.Equals(other.TargetTableName) && (ErrorMessage ?? string.Empty).Equals(other.ErrorMessage ?? string.Empty, StringComparison.OrdinalIgnoreCase) && SourceTableRows == other.SourceTableRows && MigratedTableRows == other.MigratedTableRows)
		{
			return IsTableMigrated == other.IsTableMigrated;
		}
		return false;
	}
}
