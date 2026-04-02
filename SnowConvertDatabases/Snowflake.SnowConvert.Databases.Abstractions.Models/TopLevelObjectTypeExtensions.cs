using System;
using System.Collections.Generic;

namespace Snowflake.SnowConvert.Databases.Abstractions.Models;

public static class TopLevelObjectTypeExtensions
{
	public static string ToJsonString(this TopLevelObjectType type)
	{
		return type switch
		{
			TopLevelObjectType.Database => "database", 
			TopLevelObjectType.Schema => "schema", 
			TopLevelObjectType.Table => "table", 
			TopLevelObjectType.View => "view", 
			TopLevelObjectType.MaterializedView => "materialized-view", 
			TopLevelObjectType.Function => "function", 
			TopLevelObjectType.Procedure => "procedure", 
			TopLevelObjectType.Stage => "stage", 
			TopLevelObjectType.UdfHelper => "udf-helper", 
			TopLevelObjectType.Other => "other", 
			TopLevelObjectType.Sequence => "sequence", 
			TopLevelObjectType.TableType => "table-type", 
			TopLevelObjectType.Trigger => "trigger", 
			_ => type.ToString().ToLowerInvariant(), 
		};
	}

	public static string ToPlural(this TopLevelObjectType type)
	{
		return type switch
		{
			TopLevelObjectType.Database => "databases", 
			TopLevelObjectType.Schema => "schemas", 
			TopLevelObjectType.Table => "tables", 
			TopLevelObjectType.View => "views", 
			TopLevelObjectType.MaterializedView => "materialized-views", 
			TopLevelObjectType.Function => "functions", 
			TopLevelObjectType.Procedure => "procedures", 
			TopLevelObjectType.Stage => "stages", 
			TopLevelObjectType.UdfHelper => "udf-helpers", 
			TopLevelObjectType.Sequence => "sequences", 
			TopLevelObjectType.TableType => "table-types", 
			TopLevelObjectType.Trigger => "triggers", 
			TopLevelObjectType.Other => "other", 
			_ => type.ToString().ToLowerInvariant() + "s", 
		};
	}

	public static bool IsCallable(this TopLevelObjectType type)
	{
		if ((uint)(type - 5) <= 1u)
		{
			return true;
		}
		return false;
	}

	public static bool TryParseObjectTypes(string input, out TopLevelObjectType[] parsedTypes, out string[] invalidTypes)
	{
		List<TopLevelObjectType> list = new List<TopLevelObjectType>();
		List<string> list2 = new List<string>();
		string[] array = input.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		foreach (string text in array)
		{
			if (Enum.TryParse<TopLevelObjectType>(text.Replace(" ", "").Replace("_", ""), ignoreCase: true, out var result))
			{
				if (!list.Contains(result))
				{
					list.Add(result);
				}
			}
			else
			{
				list2.Add(text);
			}
		}
		parsedTypes = list.ToArray();
		invalidTypes = list2.ToArray();
		return list2.Count == 0;
	}
}
