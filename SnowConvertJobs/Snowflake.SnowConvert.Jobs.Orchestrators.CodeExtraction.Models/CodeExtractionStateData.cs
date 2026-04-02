using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Interfaces;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.CodeExtraction.Models;

public class CodeExtractionStateData : ICloneable<CodeExtractionStateData>
{
	[JsonProperty(PropertyName = "extractedElements")]
	public required int ExtractedElements { get; set; }

	[JsonProperty(PropertyName = "failedElements")]
	public required int FailedElements { get; set; }

	[JsonProperty(PropertyName = "totalElements")]
	public required int TotalElements { get; set; }

	[ExcludeFromCodeCoverage]
	public CodeExtractionStateData Clone()
	{
		return new CodeExtractionStateData
		{
			ExtractedElements = ExtractedElements,
			FailedElements = FailedElements,
			TotalElements = TotalElements
		};
	}
}
