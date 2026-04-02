using System;
using System.Collections.Generic;
using Snowflake.SnowConvert.Databases.Abstractions.Models;

namespace Snowflake.SnowConvert.Databases.Core.Queries;

public static class QueryUtils
{
	public static string CreateInClause<T>(string baseParamName, List<T> values, Dictionary<string, object> parameters)
	{
		if (values.Count == 0)
		{
			return "IN (SELECT NULL WHERE 1=0)";
		}
		List<string> list = new List<string>();
		int num = 0;
		foreach (T value in values)
		{
			string text = $"{baseParamName}{num}";
			list.Add("@" + text);
			T val = value;
			if (val == null)
			{
				throw new InvalidOperationException("Parameter value for '" + text + "' cannot be null.");
			}
			parameters[text] = val;
			num++;
		}
		return "IN (" + string.Join(", ", list) + ")";
	}

	public static void ValidateRequiredObjectName(ObjectSelector objectSelector)
	{
		ArgumentNullException.ThrowIfNull(objectSelector, "objectSelector");
		if (string.IsNullOrWhiteSpace(objectSelector.ObjectName))
		{
			throw new ArgumentException("'ObjectSelector.ObjectName' property cannot be null.", "objectSelector");
		}
	}

	public static void ValidateRequiredObjectNameAndSchema(ObjectSelector objectSelector)
	{
		ValidateRequiredObjectName(objectSelector);
		if (string.IsNullOrWhiteSpace(objectSelector.ParentSchema))
		{
			throw new ArgumentException("'ObjectSelector.ParentSchema' property cannot be null.", "objectSelector");
		}
	}
}
