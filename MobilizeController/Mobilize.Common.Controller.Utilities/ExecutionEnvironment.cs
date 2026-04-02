using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Microsoft.DotNet.PlatformAbstractions;
using Mobilize.Common.Contracts.Controller;
using Mobilize.Common.Utils.LoggerUtils;

namespace Mobilize.Common.Controller.Utilities;

public class ExecutionEnvironment
{
	private readonly ILogger logger;

	public ExecutionEnvironment(ILogger logger)
	{
		this.logger = logger;
	}

	public ExecutionDataEnvironment GetExecutionEnvironmentData(Guid sessionId)
	{
		try
		{
			Assembly entryAssembly = Assembly.GetEntryAssembly();
			return ReturnExecutionDataEnvironmentFromAssembly(entryAssembly, sessionId);
		}
		catch (Exception exception)
		{
			logger.LogError(exception, "There was an exception trying to create ExecutionEnvironmentData");
			return new ExecutionDataEnvironment
			{
				SessionId = sessionId,
				EntryAssemblyName = string.Empty,
				EntryAssemblyVersion = string.Empty,
				OS = string.Empty,
				OSVersion = string.Empty,
				ControllerVersion = string.Empty
			};
		}
	}

	[ExcludeFromCodeCoverage]
	private ExecutionDataEnvironment ReturnExecutionDataEnvironmentFromAssembly(Assembly assembly, Guid sessionId)
	{
		return new ExecutionDataEnvironment
		{
			SessionId = sessionId,
			EntryAssemblyName = assembly.GetName().Name,
			EntryAssemblyVersion = (assembly.GetName().Version?.ToString() ?? string.Empty),
			OS = RuntimeEnvironment.OperatingSystemPlatform.ToString(),
			OSVersion = RuntimeEnvironment.OperatingSystemVersion,
			ControllerVersion = (GetType().Assembly.GetName().Version?.ToString() ?? string.Empty)
		};
	}
}
