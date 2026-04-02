using System;
using System.Runtime.InteropServices;

namespace Snowflake.SnowConvert.Cli.Services.Updates;

public class PlatformUtils : IPlatformUtils
{
	public string GetOsPlatformPath()
	{
		Architecture processArchitecture = RuntimeInformation.ProcessArchitecture;
		if (OperatingSystem.IsMacOS())
		{
			if (processArchitecture != Architecture.Arm64)
			{
				return "darwin_x64";
			}
			return "darwin_arm64";
		}
		if (OperatingSystem.IsLinux())
		{
			if (processArchitecture != Architecture.Arm64)
			{
				return "linux_x64";
			}
			return "linux_arm64";
		}
		if (processArchitecture != Architecture.Arm64)
		{
			return "windows";
		}
		return "windows_arm64";
	}

	public string GetMetadataFileName()
	{
		if (!OperatingSystem.IsMacOS())
		{
			if (!OperatingSystem.IsLinux())
			{
				return "latest-windows.yml";
			}
			return "latest-linux.yml";
		}
		return "latest-mac.yml";
	}

	public bool IsMacOS()
	{
		return OperatingSystem.IsMacOS();
	}

	public bool IsWindows()
	{
		return OperatingSystem.IsWindows();
	}

	public bool IsLinux()
	{
		return OperatingSystem.IsLinux();
	}
}
