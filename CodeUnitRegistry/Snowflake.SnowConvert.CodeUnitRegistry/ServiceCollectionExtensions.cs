using System;
using System.IO;
using CSnakes.Runtime;
using Microsoft.Extensions.DependencyInjection;
using Snowflake.SnowConvert.CodeUnitRegistry.Services;

namespace Snowflake.SnowConvert.CodeUnitRegistry;

public static class ServiceCollectionExtensions
{
	public const string PythonPathEnvVar = "SCAI_PYTHON_PATH";

	public const string PythonVersionEnvVar = "SCAI_PYTHON_VERSION";

	private const string DefaultPythonVersion = "3.12";

	private const string DefaultScaiDirName = ".scai";

	private const string PythonVenvSubdirectory = "python/venv";

	private const string PythonSourceSubdirectory = "python";

	public static IServiceCollection AddCodeUnitRegistryNoOp(this IServiceCollection services)
	{
		services.AddSingleton<ICodeUnitRegistryService, NoOpCodeUnitRegistryService>();
		return services;
	}

	public static IServiceCollection AddCodeUnitRegistry(this IServiceCollection services, string? applicationRoot = null, string? venvPath = null)
	{
		services.AddSingleton<ICodeUnitRegistryService, CodeUnitRegistryService>();
		string text = Path.Combine(applicationRoot ?? AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar), "python");
		if (!Directory.Exists(text))
		{
			throw new FileNotFoundException("Bundled Python sources not found at " + text);
		}
		string path = venvPath ?? GetDefaultUserVenvPath();
		IPythonEnvironmentBuilder builder = services.WithPython().WithHome(text);
		if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("SCAI_PYTHON_PATH")))
		{
			string version = Environment.GetEnvironmentVariable("SCAI_PYTHON_VERSION") ?? "3.12";
			builder.FromEnvironmentVariable("SCAI_PYTHON_PATH", version);
		}
		builder.FromRedistributable().WithVirtualEnvironment(path).WithPipInstaller();
		return services;
	}

	private static string GetDefaultUserVenvPath()
	{
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".scai", "python/venv");
	}
}
