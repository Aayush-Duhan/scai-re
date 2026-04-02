using System;
using System.Reflection;
using Mobilize.Common.Contracts.AssessmentModel.Enums;
using Mobilize.Common.Contracts.CodeProcessor;
using Mobilize.Common.Contracts.Controller;

namespace Mobilize.Common.Contracts.AssessmentModel.Models;

public class ToolExecution
{
	public Guid ExecutionId { get; set; }

	public string ToolName { get; set; }

	public string ToolVersion { get; set; }

	public string AssemblyName { get; set; }

	public string LogFile { get; set; }

	public ExecutionStatus Status { get; set; }

	public DateTime StartTimeStamp { get; set; }

	public DateTime EndTimeStamp { get; set; }

	public ICodeModelWriter Model { get; set; }

	public ToolKind Kind { get; set; }

	public string SystemName { get; set; }

	public ToolExecution(IController tool)
	{
		ExecutionId = tool.SessionId;
		ToolName = tool.GetType().Name;
		AssemblyName name = tool.GetType().Assembly.GetName();
		AssemblyName = name.Name;
		ToolVersion = name.Version.ToString();
		Kind = ToolKind.Controller;
		SystemName = Environment.MachineName;
	}

	public ToolExecution(CodeProcessorDescriptor descriptor, Guid executionId)
	{
		ExecutionId = executionId;
		ToolName = descriptor.Name;
		AssemblyName = descriptor.AssemblyName;
		ToolVersion = descriptor.Version;
		StartTimeStamp = DateTime.Now;
		Kind = ToolKind.CodeProcessorWorker;
		SystemName = Environment.MachineName;
	}

	public void Finalize(ExecutionStatus status)
	{
		Status = status;
		EndTimeStamp = DateTime.Now;
		Model?.Dispose();
	}
}
