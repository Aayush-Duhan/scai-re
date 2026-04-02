using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using Mobilize.Common.Contracts.CodeProcessor;
using Snowflake.SnowConvertDesktop.Common.Wrappers;

namespace Snowflake.SnowConvertDesktop.Common.Responses;

[Serializable]
public class ExecuteCodeProcessorResponsePayload
{
	public bool Ok { get; set; }

	public CodeProcessorExecutionResultWrapper? CodeProcessorExecutionResult { get; set; }

	public Exception? Exception { get; set; }

	public ExecuteCodeProcessorResponsePayload(CodeProcessorExecutionResultWrapper codeProcessorExecutionResult)
	{
		Ok = true;
		CodeProcessorExecutionResult = codeProcessorExecutionResult;
		Exception = null;
	}

	public ExecuteCodeProcessorResponsePayload(Exception exception)
	{
		Ok = false;
		CodeProcessorExecutionResult = null;
		Exception = exception;
	}

	[JsonConstructor]
	public ExecuteCodeProcessorResponsePayload(bool ok, CodeProcessorExecutionResultWrapper codeProcessorExecutionResult, Exception exception)
	{
		Ok = ok;
		CodeProcessorExecutionResult = codeProcessorExecutionResult;
		Exception = exception;
	}

	public bool TryReadResult([MaybeNullWhen(false)] out CodeProcessorExecutionResult result, [MaybeNullWhen(true)] out Exception exception)
	{
		if (Ok)
		{
			result = CodeProcessorExecutionResult.ToOriginalObject();
			exception = null;
			return true;
		}
		result = null;
		exception = Exception;
		return false;
	}
}
