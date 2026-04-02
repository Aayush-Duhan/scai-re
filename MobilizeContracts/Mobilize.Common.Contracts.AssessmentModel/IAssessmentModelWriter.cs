using System;
using Mobilize.Common.Contracts.CodeProcessor;

namespace Mobilize.Common.Contracts.AssessmentModel;

public interface IAssessmentModelWriter : IDisposable
{
	string Path { get; }

	ICodeModelWriter CreateModelWriter(CodeProcessorDescriptor descriptor, Guid executionId);

	void AddControllerError(string errorMessage, string exceptionType, string details);

	void AddCodeProcessorError(CodeProcessorDescriptor descriptor, string errorMessage, string exceptionType, string details);

	void FinalizeControllerExecution(ExecutionStatus executionStatus);

	void FinalizeCodeProcessorExecution(CodeProcessorDescriptor descriptor, ExecutionStatus executionStatus);

	void SetLicenseId(string licenseId);
}
