using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Mobilize.Common.Contracts.CodeProcessor;

namespace Snowflake.SnowConvertDesktop.Common.Wrappers;

[Serializable]
public class CodeProcessorExecutionResultWrapper
{
	public string CodeProcessorWorkerName { get; set; }

	public ExecutionStatus ExecutionStatus { get; set; }

	public Dictionary<string, string> CustomResultDetails { get; set; }

	public CodeProcessorExecutionResultWrapper(CodeProcessorExecutionResult originalObject)
	{
		CodeProcessorWorkerName = originalObject.CodeProcessorWorkerName;
		ExecutionStatus = originalObject.ExecutionStatus;
		CustomResultDetails = originalObject.CustomResultDetails;
	}

	[JsonConstructor]
	public CodeProcessorExecutionResultWrapper(string codeProcessorWorkerName, ExecutionStatus executionStatus, Dictionary<string, string> customResultDetails)
	{
		CodeProcessorWorkerName = codeProcessorWorkerName;
		ExecutionStatus = executionStatus;
		CustomResultDetails = customResultDetails;
	}

	public static implicit operator CodeProcessorExecutionResult(CodeProcessorExecutionResultWrapper wrapper)
	{
		return wrapper.ToOriginalObject();
	}

	public static implicit operator CodeProcessorExecutionResultWrapper(CodeProcessorExecutionResult result)
	{
		return new CodeProcessorExecutionResultWrapper(result);
	}

	public CodeProcessorExecutionResult ToOriginalObject()
	{
		return new CodeProcessorExecutionResult(CodeProcessorWorkerName, ExecutionStatus, CustomResultDetails);
	}
}
