using System;
using System.Collections.Generic;

namespace Snowflake.DataMigrator.Core.Analyzers;

public class SchemaTableComparer : IEqualityComparer<(string schema, string name)>
{
	private readonly StringComparer _stringComparer;

	public SchemaTableComparer(bool caseSensitive)
	{
		_stringComparer = (caseSensitive ? StringComparer.Ordinal : StringComparer.OrdinalIgnoreCase);
	}

	public bool Equals((string schema, string name) table, (string schema, string name) tableToCompare)
	{
		if (_stringComparer.Equals(table.schema, tableToCompare.schema))
		{
			return _stringComparer.Equals(table.name, tableToCompare.name);
		}
		return false;
	}

	public int GetHashCode((string schema, string name) table)
	{
		int hashCode = _stringComparer.GetHashCode(table.schema);
		int hashCode2 = _stringComparer.GetHashCode(table.name);
		return hashCode ^ hashCode2;
	}
}
