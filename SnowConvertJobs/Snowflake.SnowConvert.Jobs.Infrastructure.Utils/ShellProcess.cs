using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Snowflake.SnowConvert.Jobs.Infrastructure.Utils;

public class ShellProcess
{
	private const int ExitCodeForExecutableNotFound = 127;

	private const string DefaultMacOsShell = "zsh";

	private const string DefaultLinuxShell = "bash";

	private const string DefaultWindowsShell = "cmd.exe";

	private Process process;

	private DataReceivedEventHandler? standardOutputHandler;

	private DataReceivedEventHandler? standardErrorHandler;

	private bool ignoreOutputAndErrors;

	public int ExitCode => process.ExitCode;

	public ShellProcess(string executablePath, List<string> arguments, string? workingDirectory = null, Dictionary<string, string>? environmentVariables = null, bool sendNullOutput = false)
	{
		ProcessStartInfo processStartInfo = new ProcessStartInfo
		{
			FileName = GetShellExecutable(),
			UseShellExecute = false,
			RedirectStandardOutput = true,
			RedirectStandardError = true,
			CreateNoWindow = true
		};
		if (workingDirectory != null)
		{
			processStartInfo.WorkingDirectory = workingDirectory;
		}
		PrepareEnvironmentVariables(processStartInfo, environmentVariables);
		PrepareInternalArguments(processStartInfo, executablePath, arguments, sendNullOutput);
		process = new Process
		{
			StartInfo = processStartInfo
		};
	}

	public bool Start(bool ignoreOutputAndErrors = false)
	{
		this.ignoreOutputAndErrors = ignoreOutputAndErrors;
		bool result = process.Start();
		if (ignoreOutputAndErrors)
		{
			process.BeginOutputReadLine();
			process.BeginErrorReadLine();
		}
		return result;
	}

	public void HandleStandardOutput(DataReceivedEventHandler handler)
	{
		standardOutputHandler = handler;
		process.OutputDataReceived += handler;
		process.BeginOutputReadLine();
	}

	public void HandleStandardError(DataReceivedEventHandler handler)
	{
		standardErrorHandler = handler;
		process.ErrorDataReceived += handler;
		process.BeginErrorReadLine();
	}

	public async Task<int> WaitForExitAsync()
	{
		await this.process.WaitForExitAsync();
		Process process = this.process;
		if (process != null && process.ExitCode == 127)
		{
			ProcessStartInfo startInfo = process.StartInfo;
			if (startInfo != null && startInfo.FileName == "zsh")
			{
				ProcessStartInfo startInfo2 = this.process.StartInfo;
				startInfo2.FileName = "bash";
				this.process = new Process
				{
					StartInfo = startInfo2
				};
				this.process.Start();
				ResetHandlersForStreams();
				await this.process.WaitForExitAsync();
				return this.process.ExitCode;
			}
		}
		return this.process.ExitCode;
	}

	private void ResetHandlersForStreams()
	{
		if (standardOutputHandler != null)
		{
			HandleStandardOutput(standardOutputHandler);
		}
		if (standardOutputHandler != null || ignoreOutputAndErrors)
		{
			process.BeginOutputReadLine();
		}
		if (standardErrorHandler != null)
		{
			HandleStandardError(standardErrorHandler);
		}
		if (standardErrorHandler != null || ignoreOutputAndErrors)
		{
			process.BeginErrorReadLine();
		}
	}

	public string ReadStandardOutputToEnd()
	{
		return process.StandardOutput.ReadToEnd();
	}

	public string ReadStandardErrorToEnd()
	{
		return process.StandardError.ReadToEnd();
	}

	private static void PrepareEnvironmentVariables(ProcessStartInfo startInfo, Dictionary<string, string>? environmentVariables)
	{
		if (environmentVariables == null)
		{
			return;
		}
		foreach (KeyValuePair<string, string> environmentVariable in environmentVariables)
		{
			startInfo.EnvironmentVariables[environmentVariable.Key] = environmentVariable.Value;
		}
	}

	private void PrepareInternalArguments(ProcessStartInfo startInfo, string executablePath, List<string> arguments, bool sendNullOutput)
	{
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			PrepareInternalArgumentsForWindows(startInfo, executablePath, arguments, sendNullOutput);
		}
		else
		{
			PrepareInternalArgumentsForUnixLike(startInfo, executablePath, arguments);
		}
	}

	private static void PrepareInternalArgumentsForWindows(ProcessStartInfo startInfo, string executablePath, List<string> arguments, bool sendNullOutput)
	{
		StringBuilder stringBuilder = new StringBuilder().Append(GetCommandSwitchForShell() + " ").Append(EscapeArgument(executablePath) + " ");
		foreach (string argument in arguments)
		{
			stringBuilder.Append(EscapeArgument(argument) + " ");
		}
		if (sendNullOutput)
		{
			stringBuilder.Append("< NUL");
		}
		startInfo.Arguments = stringBuilder.ToString();
	}

	private static void PrepareInternalArgumentsForUnixLike(ProcessStartInfo startInfo, string executablePath, List<string> arguments)
	{
		startInfo.ArgumentList.Add(GetCommandSwitchForShell());
		string loginSwitchForShell = GetLoginSwitchForShell();
		if (!string.IsNullOrEmpty(loginSwitchForShell))
		{
			startInfo.ArgumentList.Add(loginSwitchForShell);
		}
		startInfo.ArgumentList.Add(BuildCommand(executablePath, arguments));
	}

	private static string BuildCommand(string executablePath, List<string> arguments)
	{
		IEnumerable<string> values = arguments.Select(EscapeArgument);
		return EscapeArgument(executablePath) + " " + string.Join(" ", values);
	}

	private static string EscapeArgument(string argument)
	{
		argument = argument.Replace("'", "\\'").Replace("\"", "\\\"");
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux) || RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
		{
			argument = argument.Replace("`", "\\`").Replace("$", "\\$").Replace("[", "\\[")
				.Replace("]", "\\]");
		}
		if (argument.Contains(' '))
		{
			argument = "\"" + argument + "\"";
		}
		return argument;
	}

	private static string GetShellExecutable()
	{
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			return "cmd.exe";
		}
		if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
		{
			return "zsh";
		}
		return "bash";
	}

	private static string GetCommandSwitchForShell()
	{
		if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			return "-c";
		}
		return "/c";
	}

	private static string? GetLoginSwitchForShell()
	{
		if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			return "-l";
		}
		return null;
	}

	public string GetProcessStartInfoAsString()
	{
		string text = process.StartInfo.Arguments;
		if (string.IsNullOrWhiteSpace(text))
		{
			text = string.Join(" ", process.StartInfo.ArgumentList.Select((string arg) => "\"" + arg + "\""));
		}
		return process.StartInfo.FileName + " " + text;
	}
}
