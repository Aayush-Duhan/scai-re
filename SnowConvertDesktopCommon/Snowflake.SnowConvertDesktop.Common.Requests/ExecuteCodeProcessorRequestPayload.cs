using System;
using Mobilize.Common.AssessmentModel.Reader;
using Mobilize.Common.AssessmentModel.Writer;
using Mobilize.Common.Contracts.AssessmentModel;
using Mobilize.Common.Contracts.AssessmentModel.Models;
using Mobilize.Common.Contracts.CodeProcessor;

namespace Snowflake.SnowConvertDesktop.Common.Requests;

[Serializable]
public class ExecuteCodeProcessorRequestPayload
{
	public Guid SessionId { get; set; }

	public string CodeModelPath { get; set; }

	public WorkerExecutionParameters WorkerExecutionParameters { get; set; }

	public ExecuteCodeProcessorRequestPayload(Guid sessionId, string codeModelPath, WorkerExecutionParameters workerExecutionParameters)
	{
		SessionId = sessionId;
		CodeModelPath = codeModelPath;
		WorkerExecutionParameters = workerExecutionParameters;
	}

	public ICodeModelReader CreateCodeModelReader()
	{
		return new CodeModelReader(CodeModelPath);
	}

	public ICodeModelWriter CreateCodeModelWriter(ICodeProcessorWorker codeProcessorWorker)
	{
		return new CodeModelWriter(new ToolExecution(codeProcessorWorker.GetDescriptor(), SessionId), CodeModelPath);
	}
}
