using System;

namespace Mobilize.Common.Contracts.CodeProcessor;

[Serializable]
public class ExecutionStatus
{
	public FinalResult FinalResult { get; }

	public Exception exceptionReport { get; }

	public ExecutionStatus(FinalResult finalResult, Exception exceptionReport = null)
	{
		FinalResult = finalResult;
		this.exceptionReport = exceptionReport;
	}
}
