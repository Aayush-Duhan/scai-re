using System.Collections.Generic;
using System.Linq;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Databases.Abstractions.Models;

namespace Snowflake.SnowConvert.Databases.Core.Identifiers;

public static class SqlIdentifiers
{
	public static string GetFullyQualifiedName(ObjectSelector selector, DbType dbType)
	{
		string text = selector.ParentDatabase;
		string text2 = selector.ParentSchema;
		string text3 = selector.ObjectName;
		if (dbType == DbType.SqlServer)
		{
			text = (string.IsNullOrEmpty(text) ? text : SqlServerIdentifiers.NormalizeIdentifierPart(text));
			text2 = (string.IsNullOrEmpty(text2) ? text2 : SqlServerIdentifiers.NormalizeIdentifierPart(text2));
			text3 = SqlServerIdentifiers.NormalizeIdentifierPart(text3);
		}
		if (IsFunctionOrProcedure(selector.ObjectType))
		{
			string text4 = string.Join(",", selector.Parameters);
			text3 = text3 + "(" + text4 + ")";
		}
		return selector.ObjectType switch
		{
			TopLevelObjectType.Database => text3, 
			TopLevelObjectType.Schema => BuildQualifiedName(text, text3), 
			_ => BuildSchemaLevelQualifiedName(text, text2, text3), 
		};
	}

	private static string BuildQualifiedName(params string?[] parts)
	{
		IEnumerable<string> values = parts.Where((string part) => !string.IsNullOrEmpty(part));
		return string.Join(".", values);
	}

	private static string BuildSchemaLevelQualifiedName(string? database, string? schema, string objectName)
	{
		if (string.IsNullOrEmpty(schema))
		{
			return objectName;
		}
		return BuildQualifiedName(database, schema, objectName);
	}

	private static bool IsFunctionOrProcedure(TopLevelObjectType objectType)
	{
		if (objectType != TopLevelObjectType.Function)
		{
			return objectType == TopLevelObjectType.Procedure;
		}
		return true;
	}
}
