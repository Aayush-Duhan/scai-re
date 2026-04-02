using Mobilize.Common.Contracts.CodeProcessor;

namespace Mobilize.Common.Controller;

public class WorkerMetadata
{
	public string ExecutionId { get; }

	public string LoggerCreationTimestamp { get; }

	public ICodeProcessorWorker CodeProcessorWorker { get; }

	public WorkerMetadata(string executionId, string loggerCreationTimestamp, ICodeProcessorWorker codeProcessorWorker)
	{
		ExecutionId = executionId;
		LoggerCreationTimestamp = loggerCreationTimestamp;
		CodeProcessorWorker = codeProcessorWorker;
	}
}
