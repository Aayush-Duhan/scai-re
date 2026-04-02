using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mobilize.Common.Controller.Utilities;

[Serializable]
public static class FileSystemManager
{
	public static string GetPathUntilFolderName(string path, string folderName)
	{
		if (string.IsNullOrEmpty(path))
		{
			return string.Empty;
		}
		string[] array = path.Split(Path.DirectorySeparatorChar);
		StringBuilder stringBuilder = new StringBuilder();
		string[] array2 = array;
		foreach (string value in array2)
		{
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(0, 2, stringBuilder2);
			handler.AppendFormatted((stringBuilder.Length > 0) ? ((object)Path.DirectorySeparatorChar) : string.Empty);
			handler.AppendFormatted(value);
			stringBuilder2.Append(ref handler);
			if (folderName.Equals(value))
			{
				break;
			}
		}
		return stringBuilder.ToString();
	}

	public static void CopyFilesRecursively(DirectoryInfo source, DirectoryInfo target, bool overwrite = false)
	{
		DirectoryInfo[] directories = source.GetDirectories();
		foreach (DirectoryInfo directoryInfo in directories)
		{
			CopyFilesRecursively(directoryInfo, target.CreateSubdirectory(directoryInfo.Name));
		}
		FileInfo[] files = source.GetFiles();
		foreach (FileInfo fileInfo in files)
		{
			Directory.CreateDirectory(target.FullName);
			fileInfo.CopyTo(Path.Combine(target.FullName, fileInfo.Name), overwrite);
		}
	}

	public static string[] GetFolderContent(string folderPath, IEnumerable<string> supportedExtensions = null)
	{
		try
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(folderPath);
			List<string> list = new List<string>();
			RecursivelyGetFolderContent(directoryInfo, list, supportedExtensions);
			return list.ToArray();
		}
		catch
		{
		}
		return Array.Empty<string>();
	}

	private static void RecursivelyGetFolderContent(DirectoryInfo directoryInfo, List<string> fileList, IEnumerable<string> supportedExtensions = null)
	{
		try
		{
			DirectoryInfo[] directories = directoryInfo.GetDirectories();
			for (int i = 0; i < directories.Length; i++)
			{
				RecursivelyGetFolderContent(directories[i], fileList, supportedExtensions);
			}
		}
		catch
		{
		}
		try
		{
			FileInfo[] files = directoryInfo.GetFiles();
			if (!files.Any())
			{
				return;
			}
			files = ((supportedExtensions != null && supportedExtensions.Any()) ? files.Where((FileInfo file) => !file.Attributes.HasFlag(FileAttributes.Hidden) && supportedExtensions.FirstOrDefault((string extension) => extension.Equals(file.Extension.ToLower())) != null).ToArray() : files.Where((FileInfo file) => !file.Attributes.HasFlag(FileAttributes.Hidden)).ToArray());
			fileList.AddRange(files.Select((FileInfo x) => x.FullName));
		}
		catch
		{
		}
	}
}
