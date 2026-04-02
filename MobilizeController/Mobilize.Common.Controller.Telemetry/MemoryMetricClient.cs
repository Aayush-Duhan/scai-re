using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using Mobilize.Common.Controller.Model;

namespace Mobilize.Common.Controller.Telemetry;

public class MemoryMetricClient
{
	[ExcludeFromCodeCoverage]
	public MemoryMetrics GetMetrics()
	{
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
		{
			return GetUnixMetrics();
		}
		if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
		{
			return GetOsxMetrics();
		}
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			return GetWindowsMetrics();
		}
		return new MemoryMetrics();
	}

	private MemoryMetrics GetWindowsMetrics()
	{
		string text = RunMemoryMetricsProcess(CreateProcessStartInfo("wmic", "OS get FreePhysicalMemory,TotalVisibleMemorySize /Value"));
		if (string.IsNullOrEmpty(text))
		{
			return new MemoryMetrics();
		}
		string[] array = text.Trim().Split('\n');
		string[] array2 = array[0].Split('=');
		string[] array3 = array[1].Split('=');
		MemoryMetrics memoryMetrics = new MemoryMetrics
		{
			Total = Math.Round(double.Parse(array3[1].Trim()) / 1024.0, 0),
			Free = Math.Round(double.Parse(array2[1].Trim()) / 1024.0, 0)
		};
		memoryMetrics.Used = memoryMetrics.Total - memoryMetrics.Free;
		return memoryMetrics;
	}

	[ExcludeFromCodeCoverage]
	private MemoryMetrics GetUnixMetrics()
	{
		string text = RunMemoryMetricsProcess(CreateProcessStartInfo("/bin/bash", "-c \"free -m\"", "free -m"));
		if (string.IsNullOrEmpty(text))
		{
			return new MemoryMetrics();
		}
		string[] array = text.Split(Environment.NewLine)[1].Split(' ');
		return new MemoryMetrics
		{
			Total = double.Parse(array[1].Trim()),
			Used = double.Parse(array[2].Trim()),
			Free = double.Parse(array[3].Trim())
		};
	}

	[ExcludeFromCodeCoverage]
	private MemoryMetrics GetOsxMetrics()
	{
		string text = RunMemoryMetricsProcess(CreateProcessStartInfo("/bin/bash", "-c \"top -l 1 -s 0 | grep PhysMem\""));
		if (string.IsNullOrEmpty(text))
		{
			return new MemoryMetrics();
		}
		return ParseMacOsMetrics(text);
	}

	private static MemoryMetrics ParseMacOsMetrics(string commandOutput)
	{
		commandOutput = RemoveTextParts(commandOutput, "PhysMem: ", ",", ".", "G");
		commandOutput = RemoveTextBetweenParentheses(commandOutput);
		string[] array = commandOutput.Split(' ', StringSplitOptions.RemoveEmptyEntries);
		double num = double.Parse(array[0]) * 1024.0;
		double num2 = double.Parse(array[2]) * 1024.0;
		return new MemoryMetrics
		{
			Free = num2,
			Used = num,
			Total = num2 + num
		};
	}

	private static string RemoveTextParts(string originalText, params string[] partsToRemove)
	{
		foreach (string oldValue in partsToRemove)
		{
			originalText = originalText.Replace(oldValue, string.Empty);
		}
		return originalText;
	}

	private static string RemoveTextBetweenParentheses(string originalText)
	{
		int num = originalText.IndexOf('(');
		int num2 = originalText.IndexOf(')');
		return originalText.Remove(num, num2 - num + 1);
	}

	private static ProcessStartInfo CreateProcessStartInfo(string processFileName, string arguments, string fileName = "")
	{
		return new ProcessStartInfo(fileName)
		{
			FileName = processFileName,
			Arguments = arguments,
			RedirectStandardOutput = true,
			RedirectStandardError = true,
			UseShellExecute = false
		};
	}

	private static string RunMemoryMetricsProcess(ProcessStartInfo processInfo)
	{
		using Process process = Process.Start(processInfo);
		if (process == null)
		{
			return string.Empty;
		}
		return string.IsNullOrEmpty(process.StandardError.ReadToEnd()) ? process.StandardOutput.ReadToEnd() : string.Empty;
	}
}
