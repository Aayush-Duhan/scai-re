using Mobilize.Common.Contracts.AssessmentModel.Enums;

namespace Mobilize.Common.Contracts.AssessmentModel.Models;

public class AstConversionRateEntry
{
	public string NodeType { get; set; }

	public ConversionResult ConversionResult { get; set; }

	public ConversionResult? AccumulatedConversionResult { get; set; }

	public int? AccumulatedCharCount { get; set; }

	public int Occurrences { get; set; }

	public int CharCount { get; set; }

	public AstConversionRateEntry(string nodeType, ConversionResult result, int occurrences = 1, int charCount = 0, ConversionResult? accumulatedConversionResult = null, int? accumulatedCharCount = null)
	{
		NodeType = nodeType;
		ConversionResult = result;
		AccumulatedConversionResult = accumulatedConversionResult;
		AccumulatedCharCount = accumulatedCharCount;
		Occurrences = occurrences;
		CharCount = charCount;
	}
}
