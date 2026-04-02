using System.Collections.Generic;
using Snowflake.SnowConvert.CodeUnitRegistry.Models;

namespace Snowflake.SnowConvert.CodeUnitRegistry.Services;

public interface ICodeUnitRegistryService
{
	CodeUnitResult UpsertStateDocument(string projectRoot, CodeUnitStateData input);

	IReadOnlyList<CodeUnitResult> UpsertStateDocumentBatch(string projectRoot, IReadOnlyList<CodeUnitStateData> input);

	CodeUnitResult LoadCodeUnit(string projectRoot, string codeUnitId);

	string GetSummaryJson(string projectRoot);
}
