using System.Collections.Generic;
using System.Linq;
using Snowflake.DataMigrator.Core.AliasMapping;
using Snowflake.DataMigrator.Core.Infrastructure;

namespace Snowflake.DataMigrator.Core.Extraction.Redshift;

public class RedshiftLoadColumnCastingProvider : IColumnCastingProvider
{
	public List<string> GetCastExpressions(IReadOnlyCollection<ColumnMetadata> columns)
	{
		List<string> list = new List<string>();
		list.AddRange(from ColumnMetadataRedshift col in columns
			orderby col.OrdinalPosition
			select GetColumnString(col.Name, col.SourceType));
		return list;
	}

	private string GetColumnString(string columnName, string dataType)
	{
		string text = SnowflakeIdentifierHelper.NormalizeIdentifierPreservingCase(columnName);
		return RedshiftAliasMapping.GetSourceTypeName(dataType.ToLower()) switch
		{
			"varbyte" => "HEX_DECODE_BINARY($1:" + text + ") AS " + text, 
			"geometry" => "ST_GEOMETRYFROMWKB(HEX_DECODE_BINARY($1:" + text + ")) AS " + text, 
			"geography" => "TO_GEOGRAPHY(ST_GEOMETRYFROMWKB(HEX_DECODE_BINARY($1:" + text + "))) AS " + text, 
			_ => "$1:" + text, 
		};
	}
}
