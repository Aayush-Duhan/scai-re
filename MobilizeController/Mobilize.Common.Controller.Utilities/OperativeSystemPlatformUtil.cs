using System;
using System.IO;
using System.Runtime.InteropServices;

namespace Mobilize.Common.Controller.Utilities;

public static class OperativeSystemPlatformUtil
{
	public static string GetApplicationDataFolder()
	{
		if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
		{
			return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".config");
		}
		return Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
	}
}
