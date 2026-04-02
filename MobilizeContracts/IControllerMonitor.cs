using System;
using System.Collections.Generic;
using Mobilize.Common.Contracts.CodeProcessor;
using Mobilize.Common.Contracts.Licensing;

public interface IControllerMonitor : IDisposable
{
	void ReportRequestExecutionEvent(string codeProcessorExecutionId, CodeProcessorDescriptor codeProcessorProductDescriptor);

	void ReportExecutionStartedEvent(string codeProcessorExecutionId, CodeProcessorDescriptor codeProcessorWorkerDescriptor);

	void ReportExecutionFinishedEvent(string codeProcessorExecutionId, CodeProcessorDescriptor codeProcessorWorkerDescriptor, float totalExecutionTime, ExecutionStatus executionStatus);

	void ReportLicenseValidationEvent(string codeProcessorExecutionId, string licenseKey, bool wasSuccessful, string errorMessage = null);

	void ReportLicenseDataEvent(string codeProcessorExecutionId, ILicenseModel data);

	void ReportLicenseActivationEvent(string codeProcessorExecutionId, string licenseKey, bool wasSuccessful, string errorMessage = null);

	void ReportParametersValidationEvent(string codeProcessorExecutionId, bool wasSuccessful, string requestedExecutionMode, Dictionary<string, string> additionalParameters, string errorMessage = null);

	void ReportCodeMetricsEvent(string codeProcessorExecutionId, CodeDescriptor codeDescriptor);

	void ReportErrorEvent(string codeProcessorExecutionId, Exception exception, string details = null);
}
