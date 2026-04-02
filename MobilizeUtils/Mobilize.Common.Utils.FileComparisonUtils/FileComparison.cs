using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Mobilize.Common.Utils.FileComparisonUtils;

public static class FileComparison
{
	public static bool CompareDirectories(string outputFilesDirectory, string expectedFilesDirectory, ISet<string> exclusionsList)
	{
		string[] files = Directory.GetFiles(outputFilesDirectory, "*.*", SearchOption.AllDirectories);
		List<string> list = Directory.GetFiles(expectedFilesDirectory, "*.*", SearchOption.AllDirectories).ToList();
		if (files.Length < list.Count)
		{
			return false;
		}
		string[] array = files;
		foreach (string text in array)
		{
			string fileName = Path.GetFileName(text);
			if (!exclusionsList.Contains(fileName))
			{
				string expectedFile = list.Find((string x) => x.Contains(fileName));
				if (!CompareFiles(text, expectedFile))
				{
					return false;
				}
			}
		}
		return true;
	}

	public static bool CompareFiles(string outputFile, string expectedFile)
	{
		if (expectedFile != null && outputFile != null)
		{
			string text = File.ReadAllText(outputFile);
			string value = File.ReadAllText(expectedFile);
			if (!text.Equals(value))
			{
				return false;
			}
			return true;
		}
		return false;
	}
}
