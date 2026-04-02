using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Snowflake.SnowConvert.Databases.Core.Identifiers;

public static class RedshiftIdentifiers
{
	private static readonly FrozenSet<string> ReservedKeywords = new string[156]
	{
		"AES128", "AES256", "ALL", "ALLOWOVERWRITE", "ANALYSE", "ANALYZE", "AND", "ANY", "ARRAY", "AS",
		"ASC", "AUTHORIZATION", "AZ64", "BACKUP", "BETWEEN", "BINARY", "BLANKSASNULL", "BOTH", "BYTEDICT", "BZIP2",
		"CASE", "CAST", "CHECK", "COLLATE", "COLUMN", "CONSTRAINT", "CREATE", "CREDENTIALS", "CROSS", "CURRENT_DATE",
		"CURRENT_TIME", "CURRENT_TIMESTAMP", "CURRENT_USER", "CURRENT_USER_ID", "DEFAULT", "DEFERRABLE", "DEFLATE", "DEFRAG", "DELTA", "DELTA32K",
		"DESC", "DISABLE", "DISTINCT", "DO", "ELSE", "EMPTYASNULL", "ENABLE", "ENCODE", "ENCRYPT", "ENCRYPTION",
		"END", "EXCEPT", "EXPLICIT", "FALSE", "FOR", "FOREIGN", "FREEZE", "FROM", "FULL", "GLOBALDICT256",
		"GLOBALDICT64K", "GRANT", "GROUP", "GZIP", "HAVING", "IDENTITY", "IGNORE", "ILIKE", "IN", "INITIALLY",
		"INNER", "INTERSECT", "INTERVAL", "INTO", "IS", "ISNULL", "JOIN", "LEADING", "LEFT", "LIKE",
		"LIMIT", "LOCALTIME", "LOCALTIMESTAMP", "LUN", "LUNS", "LZO", "LZOP", "MINUS", "MOSTLY16", "MOSTLY32",
		"MOSTLY8", "NATURAL", "NEW", "NOT", "NOTNULL", "NULL", "NULLS", "OFF", "OFFLINE", "OFFSET",
		"OID", "OLD", "ON", "ONLY", "OPEN", "OR", "ORDER", "OUTER", "OVERLAPS", "PARALLEL",
		"PARTITION", "PERCENT", "PERMISSIONS", "PIVOT", "PLACING", "PRIMARY", "RAW", "READRATIO", "RECOVER", "REFERENCES",
		"REJECTLOG", "RESORT", "RESPECT", "RESTORE", "RIGHT", "SELECT", "SESSION_USER", "SIMILAR", "SNAPSHOT", "SOME",
		"SYSDATE", "SYSTEM", "TABLE", "TAG", "TDES", "TEXT255", "TEXT32K", "THEN", "TIMESTAMP", "TO",
		"TOP", "TRAILING", "TRUE", "TRUNCATECOLUMNS", "UNION", "UNIQUE", "UNNEST", "UNPIVOT", "USER", "USING",
		"VERBOSE", "WALLET", "WHEN", "WHERE", "WITH", "WITHOUT"
	}.ToFrozenSet<string>(StringComparer.OrdinalIgnoreCase);

	public static string UnquoteIdentifierPart(string identifierPart)
	{
		if (string.IsNullOrEmpty(identifierPart))
		{
			return identifierPart;
		}
		if (!identifierPart.StartsWith('"') || !identifierPart.EndsWith('"'))
		{
			return identifierPart;
		}
		return identifierPart.Substring(1, identifierPart.Length - 1 - 1).Replace("\"\"", "\"");
	}

	public static string NormalizeIdentifierPart(string identifierPart)
	{
		if (string.IsNullOrEmpty(identifierPart))
		{
			return identifierPart;
		}
		if (identifierPart.StartsWith('"') && identifierPart.EndsWith('"'))
		{
			return identifierPart;
		}
		if (RequiresQuoting(identifierPart))
		{
			return QuoteIdentifierPart(identifierPart);
		}
		return identifierPart;
	}

	private static bool RequiresQuoting(string identifier)
	{
		if (string.IsNullOrEmpty(identifier))
		{
			return false;
		}
		if (ReservedKeywords.Contains(identifier))
		{
			return true;
		}
		if (identifier.Any(char.IsUpper))
		{
			return true;
		}
		if (identifier.Contains(' '))
		{
			return true;
		}
		foreach (char c in identifier)
		{
			if (!char.IsLetterOrDigit(c) && c != '_' && c != '$')
			{
				return true;
			}
		}
		return false;
	}

	public static string QuoteIdentifierPart(string identifierPart)
	{
		if (string.IsNullOrEmpty(identifierPart))
		{
			return identifierPart;
		}
		string text = identifierPart;
		string text2 = string.Empty;
		int num = identifierPart.IndexOf('(');
		if (num != -1 && identifierPart.IndexOf(')', num + 1) != -1)
		{
			text = identifierPart.Substring(0, num);
			int num2 = num;
			text2 = identifierPart.Substring(num2, identifierPart.Length - num2);
		}
		if (text.StartsWith('"') && text.EndsWith('"'))
		{
			return identifierPart;
		}
		return "\"" + text.Replace("\"", "\"\"") + "\"" + text2;
	}

	public static List<string> GetIdentifierParts(string identifierString)
	{
		List<string> list = new List<string>();
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		int num = 0;
		while (num < identifierString.Length)
		{
			char c = identifierString[num];
			if (c == '"')
			{
				if (flag && num + 1 < identifierString.Length && identifierString[num + 1] == '"')
				{
					stringBuilder.Append('"');
					stringBuilder.Append('"');
					num += 2;
				}
				else
				{
					stringBuilder.Append(c);
					flag = !flag;
					num++;
				}
				continue;
			}
			if (flag)
			{
				stringBuilder.Append(c);
				num++;
				continue;
			}
			if (!char.IsWhiteSpace(c))
			{
				switch (c)
				{
				case '.':
					list.Add(stringBuilder.ToString());
					stringBuilder.Clear();
					num++;
					continue;
				default:
					stringBuilder.Append(c);
					num++;
					continue;
				case '(':
					break;
				}
			}
			break;
		}
		list.Add(stringBuilder.ToString());
		return list;
	}
}
