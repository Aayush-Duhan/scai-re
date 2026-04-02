using System;
using System.Collections.Generic;

namespace Snowflake.SnowConvert.Results;

internal static class ErrorRegistry
{
	private static readonly Dictionary<string, ErrorDefinition> Definitions = new Dictionary<string, ErrorDefinition>();

	internal static void Register(ErrorDefinition definition)
	{
		if (Definitions.ContainsKey(definition.Code))
		{
			throw new InvalidOperationException("Error code '" + definition.Code + "' is already registered. Each error code must be unique.");
		}
		Definitions[definition.Code] = definition;
	}

	internal static ErrorDefinition? GetDefinition(string code)
	{
		if (!Definitions.TryGetValue(code, out ErrorDefinition value))
		{
			return null;
		}
		return value;
	}

	internal static IReadOnlyCollection<ErrorDefinition> GetAll()
	{
		return Definitions.Values;
	}
}
