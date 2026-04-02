namespace Snowflake.DataMigrator.Core.Infrastructure;

public static class SnowflakeIdentifierHelper
{
	public static string NormalizeIdentifier(string identifier)
	{
		bool flag = IsUnquotedIdentifier(identifier);
		if (identifier.StartsWith('"') && identifier.EndsWith('"'))
		{
			return identifier;
		}
		if (!flag)
		{
			return "\"" + identifier + "\"";
		}
		return identifier.ToUpper();
	}

	public static string NormalizeIdentifierFromQueryResult(string identifier)
	{
		if (!IsUnquotedIdentifier(identifier) || !(identifier == identifier.ToUpperInvariant()))
		{
			return "\"" + identifier + "\"";
		}
		return identifier;
	}

	public static string NormalizeIdentifierPreservingCase(string identifier)
	{
		if (identifier.StartsWith('"') && identifier.EndsWith('"'))
		{
			return identifier;
		}
		if (!IsUnquotedIdentifier(identifier))
		{
			return "\"" + identifier + "\"";
		}
		return identifier;
	}

	public static bool IsUnquotedIdentifier(string identifier)
	{
		char c = identifier[0];
		if (!char.IsAsciiLetter(c) && c != '_')
		{
			return false;
		}
		for (int i = 1; i < identifier.Length; i++)
		{
			char c2 = identifier[i];
			if (!char.IsAsciiLetter(c2) && !char.IsAsciiDigit(c2) && c2 != '_' && c2 != '$')
			{
				return false;
			}
		}
		return true;
	}

	public static string TrimSurroundingQuotes(string input)
	{
		if (input.Length >= 2 && input.StartsWith('"') && input.EndsWith('"'))
		{
			return input.Substring(1, input.Length - 1 - 1);
		}
		return input;
	}
}
