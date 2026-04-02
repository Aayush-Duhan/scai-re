using System;

namespace Snowflake.DataMigrator.Core.Infrastructure;

public static class RedshiftIdentifierHelper
{
	public static string NormalizeIdentifier(string identifier)
	{
		if (string.IsNullOrWhiteSpace(identifier))
		{
			throw new ArgumentException("Identifier cannot be null, empty or whitespace.", "identifier");
		}
		if (identifier.Length > 2 && identifier.StartsWith('"') && identifier.EndsWith('"'))
		{
			return identifier;
		}
		return "\"" + identifier + "\"";
	}
}
