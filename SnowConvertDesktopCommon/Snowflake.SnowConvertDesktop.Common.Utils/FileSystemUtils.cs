using System.IO;
using System.Linq;

namespace Snowflake.SnowConvertDesktop.Common.Utils;

public static class FileSystemUtils
{
	public const string SnowConvertDesktopProjectExtension = "snowct";

	private static bool DeleteAllFilesWithExtension(string directoryPath, string extension)
	{
		if (!Directory.Exists(directoryPath))
		{
			return true;
		}
		bool result = true;
		string[] files = Directory.GetFiles(directoryPath, "*." + extension, SearchOption.AllDirectories);
		foreach (string path in files)
		{
			try
			{
				File.Delete(path);
			}
			catch
			{
				result = false;
			}
		}
		return result;
	}

	public static void DeleteSnowConvertDesktopProjectFiles(string outputPath)
	{
		DeleteAllFilesWithExtension(outputPath, "snowct");
	}

	public static void DeleteDirectoryIfExists(string directoryPath)
	{
		if (Directory.Exists(directoryPath))
		{
			Directory.Delete(directoryPath, recursive: true);
		}
	}

	public static void DeleteFileIfExists(string filePath)
	{
		if (File.Exists(filePath))
		{
			File.Delete(filePath);
		}
	}

	public static void TryDeleteDirectory(DirectoryInfo? directoryInfo)
	{
		try
		{
			directoryInfo?.Delete(recursive: true);
		}
		catch
		{
		}
	}

	public static void TryDeleteEmptyDirectories(string rootPath)
	{
		try
		{
			if (Directory.Exists(rootPath))
			{
				string[] directories = Directory.GetDirectories(rootPath);
				for (int i = 0; i < directories.Length; i++)
				{
					TryDeleteEmptyDirectories(directories[i]);
				}
				if (!Directory.GetFileSystemEntries(rootPath).Any())
				{
					Directory.Delete(rootPath, recursive: true);
				}
			}
		}
		catch
		{
		}
	}

	public static bool MoveDirectory(string sourcePath, string targetPath)
	{
		if (Directory.Exists(targetPath))
		{
			DeleteDirectoryIfExists(targetPath);
		}
		if (Directory.Exists(sourcePath) && !Directory.Exists(targetPath))
		{
			try
			{
				Directory.Move(sourcePath, targetPath);
				return true;
			}
			catch
			{
				return false;
			}
		}
		return false;
	}

	public static void GenericScannerFolderOrganizer(string outputPath, string reportPath)
	{
		MoveDirectory(outputPath, reportPath);
		RemoveEmptyDirectories(reportPath);
	}

	private static void RemoveEmptyDirectories(string path)
	{
		try
		{
			bool flag = false;
			foreach (string item in Directory.EnumerateDirectories(path))
			{
				flag = true;
				RemoveEmptyDirectories(item);
			}
			if (!flag && !Directory.EnumerateFiles(path).Any())
			{
				Directory.Delete(path);
			}
		}
		catch (DirectoryNotFoundException)
		{
		}
	}
}
