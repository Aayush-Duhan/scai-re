using System;
using System.Collections.Generic;
using System.IO;
using Mobilize.Common.Contracts.CodeProcessor;
using Mobilize.Common.Controller.Extensions;
using Mobilize.Common.Controller.Utilities;
using Mobilize.Common.Utils.LoggerUtils;

namespace Mobilize.Common.Controller;

public class LoggerManager
{
	private readonly ControllerSettings settings;

	private readonly LogEventOcurredHandler codeProcessorHandler;

	private readonly IDictionary<ILogger, WorkerMetadata> loggersToLoggerMetadata;

	public LoggerManager(ControllerSettings settings, LogEventOcurredHandler codeProcessorErrorHandler)
	{
		this.settings = settings;
		codeProcessorHandler = codeProcessorErrorHandler;
		loggersToLoggerMetadata = new Dictionary<ILogger, WorkerMetadata>();
	}

	public WorkerMetadata GetMetadataOfWorkerAssociatedToLogger(ILogger logger)
	{
		loggersToLoggerMetadata.TryGetValue(logger, out var value);
		return value;
	}

	public ILogger CreateAndInitializeLoggerForCodeProcessor(ICodeProcessorWorker codeProcessorWorker, string codeProcessorExecutionId, string logOutputDirectory)
	{
		string creationTimeStamp;
		ILogger logger = CreateLoggerAndWriteSessionId(codeProcessorWorker.Name, logOutputDirectory, out creationTimeStamp);
		loggersToLoggerMetadata.Add(logger, new WorkerMetadata(codeProcessorExecutionId, creationTimeStamp, codeProcessorWorker));
		logger.LogDebug("Execution id: " + codeProcessorExecutionId);
		logger.LogEventOcurred += codeProcessorHandler;
		return logger;
	}

	public ILogger CreateAndInitializeLoggerForController()
	{
		string text = "Controller";
		string loggerDirectoryOutputPath = Path.Combine(settings.PathForSessionData, "Logs", text);
		string creationTimeStamp;
		ILogger logger = CreateLoggerAndWriteSessionId(text, loggerDirectoryOutputPath, out creationTimeStamp);
		if (logger != null)
		{
			string name = settings.CodeProcessorProduct.Name;
			string version = settings.CodeProcessorProduct.GetVersion();
			logger.LogDebug("Code Processor information: Name :" + name + ", Version: " + version);
		}
		return logger;
	}

	private ILogger CreateLoggerAndWriteSessionId(string toolName, string loggerDirectoryOutputPath, out string creationTimeStamp)
	{
		creationTimeStamp = DateTime.Now.ToString("yyyyMMdd.HHmmss");
		string path = $"{toolName}-Log-{creationTimeStamp}.log";
		try
		{
			if (!Directory.Exists(loggerDirectoryOutputPath))
			{
				Directory.CreateDirectory(loggerDirectoryOutputPath);
			}
			Logger obj = (settings.LogConfiguration.MinimumConsoleLevel.HasValue ? new Logger(Path.Combine(loggerDirectoryOutputPath, path), autoFlush: true, settings.LogConfiguration.MinimumEventRaisingLevel, settings.LogConfiguration.MinimumConsoleLevel.Value, settings.LogConfiguration.AddTimestampToLogEntries) : new Logger(Path.Combine(loggerDirectoryOutputPath, path), autoFlush: true, settings.LogConfiguration.MinimumEventRaisingLevel, settings.LogConfiguration.AddTimestampToLogEntries));
			obj.LogDebug($"Session id: {settings.SessionId.ToString()}");
			return obj;
		}
		catch (UnauthorizedAccessException)
		{
			string pathUntilFolderName = FileSystemManager.GetPathUntilFolderName(loggerDirectoryOutputPath, "Snowflake Inc");
			Console.Error.WriteLine("sessionDataDirectoryNoAvailable:" + pathUntilFolderName);
		}
		return null;
	}
}
