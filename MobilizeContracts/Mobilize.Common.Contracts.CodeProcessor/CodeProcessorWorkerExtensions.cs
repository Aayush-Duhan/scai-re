using System;
using System.Reflection;

namespace Mobilize.Common.Contracts.CodeProcessor;

public static class CodeProcessorWorkerExtensions
{
	public static CodeProcessorDescriptor GetDescriptor(this ICodeProcessorWorker codeProcessorWorker)
	{
		return new CodeProcessorDescriptor
		{
			Name = codeProcessorWorker.Name,
			Version = codeProcessorWorker.GetVersion(),
			AssemblyName = codeProcessorWorker.GetAssemblyName()
		};
	}

	public static string GetVersion(this ICodeProcessorWorker codeProcessorWorker)
	{
		try
		{
			return (Assembly.GetAssembly(codeProcessorWorker.GetType())?.GetName().Version)?.ToString();
		}
		catch (Exception)
		{
			return string.Empty;
		}
	}

	public static string GetAssemblyName(this ICodeProcessorWorker codeProcessorWorker)
	{
		try
		{
			return Assembly.GetAssembly(codeProcessorWorker.GetType())?.GetName().ToString() ?? string.Empty;
		}
		catch (Exception)
		{
			return string.Empty;
		}
	}
}
