using System;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Databases.Abstractions.Models;
using Snowflake.SnowConvert.Databases.Abstractions.Queries;
using Snowflake.SnowConvert.Databases.Core.Identifiers;
using Snowflake.SnowConvert.Databases.Core.Operations;

namespace Snowflake.SnowConvert.Databases.SqlServer.Operations;

public class SqlServerObjectDefinitionOperations : DefaultObjectDefinitionOperations
{
	public SqlServerObjectDefinitionOperations(IQueryProvider queryProvider, IExecutorProvider executorProvider, ILogger<SqlServerObjectDefinitionOperations> logger)
		: base(queryProvider, executorProvider, logger)
	{
	}

	public override bool SupportsObjectType(TopLevelObjectType objectType)
	{
		return objectType switch
		{
			TopLevelObjectType.Database => true, 
			TopLevelObjectType.Schema => true, 
			TopLevelObjectType.Table => true, 
			TopLevelObjectType.View => true, 
			TopLevelObjectType.MaterializedView => false, 
			TopLevelObjectType.Procedure => true, 
			TopLevelObjectType.Function => true, 
			TopLevelObjectType.Sequence => true, 
			TopLevelObjectType.TableType => true, 
			TopLevelObjectType.Trigger => true, 
			TopLevelObjectType.UdfHelper => false, 
			TopLevelObjectType.Other => false, 
			_ => false, 
		};
	}

	public override string FormatDdlStatement(string ddlStatement, ObjectSelector objectSelector)
	{
		if (string.IsNullOrEmpty(ddlStatement))
		{
			return ddlStatement;
		}
		string text = NormalizeLineEndings(ddlStatement, objectSelector.ObjectType);
		string text2 = ExtractCreateStatement(text);
		if (text2 == null)
		{
			return text;
		}
		string newValue = NormalizeIdentifiersInCreateStatement(text2, objectSelector);
		return text.Replace(text2, newValue);
	}

	private static string NormalizeLineEndings(string ddlStatement, TopLevelObjectType objectType)
	{
		return ddlStatement.Trim().Replace("\r\n", "\n").Replace("\r", "\n");
	}

	private static string? ExtractCreateStatement(string ddlStatement)
	{
		string[] array = ddlStatement.Split('\n');
		foreach (string text in array)
		{
			string text2 = text.TrimStart();
			if (!text2.StartsWith("--") && text2.StartsWith("CREATE", StringComparison.OrdinalIgnoreCase))
			{
				return text;
			}
		}
		return null;
	}

	private string NormalizeIdentifiersInCreateStatement(string createStatement, ObjectSelector objectSelector)
	{
		string text = createStatement;
		string text2 = SqlServerIdentifiers.NormalizeIdentifierPart(objectSelector.ObjectName);
		string text3 = "\"" + objectSelector.ObjectName + "\"";
		text = ((!text.Contains(text3)) ? ReplaceIdentifierInStatement(text, objectSelector.ObjectName, text2) : ReplaceIdentifierInStatement(text, text3, text2));
		if (!string.IsNullOrEmpty(objectSelector.ParentSchema))
		{
			string text4 = SqlServerIdentifiers.NormalizeIdentifierPart(objectSelector.ParentSchema);
			string pattern = "\\b" + Regex.Escape(objectSelector.ParentSchema) + "\\b";
			text = (Regex.IsMatch(text, pattern, RegexOptions.IgnoreCase) ? ReplaceIdentifierInStatement(text, objectSelector.ParentSchema, text4) : ReplaceIdentifierInStatement(text, objectSelector.ObjectName, text4 + "." + text2));
		}
		return text;
	}

	private static string ReplaceIdentifierInStatement(string statement, string originalIdentifier, string normalizedIdentifier)
	{
		string pattern = "\\[" + Regex.Escape(originalIdentifier) + "\\]";
		string text = Regex.Replace(statement, pattern, normalizedIdentifier, RegexOptions.IgnoreCase);
		if (text != statement)
		{
			return text;
		}
		if (originalIdentifier.StartsWith('"') && originalIdentifier.EndsWith('"'))
		{
			string pattern2 = Regex.Escape(originalIdentifier);
			string text2 = Regex.Replace(statement, pattern2, normalizedIdentifier, RegexOptions.IgnoreCase);
			if (text2 != statement)
			{
				return text2;
			}
		}
		string pattern3 = "\\b" + Regex.Escape(originalIdentifier) + "\\b";
		if (normalizedIdentifier.StartsWith('[') && normalizedIdentifier.EndsWith(']'))
		{
			string pattern4 = "\\[" + Regex.Escape(originalIdentifier) + "\\]";
			if (Regex.IsMatch(statement, pattern4, RegexOptions.IgnoreCase))
			{
				return statement;
			}
		}
		return Regex.Replace(statement, pattern3, normalizedIdentifier, RegexOptions.IgnoreCase);
	}
}
