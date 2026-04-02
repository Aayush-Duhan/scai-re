using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using Mobilize.Common.Contracts.CodeProcessor;

namespace Snowflake.SnowConvertDesktop.Common.Wrappers;

[Serializable]
[ExcludeFromCodeCoverage]
public class ScopeValidationResultWrapper : IScopeValidationResult
{
	public string Json { get; }

	public bool AllValidationsPassed { get; }

	public ScopeValidationResultWrapper(IScopeValidationResult result)
	{
		Json = result.GetScopeValidationResultsAsJson();
		AllValidationsPassed = result.AllValidationsPassed;
	}

	[JsonConstructor]
	public ScopeValidationResultWrapper(string json, bool allValidationsPassed)
	{
		Json = json;
		AllValidationsPassed = allValidationsPassed;
	}

	public string GetScopeValidationResultsAsJson()
	{
		return Json;
	}
}
