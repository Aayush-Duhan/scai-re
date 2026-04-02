using Mobilize.Common.Utils.LoggerUtils;

namespace Mobilize.Common.Contracts.CodeProcessor;

public interface ICodeProcessorProduct
{
	string Name { get; }

	ILogger Logger { get; set; }

	bool RequiresLicense { get; }

	bool IsAssessmentAutomaticallyUploaded { get; set; }

	CodeDescriptor GetCodeDescriptor(string inputFolder);

	bool ValidateParameters(ProductExecutionParameters productExecutionParameters, ref string errorMessage);
}
