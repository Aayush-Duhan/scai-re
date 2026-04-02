using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Utils;

[ExcludeFromCodeCoverage]
public static class ReportsUtils
{
	public static async Task UpdateReportsIfWindows(string convertedCodeZipFilePath, string convertedCodeDirectoryPath)
	{
		if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			return;
		}
		List<string> reportsToUpdate = GetReportsToUpdate(convertedCodeDirectoryPath);
		foreach (string item in reportsToUpdate)
		{
			await ReplaceFilePaths(convertedCodeZipFilePath, convertedCodeDirectoryPath, item);
		}
	}

	private static List<string> GetReportsToUpdate(string convertedCodeDirectoryPath)
	{
		List<string> list = new List<string>();
		string text = FileSystemUtils.FindTopLevelCodeUnitsReport(convertedCodeDirectoryPath);
		if (text != null)
		{
			list.Add(text);
		}
		string text2 = FileSystemUtils.FindObjectReferencesReport(convertedCodeDirectoryPath);
		if (text2 != null)
		{
			list.Add(text2);
		}
		return list;
	}

	private static async Task ReplaceFilePaths(string convertedCodeZipFilePath, string convertedCodeDirectoryPath, string originalReportPath)
	{
		string relativeReportPath = Path.GetRelativePath(convertedCodeDirectoryPath, originalReportPath);
		using ZipArchive archive = ZipFile.Open(convertedCodeZipFilePath, ZipArchiveMode.Update);
		ZipArchiveEntry reportEntry = archive.Entries.FirstOrDefault((ZipArchiveEntry entry) => entry.FullName.Replace('\\', '/') == relativeReportPath.Replace('\\', '/'));
		if (reportEntry == null)
		{
			return;
		}
		string[] source;
		using (Stream entryStream = reportEntry.Open())
		{
			using StreamReader reader = new StreamReader(entryStream);
			source = (await reader.ReadToEndAsync()).Split(new string[3] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);
		}
		reportEntry.Delete();
		ZipArchiveEntry zipArchiveEntry = archive.CreateEntry(relativeReportPath.Replace('\\', '/'));
		using Stream newEntryStream = zipArchiveEntry.Open();
		using StreamWriter writer = new StreamWriter(newEntryStream);
		foreach (string item in source.Select((string line) => line.Replace("\\", "/")))
		{
			await writer.WriteLineAsync(item);
		}
	}
}
