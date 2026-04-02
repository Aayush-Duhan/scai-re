using System.Diagnostics.CodeAnalysis;
using Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common;
using Snowflake.SnowConvert.Jobs.Orchestrators.CodeExtraction.Models;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.CodeExtraction;

[ExcludeFromCodeCoverage]
public class CodeExtractionServer : JobServerBase<CodeExtractionOptions, CodeExtractionResult, CodeExtractionStateData>
{
	public override string Prefix => "codeExtraction";

	public CodeExtractionServer(ICodeExtractionOrchestrator codeExtractionOrchestrator)
		: base((IJobOrchestrator<CodeExtractionOptions, CodeExtractionResult, CodeExtractionStateData>)codeExtractionOrchestrator)
	{
	}
}
