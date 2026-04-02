namespace Snowflake.DataMigrator.Core.Infrastructure;

public class ColumnMetadataRedshift : ColumnMetadata
{
	public int OrdinalPosition { get; }

	public ColumnMetadataRedshift(string name, string sourceType, bool isNullable, bool isPrimaryKey, int ordinalPosition)
		: base(name, sourceType, isNullable, isPrimaryKey)
	{
		OrdinalPosition = ordinalPosition;
	}
}
