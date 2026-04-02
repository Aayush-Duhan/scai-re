using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Mobilize.Common.Controller.Interfaces;
using Mobilize.Common.Utils.LoggerUtils;

namespace Mobilize.Common.Controller.Initialization;

public class InitializationManager
{
	private readonly Dictionary<string, string> initializationResults;

	private readonly ILogger logger;

	private readonly HashSet<string> tasksToStoreParameters = new HashSet<string> { "ConversionStatusUpdateTask" };

	private Task initializationTask;

	public InitializationManager(ILogger logger)
	{
		this.logger = logger;
		initializationResults = new Dictionary<string, string>();
	}

	public void StartAsyncInitialization(ICollection<IInitializationTask> initializationTasks)
	{
		initializationTask = Task.Run(async delegate
		{
			await RunAllInitializationTasks(initializationTasks);
		});
	}

	public void WaitForInitializationCompletion(int timeoutMilliseconds = 15000)
	{
		if (initializationTask == null)
		{
			return;
		}
		try
		{
			logger?.LogInfo("Waiting for initialization tasks to complete...");
			if (!initializationTask.Wait(timeoutMilliseconds))
			{
				logger?.LogWarning($"Initialization tasks did not complete within {timeoutMilliseconds}ms timeout");
			}
			else if (initializationTask.IsFaulted)
			{
				Exception exception = initializationTask.Exception?.GetBaseException() ?? initializationTask.Exception;
				logger?.LogError(exception, "Initialization tasks completed with errors");
			}
			else
			{
				logger?.LogInfo("Initialization tasks completed successfully.");
			}
		}
		catch (Exception exception2)
		{
			logger?.LogError(exception2, "An unexpected exception occurred while waiting for initialization tasks");
		}
	}

	public void ApplyInitializationResults(IDictionary<string, string> additionalParameters)
	{
		lock (initializationResults)
		{
			foreach (KeyValuePair<string, string> initializationResult in initializationResults)
			{
				additionalParameters[initializationResult.Key] = initializationResult.Value;
			}
		}
	}

	private async Task<bool> RunAllInitializationTasks(ICollection<IInitializationTask> initializationTasks)
	{
		if (initializationTasks == null || initializationTasks.Count == 0)
		{
			logger?.LogInfo("No initialization tasks to run");
			return true;
		}
		int completedTasks = 0;
		int totalTasks = initializationTasks.Count;
		bool overallSuccess = true;
		Action<string, string> resultCallback = delegate(string key, string value)
		{
			lock (initializationResults)
			{
				initializationResults[key] = value;
				logger?.LogDebug("Stored initialization result: " + key + " = " + value);
			}
		};
		foreach (IInitializationTask initializationTask in initializationTasks)
		{
			string taskName = initializationTask.Name;
			try
			{
				ILogger obj = logger;
				if (obj != null)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 3);
					defaultInterpolatedStringHandler.AppendLiteral("Starting initialization task: ");
					defaultInterpolatedStringHandler.AppendFormatted(taskName);
					defaultInterpolatedStringHandler.AppendLiteral(" (");
					int num = completedTasks + 1;
					completedTasks = num;
					defaultInterpolatedStringHandler.AppendFormatted(num);
					defaultInterpolatedStringHandler.AppendLiteral("/");
					defaultInterpolatedStringHandler.AppendFormatted(totalTasks);
					defaultInterpolatedStringHandler.AppendLiteral(")");
					obj.LogInfo(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				Action<string, string> resultCallback2 = (ShouldStoreParametersForTask(taskName) ? resultCallback : null);
				if (!(await initializationTask.InitializeAsync(resultCallback2)))
				{
					logger?.LogError("Initialization task " + taskName + " failed to complete");
					overallSuccess = false;
				}
				else
				{
					logger?.LogInfo("Initialization task " + taskName + " completed successfully");
				}
			}
			catch (Exception exception)
			{
				logger?.LogError(exception, "An exception occurred while running initialization task " + taskName);
				overallSuccess = false;
			}
		}
		return overallSuccess;
	}

	private bool ShouldStoreParametersForTask(string taskName)
	{
		return tasksToStoreParameters.Contains(taskName);
	}
}
