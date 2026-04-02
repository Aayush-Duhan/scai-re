using System;

namespace Snowflake.SnowConvert.Jobs.Services;

public class HomeDirectoryProvider : IHomeDirectoryProvider
{
	public string? ResolveHomeDirectory()
	{
		try
		{
			string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
			if (string.IsNullOrWhiteSpace(folderPath) || folderPath.Equals("/"))
			{
				return null;
			}
			return folderPath;
		}
		catch (Exception)
		{
			return null;
		}
	}
}
