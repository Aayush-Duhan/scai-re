using System;
using System.Collections.Generic;
using System.Text.Json;
using Snowflake.SnowConvert.CodeUnitRegistry.Models;

namespace Snowflake.SnowConvert.CodeUnitRegistry.Services;

public class CodeUnitRegistryService : ICodeUnitRegistryService
{
	private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
	{
		PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
	};

	public CodeUnitRegistryService(IServiceProvider serviceProvider)
	{
	}

	public CodeUnitResult UpsertStateDocument(string projectRoot, CodeUnitStateData input)
	{
		JsonSerializer.Serialize(input, JsonOptions);
		throw new NotImplementedException();
	}

	public IReadOnlyList<CodeUnitResult> UpsertStateDocumentBatch(string projectRoot, IReadOnlyList<CodeUnitStateData> input)
	{
		JsonSerializer.Serialize(input, JsonOptions);
		throw new NotImplementedException();
	}

	public CodeUnitResult LoadCodeUnit(string projectRoot, string codeUnitId)
	{
		throw new NotImplementedException();
	}

	public string GetSummaryJson(string projectRoot)
	{
		throw new NotImplementedException();
	}
}
