using System;

namespace Snowflake.DataMigrator.Core.Infrastructure;

public class ColumnMetadataSqlServer : ColumnMetadata
{
	public bool IsIdentity { get; }

	public bool IsUniqueIndex { get; }

	public bool IsClusterIndex { get; }

	public Type ClrType { get; }

	public int OrdinalPosition { get; }

	public int? KeyOrdinalPosition { get; }

	public ColumnMetadataSqlServer(string name, Type clrType, string sourceType, bool isNullable, bool isPrimaryKey, bool isIdentity, bool isUniqueIndex, bool isClusterIndex, int ordinalPosition, int? keyOrdinalPosition = null)
		: base(name, sourceType, isNullable, isPrimaryKey)
	{
		IsIdentity = isIdentity;
		IsUniqueIndex = isUniqueIndex;
		IsClusterIndex = isClusterIndex;
		OrdinalPosition = ordinalPosition;
		KeyOrdinalPosition = keyOrdinalPosition;
		ClrType = clrType ?? throw new ArgumentNullException("clrType");
	}

	public bool IsDeterministicSortColumn()
	{
		if (!base.IsPrimaryKey && !IsClusterIndex && !IsIdentity)
		{
			return IsUniqueIndex;
		}
		return true;
	}
}
