using System;
using Mobilize.Common.Contracts.AssessmentModel;
using Mobilize.Common.Contracts.CodeProcessor;
using Mobilize.Common.Controller.Interfaces;

namespace Mobilize.Common.Controller;

public class ControllerErrorManager
{
	private readonly Mobilize.Common.Controller.Interfaces.IControllerMonitor controllerMonitor;

	private readonly IAssessmentModelWriter assessmentModelWriter;

	private readonly object lockObject;

	private int errorCount;

	public int ErrorCount => errorCount;

	public ControllerErrorManager(Mobilize.Common.Controller.Interfaces.IControllerMonitor controllerMonitor, IAssessmentModelWriter assessmentModelWriter)
	{
		this.controllerMonitor = controllerMonitor;
		this.assessmentModelWriter = assessmentModelWriter;
		lockObject = new object();
		errorCount = 0;
	}

	public void ReportControllerError(string codeProcessorExecutionId, string message, string details = null)
	{
		ReportControllerErrorOrException(codeProcessorExecutionId, message, details);
	}

	public void ReportControllerException(string codeProcessorExecutionId, Exception exception, string details = null)
	{
		ReportControllerErrorOrException(codeProcessorExecutionId, exception.Message, details, exception);
	}

	public void ReportCodeProcessorError(string codeProcessorExecutionId, CodeProcessorDescriptor codeProcessorDescriptor, string message, string details = null)
	{
		ReportCodeProcessorErrorOrException(codeProcessorExecutionId, codeProcessorDescriptor, message, details);
	}

	public void ReportCodeProcessorException(string codeProcessorExecutionId, CodeProcessorDescriptor codeProcessorDescriptor, Exception exception, string details = null)
	{
		ReportCodeProcessorErrorOrException(codeProcessorExecutionId, codeProcessorDescriptor, exception.Message, details, exception);
	}

	private void ReportControllerErrorOrException(string codeProcessorExecutionId, string message, string details = null, Exception e = null)
	{
		lock (lockObject)
		{
			controllerMonitor.ReportErrorEvent(codeProcessorExecutionId, e, details);
			try
			{
				assessmentModelWriter.AddControllerError(message, e?.GetType().Name, details);
			}
			catch
			{
			}
			errorCount++;
		}
	}

	private void ReportCodeProcessorErrorOrException(string codeProcessorExecutionId, CodeProcessorDescriptor codeProcessorDescriptor, string message, string details = null, Exception exception = null)
	{
		lock (lockObject)
		{
			try
			{
				if (exception == null && !string.IsNullOrEmpty(message))
				{
					exception = new Exception(message);
				}
				controllerMonitor.ReportErrorEvent(codeProcessorExecutionId, exception, details);
				assessmentModelWriter.AddCodeProcessorError(codeProcessorDescriptor, message, exception?.GetType().Name, details);
				errorCount++;
			}
			catch (Exception exception2)
			{
				controllerMonitor.ReportErrorEvent(codeProcessorExecutionId, exception2, details);
				errorCount++;
			}
		}
	}
}
