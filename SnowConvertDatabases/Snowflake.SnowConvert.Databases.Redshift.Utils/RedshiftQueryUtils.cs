using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Snowflake.SnowConvert.Databases.Abstractions.Models;
using Snowflake.SnowConvert.Databases.Core.Identifiers;

namespace Snowflake.SnowConvert.Databases.Redshift.Utils;

public static class RedshiftQueryUtils
{
	public static string GetSchemaQualifiedViewObjectName(string ddlStatement, TopLevelObjectType objectType, string defaultSchema)
	{
		string pattern = ((objectType == TopLevelObjectType.MaterializedView) ? "CREATE\\s+MATERIALIZED\\s+VIEW" : "CREATE\\s+(?:OR\\s+REPLACE\\s+)?VIEW");
		Match match = Regex.Match(ddlStatement, pattern, RegexOptions.IgnoreCase);
		if (!match.Success)
		{
			return ddlStatement;
		}
		int i;
		for (i = match.Index + match.Length; i < ddlStatement.Length && char.IsWhiteSpace(ddlStatement[i]); i++)
		{
		}
		string text = ddlStatement;
		int num = i;
		List<string> identifierParts = RedshiftIdentifiers.GetIdentifierParts(text.Substring(num, text.Length - num));
		int num2 = i + identifierParts.Sum((string part) => part.Length) + (identifierParts.Count - 1);
		string text2 = identifierParts.Count switch
		{
			3 => identifierParts[1] + "." + identifierParts[2], 
			2 => identifierParts[0] + "." + identifierParts[1], 
			_ => defaultSchema + "." + identifierParts[0], 
		};
		string text3 = ddlStatement.Substring(0, i);
		text = ddlStatement;
		num = num2;
		return text3 + text2 + text.Substring(num, text.Length - num);
	}
}
