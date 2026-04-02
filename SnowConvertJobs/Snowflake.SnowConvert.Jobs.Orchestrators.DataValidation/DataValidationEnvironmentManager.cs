using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Jobs.Infrastructure.Utils;
using Snowflake.SnowConvert.Jobs.Orchestrators.DataValidation.Exceptions;
using Snowflake.SnowConvert.Jobs.Orchestrators.DataValidation.Interfaces;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.DataValidation;

public class DataValidationEnvironmentManager(ILogger<DataValidationEnvironmentManager> logger) : IDataValidationEnvironmentManager
{
	private const int SuccessfulExitCode = 0;

	public const string DataValidationExecutableName = "snowflake-data-validation";

	public const string PythonUnbufferedOptionKey = "PYTHONUNBUFFERED";

	public const string PythonUnbufferedOptionEnabledValue = "1";

	private const string SnowflakeConfigDirectoryName = "Snowflake Inc";

	private const string ApplicationName = "SnowConvertDesktop";

	private const string PythonEnvName = "migrations-data-validation";

	public string PythonEnvironmentBasePath => Path.Combine(GetDotConfigDirectoryPath(), "Snowflake Inc", "SnowConvertDesktop", "migrations-data-validation");

	public async Task SetupPythonEnvironmentAsync()
	{
		_ = 2;
		try
		{
			string pythonEnvironmentBasePath = PythonEnvironmentBasePath;
			Directory.CreateDirectory(pythonEnvironmentBasePath);
			string pythonExecutable = GetPythonExecutablePath(pythonEnvironmentBasePath);
			if (!File.Exists(pythonExecutable))
			{
				await CreatePythonVenv(pythonEnvironmentBasePath);
			}
			logger.LogInformation("Using Python executable at {pythonExecutable}", pythonExecutable);
			await UpgradePip(pythonExecutable);
			await InstallDataValidationPackage(pythonExecutable);
		}
		catch (Exception exception)
		{
			logger.LogError(exception, "Error setting up Python Environment for Data Validation jobs");
			throw;
		}
	}

	private async Task UpgradePip(string pythonVenvExecutable)
	{
		logger.LogInformation("Upgrading pip in the Python virtual environment, using {pythonVenvExecutable}", pythonVenvExecutable);
		ShellProcess process = new ShellProcess(pythonVenvExecutable, new List<string>(5) { "-m", "pip", "install", "--upgrade", "pip" }, null, new Dictionary<string, string> { ["PYTHONUNBUFFERED"] = "1" }, sendNullOutput: true);
		logger.LogDebug("Executing command: {command}", process.GetProcessStartInfoAsString());
		process.Start();
		process.HandleStandardOutput(delegate(object _, DataReceivedEventArgs args)
		{
			logger.LogDebug("[Upgrade pip | stdout] {message}", args.Data);
		});
		process.HandleStandardError(delegate(object _, DataReceivedEventArgs args)
		{
			logger.LogDebug("[Upgrade pip | stderr] {message}", args.Data);
		});
		int num = await process.WaitForExitAsync();
		if (num != 0)
		{
			throw CreateExceptionDueToCommandExecution("Failed to upgrade pip for virtual Python environment at " + pythonVenvExecutable, process.GetProcessStartInfoAsString(), num);
		}
	}

	private async Task InstallDataValidationPackage(string pythonVenvExecutable)
	{
		logger.LogInformation("Installing/Upgrading snowflake-data-validation package in the Python virtual environment, using {pythonVenvExecutable}", pythonVenvExecutable);
		ShellProcess process = new ShellProcess(pythonVenvExecutable, new List<string>(5) { "-m", "pip", "install", "--upgrade", "snowflake-data-validation[all]" }, null, new Dictionary<string, string> { ["PYTHONUNBUFFERED"] = "1" }, sendNullOutput: true);
		logger.LogDebug("Executing command: {command}", process.GetProcessStartInfoAsString());
		process.Start();
		process.HandleStandardOutput(delegate(object _, DataReceivedEventArgs args)
		{
			logger.LogDebug("[Install/upgrade snowflake-data-validation | stdout] {message}", args.Data);
		});
		process.HandleStandardError(delegate(object _, DataReceivedEventArgs args)
		{
			logger.LogDebug("[Install/upgrade snowflake-data-validation | stderr] {message}", args.Data);
		});
		int num = await process.WaitForExitAsync();
		if (num != 0)
		{
			throw CreateExceptionDueToCommandExecution("Failure during installation of snowflake-data-validation package failed at virtual environment: " + PythonEnvironmentBasePath, process.GetProcessStartInfoAsString(), num);
		}
	}

	private static string GetDotConfigDirectoryPath()
	{
		if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".config");
		}
		string reference = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
		return Path.Combine(new ReadOnlySpan<string>(in reference));
	}

	private async Task CreatePythonVenv(string pythonEnvPath)
	{
		logger.LogInformation("Creating Python virtual environment at {pythonEnvPath}", pythonEnvPath);
		ShellProcess process = new ShellProcess("python", new List<string>(3) { "-m", "venv", pythonEnvPath }, null, null, sendNullOutput: true);
		logger.LogDebug("Executing command: {command}", process.GetProcessStartInfoAsString());
		process.Start();
		process.HandleStandardOutput(delegate(object _, DataReceivedEventArgs args)
		{
			logger.LogDebug("[Create venv | stdout] {message}", args.Data);
		});
		process.HandleStandardError(delegate(object _, DataReceivedEventArgs args)
		{
			logger.LogDebug("[Create venv | stderr] {message}", args.Data);
		});
		int num = await process.WaitForExitAsync();
		if (num != 0)
		{
			throw CreateExceptionDueToCommandExecution("Failed to create Python environment at " + pythonEnvPath, process.GetProcessStartInfoAsString(), num);
		}
	}

	public string GetPythonExecutablePath(string? pythonEnvPath = null)
	{
		if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			return Path.Combine(pythonEnvPath ?? PythonEnvironmentBasePath, "bin", "python");
		}
		return Path.Combine(pythonEnvPath ?? PythonEnvironmentBasePath, "Scripts", "python.exe");
	}

	private DataValidationException CreateExceptionDueToCommandExecution(string explanation, string command, int exitCode)
	{
		logger.LogError("{explanation}. Command: \"{Command}\". Exit code: {exitCode}", explanation, command, exitCode);
		return new DataValidationException($"{explanation}. Command: \"{command}\". Exit code: {exitCode}");
	}
}
