using System.Collections.Generic;
using Snowflake.DataMigrator.Core.AliasMapping;
using Snowflake.DataMigrator.Core.Infrastructure;

namespace Snowflake.DataMigrator.Core.Extraction.Redshift;

public class RedshiftUnloadColumnCastingProvider : IColumnCastingProvider
{
	public List<string> GetCastExpressions(IReadOnlyCollection<ColumnMetadata> columns)
	{
		List<string> list = new List<string>();
		foreach (ColumnMetadata column in columns)
		{
			list.Add(GetColumnString(column.Name, column.SourceType));
		}
		return list;
	}

	private string GetColumnString(string columnName, string dataType)
	{
		return RedshiftAliasMapping.GetSourceTypeName(dataType.ToLower()) switch
		{
			"varbyte" => "TO_HEX(" + columnName + ") as " + columnName, 
			"geometry" => "TO_HEX(ST_AsEWKB(" + columnName + ")) AS " + columnName, 
			"geography" => "TO_HEX(ST_AsEWKB(" + columnName + "::geometry)) AS " + columnName, 
			"time" => columnName + "::VARCHAR as " + columnName, 
			_ => columnName ?? "", 
		};
	}
}
