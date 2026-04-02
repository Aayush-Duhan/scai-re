using System;
using System.Collections.Generic;
using Mobilize.Common.Contracts.CodeProcessor;

namespace Mobilize.Common.Contracts.Controller;

public class ControllerExecutionResult
{
	public int Files { get; }

	public int Units { get; }

	public string UnitsType { get; }

	public int Errors { get; }

	public TimeSpan ExecutionTime { get; }

	public long Bytes { get; }

	public IEnumerable<CodeProcessorExecutionResult> CodeProcessorExecutionsResult { get; }

	public ControllerExecutionResult(int files, int units, string unitsType, int errors, TimeSpan executionTime, long bytes, IEnumerable<CodeProcessorExecutionResult> codeProcessorExecutionsResult)
	{
		Files = files;
		Units = units;
		UnitsType = unitsType;
		Errors = errors;
		ExecutionTime = executionTime;
		Bytes = bytes;
		CodeProcessorExecutionsResult = codeProcessorExecutionsResult;
	}
}
