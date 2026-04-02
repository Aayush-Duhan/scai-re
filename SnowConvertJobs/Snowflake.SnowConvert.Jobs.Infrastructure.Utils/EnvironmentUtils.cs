using System;
using System.IO;
using System.Runtime.InteropServices;

namespace Snowflake.SnowConvert.Jobs.Infrastructure.Utils;

public static class EnvironmentUtils
{
	private static class ConfigConstants
	{
		internal const string DotSnowflakeFolder = ".snowflake";

		internal const string SnowflakeFolder = "snowflake";

		internal const string XdgConfigHomeVar = "XDG_CONFIG_HOME";

		internal const string SnowflakeHomeVar = "SNOWFLAKE_HOME";

		internal const string ConfigSubfolder = ".config";
	}

	public static void EnsureDirectoryExists(string filePath)
	{
		string directoryName = Path.GetDirectoryName(filePath);
		if (!string.IsNullOrEmpty(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
	}

	public static string? GetSnowflakeConfigDirectory(string? homeDirectoryPath)
	{
		string environmentVariable = Environment.GetEnvironmentVariable("SNOWFLAKE_HOME");
		if (!string.IsNullOrEmpty(environmentVariable) && Directory.Exists(environmentVariable))
		{
			return environmentVariable;
		}
		if (!string.IsNullOrEmpty(homeDirectoryPath))
		{
			string text = Path.Combine(homeDirectoryPath, ".snowflake");
			if (Directory.Exists(text))
			{
				return text;
			}
		}
		return GetPlatformSpecificConfigDirectory(homeDirectoryPath);
	}

	private static string? GetPlatformSpecificConfigDirectory(string? homeDirectoryPath)
	{
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
		{
			return GetLinuxConfigDirectory(homeDirectoryPath);
		}
		if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
		{
			return GetMacOSConfigDirectory(homeDirectoryPath);
		}
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			return GetWindowsConfigDirectory();
		}
		return null;
	}

	private static string GetLinuxConfigDirectory(string? homeDirectoryPath)
	{
		string environmentVariable = Environment.GetEnvironmentVariable("XDG_CONFIG_HOME");
		if (!string.IsNullOrEmpty(environmentVariable))
		{
			return Path.Combine(environmentVariable, "snowflake");
		}
		return Path.Combine(homeDirectoryPath ?? Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".config", "snowflake");
	}

	private static string GetMacOSConfigDirectory(string? homeDirectoryPath)
	{
		return Path.Combine(homeDirectoryPath ?? Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Library", "Application Support", "snowflake");
	}

	private static string GetWindowsConfigDirectory()
	{
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "snowflake");
	}
}
