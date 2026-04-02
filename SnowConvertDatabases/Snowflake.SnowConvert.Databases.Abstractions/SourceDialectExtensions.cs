using System;
using System.Collections.Generic;
using System.Linq;

namespace Snowflake.SnowConvert.Databases.Abstractions;

public static class SourceDialectExtensions
{
	private static readonly Lazy<List<string>> _allDialects = new Lazy<List<string>>(() => (from d in Enum.GetValues<SourceDialect>()
		select d.ToString()).ToList());

	public static List<string> AllDialects => _allDialects.Value;

	public static SourceDialect? ParseDialect(string input)
	{
		string text = input.ToLower().Replace(" ", "");
		if (Enum.TryParse<SourceDialect>(text, ignoreCase: true, out var result))
		{
			return result;
		}
		return text switch
		{
			"azuresynapse" => SourceDialect.SqlServer, 
			"googlebigquery" => SourceDialect.BigQuery, 
			"amazonredshift" => SourceDialect.Redshift, 
			"databrickssql" => SourceDialect.Databricks, 
			"sparksql" => SourceDialect.Spark, 
			_ => null, 
		};
	}

	public static DbType? ToDbType(this SourceDialect dialect)
	{
		return dialect switch
		{
			SourceDialect.SqlServer => DbType.SqlServer, 
			SourceDialect.Redshift => DbType.Redshift, 
			_ => null, 
		};
	}
}
