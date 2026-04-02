using System.Collections.Generic;
using Snowflake.SnowConvert.Databases.Abstractions.Models;
using Snowflake.SnowConvert.Databases.Core.Identifiers;

namespace Snowflake.SnowConvert.Databases.SqlServer.Utils;

public static class SqlServerQueryUtils
{
	public static string GetSchemaQualifiedName(ObjectSelector objectSelector)
	{
		List<string> list = new List<string>();
		if (!string.IsNullOrEmpty(objectSelector.ParentSchema))
		{
			list.Add(SqlServerIdentifiers.NormalizeIdentifierPart(objectSelector.ParentSchema));
		}
		list.Add(SqlServerIdentifiers.NormalizeIdentifierPart(objectSelector.ObjectName));
		return string.Join(".", list);
	}
}
