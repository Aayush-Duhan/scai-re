using System;

namespace Mobilize.Common.Contracts.AssessmentModel.Models;

public class ExecutionError
{
	public Guid ToolExecutionId { get; set; }

	public string ErrorMessage { get; set; }

	public string ExceptionType { get; set; }

	public string Details { get; set; }

	public ExecutionError(Guid toolExecId, string errorMessage, string exceptionType, string details)
	{
		ToolExecutionId = toolExecId;
		ErrorMessage = errorMessage;
		ExceptionType = exceptionType;
		Details = details;
	}
}
