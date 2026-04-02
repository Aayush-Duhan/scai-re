using System;
using System.Collections.Generic;

namespace Snowflake.DataMigrator.Core.AliasMapping;

public static class RedshiftAliasMapping
{
	private static readonly Dictionary<string, string> TypeMapping = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		{ "time without time zone", "time" },
		{ "varbyte", "varbyte" },
		{ "binary varying", "varbyte" }
	};

	public static string GetSourceTypeName(string alias)
	{
		return TypeMapping.GetValueOrDefault(alias, alias);
	}
}
