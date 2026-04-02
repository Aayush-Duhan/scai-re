namespace Snowflake.DataMigrator.Core.Infrastructure;

public static class SqlServerIdentifierHelper
{
	public static string SanitizeIdentifier(string identifier)
	{
		if (identifier.StartsWith("[") && identifier.EndsWith("]"))
		{
			return identifier;
		}
		return "[" + identifier + "]";
	}

	public static string RemoveSurroundingBrackets(string identifier)
	{
		if (identifier.StartsWith("[") && identifier.EndsWith("]"))
		{
			return identifier.Substring(1, identifier.Length - 1 - 1);
		}
		return identifier;
	}
}
