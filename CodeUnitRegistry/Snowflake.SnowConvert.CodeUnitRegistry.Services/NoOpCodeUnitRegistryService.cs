using System.Collections.Generic;
using System.Linq;
using Snowflake.SnowConvert.CodeUnitRegistry.Models;

namespace Snowflake.SnowConvert.CodeUnitRegistry.Services;

public class NoOpCodeUnitRegistryService : ICodeUnitRegistryService
{
	public CodeUnitResult UpsertStateDocument(string projectRoot, CodeUnitStateData input)
	{
		return new CodeUnitResult
		{
			Success = true
		};
	}

	public IReadOnlyList<CodeUnitResult> UpsertStateDocumentBatch(string projectRoot, IReadOnlyList<CodeUnitStateData> input)
	{
		return input.Select((CodeUnitStateData _) => new CodeUnitResult
		{
			Success = true
		}).ToList();
	}

	public CodeUnitResult LoadCodeUnit(string projectRoot, string codeUnitId)
	{
		return new CodeUnitResult
		{
			Success = false,
			Error = "State management is not enabled. Register CodeUnitRegistryService to enable."
		};
	}

	public string GetSummaryJson(string projectRoot)
	{
		return "{}";
	}
}
