using System.Collections.Generic;
using Mobilize.Common.Contracts.AssessmentModel;
using Mobilize.Common.Utils.LoggerUtils;
using Mobilize.Common.Utils.Progress;

namespace Mobilize.Common.Contracts.CodeProcessor;

public interface ICodeProcessorWorker
{
	string Name { get; }

	IEnumerable<string> SupportedExtensions { get; }

	IProgressDescriptor ProgressDescriptor { get; }

	IProgressDescriptor ScopeValidationProgressDescriptor { get; }

	ILogger Logger { get; set; }

	bool MustValidateScope { get; }

	void Cancel();

	CodeProcessorExecutionResult Execute(WorkerExecutionParameters workerExecutionParameters, ICodeModelWriter codeModelWriter, ICodeModelReader codeModelReader);

	IScopeValidationResult ValidateScope(WorkerExecutionParameters workerExecutionParameters);
}
