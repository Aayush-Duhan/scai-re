using System;
using System.Collections.Generic;

namespace Mobilize.Common.Contracts.CodeProcessor;

[Serializable]
public class CodeProcessorExecutionResult
{
	public string CodeProcessorWorkerName { get; }

	public ExecutionStatus ExecutionStatus { get; }

	public Dictionary<string, string> CustomResultDetails { get; }

	public CodeProcessorExecutionResult(ICodeProcessorWorker executedCodeProcessorWorker, ExecutionStatus executionStatus, Dictionary<string, string> customResultDetails = null)
	{
		CodeProcessorWorkerName = executedCodeProcessorWorker.Name;
		ExecutionStatus = executionStatus;
		CustomResultDetails = customResultDetails ?? new Dictionary<string, string>();
	}

	public CodeProcessorExecutionResult(string executedCodeProcessorWorkerName, ExecutionStatus executionStatus, Dictionary<string, string> customResultDetails = null)
	{
		CodeProcessorWorkerName = executedCodeProcessorWorkerName;
		ExecutionStatus = executionStatus;
		CustomResultDetails = customResultDetails ?? new Dictionary<string, string>();
	}
}
