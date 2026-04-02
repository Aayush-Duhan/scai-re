using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using ICSharpCode.SharpZipLib.Zip;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Utils;

[ExcludeFromCodeCoverage]
public static class Zip
{
	private static readonly int DirectoryPermissions = Convert.ToInt32("755", 8);

	private static readonly int FilePermissions = Convert.ToInt32("644", 8);

	public static void CreateZipWithPermissions(string sourceDirectory, string zipFilePath, Predicate<string> filter)
	{
		FileSystemUtils.CreateParentDirectoryIfNotExists(zipFilePath);
		using FileStream baseOutputStream = File.Create(zipFilePath);
		using ZipOutputStream zipOutputStream = new ZipOutputStream(baseOutputStream);
		zipOutputStream.SetLevel(9);
		string[] directories = Directory.GetDirectories(sourceDirectory, "*", SearchOption.AllDirectories);
		foreach (string path in directories)
		{
			string text = Path.GetRelativePath(sourceDirectory, path).Replace("\\", "/");
			if (!text.EndsWith("/"))
			{
				text += "/";
			}
			ZipEntry entry = new ZipEntry(text)
			{
				DateTime = Directory.GetLastWriteTime(path),
				ExternalFileAttributes = ((DirectoryPermissions << 16) | 0x10)
			};
			zipOutputStream.PutNextEntry(entry);
			zipOutputStream.CloseEntry();
		}
		directories = Directory.GetFiles(sourceDirectory, "*", SearchOption.AllDirectories);
		foreach (string text2 in directories)
		{
			if (filter(text2))
			{
				ZipEntry entry2 = new ZipEntry(Path.GetRelativePath(sourceDirectory, text2).Replace("\\", "/"))
				{
					DateTime = File.GetLastWriteTime(text2),
					ExternalFileAttributes = ((FilePermissions << 16) | 0x80)
				};
				zipOutputStream.PutNextEntry(entry2);
				using FileStream fileStream = File.OpenRead(text2);
				fileStream.CopyTo(zipOutputStream);
				zipOutputStream.CloseEntry();
			}
		}
		zipOutputStream.Finish();
	}
}
