using System;
using System.Reflection;
using Mobilize.Common.Contracts.CodeProcessor;

namespace Mobilize.Common.Controller.Extensions;

internal static class CodeProcessorProductExtensions
{
	public static CodeProcessorDescriptor GetDescriptor(this ICodeProcessorProduct codeProcessorWorker)
	{
		return new CodeProcessorDescriptor
		{
			Name = codeProcessorWorker.Name,
			Version = codeProcessorWorker.GetVersion(),
			AssemblyName = codeProcessorWorker.GetAssemblyName()
		};
	}

	public static string GetVersion(this ICodeProcessorProduct codeProcessorWorker)
	{
		try
		{
			return Assembly.GetAssembly(codeProcessorWorker.GetType())?.GetName().Version.ToString() ?? string.Empty;
		}
		catch (Exception)
		{
			return string.Empty;
		}
	}

	public static string GetAssemblyName(this ICodeProcessorProduct codeProcessorWorker)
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
