using System;
using System.Collections.Generic;
using System.Linq;
using Snowflake.DataMigrator.Core.Infrastructure;

namespace Snowflake.DataMigrator.Core.Extraction.SqlServer;

public class SqlServerColumnCastingProvider : IColumnCastingProvider
{
	private static readonly Dictionary<string, Func<string, string>> _castingRules = new Dictionary<string, Func<string, string>> { 
	{
		"datetimeoffset",
		(string columnName) => "CAST(" + SqlServerIdentifierHelper.SanitizeIdentifier(columnName) + " AS DATETIME) AS " + SqlServerIdentifierHelper.SanitizeIdentifier(columnName)
	} };

	public List<string> GetCastExpressions(IReadOnlyCollection<ColumnMetadata> columns)
	{
		Func<string, string> value;
		return (from ColumnMetadataSqlServer c in columns
			orderby c.OrdinalPosition
			select (!_castingRules.TryGetValue(c.SourceType, out value)) ? SqlServerIdentifierHelper.SanitizeIdentifier(c.Name) : value(c.Name)).ToList();
	}
}
