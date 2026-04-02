using System;

namespace Snowflake.DataMigrator.Core.Infrastructure;

public class ColumnMetadata
{
	public string Name { get; }

	public string SourceType { get; }

	public bool IsNullable { get; }

	public bool IsPrimaryKey { get; }

	public ColumnMetadata(string name, string sourceType, bool isNullable, bool isPrimaryKey)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			throw new ArgumentNullException("name");
		}
		if (string.IsNullOrWhiteSpace(sourceType))
		{
			throw new ArgumentNullException("sourceType");
		}
		Name = name;
		SourceType = sourceType;
		IsNullable = isNullable;
		IsPrimaryKey = isPrimaryKey;
	}

	public override string ToString()
	{
		return $"{Name} | Type: {SourceType}, Nullable: {IsNullable}, PK: {IsPrimaryKey}";
	}
}
