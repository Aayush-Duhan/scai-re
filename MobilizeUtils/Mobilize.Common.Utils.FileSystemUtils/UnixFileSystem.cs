using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Mobilize.Common.Utils.FileSystemUtils;

[ExcludeFromCodeCoverage]
public class UnixFileSystem : FileSystem
{
	private const int MaxRandomDummyNumber = 1000000;

	private static readonly int MaxPathLengthInBytes = 4096;

	private readonly Random randomNumberGenerator;

	private readonly Regex validPathPattern = new Regex("^\\/$|(^(?=\\/)|^\\.|^\\.\\.)(\\/(?=[^/\\0])[^/\\0]+)*\\/?$");

	public UnixFileSystem()
	{
		randomNumberGenerator = new Random();
	}

	public override bool CanWriteToPath(string path)
	{
		if (DirectoryExists(path))
		{
			return TryCreateAndDeleteFileInDirectory(path);
		}
		return TryCreateAndDeleteDirectory(path);
	}

	private bool TryCreateAndDeleteFileInDirectory(string directoryPath)
	{
		try
		{
			string path = GenerateRandomDummyFilePath(directoryPath);
			int num = 0;
			int num2 = 10;
			while (File.Exists(path))
			{
				path = GenerateRandomDummyFilePath(directoryPath);
				num++;
				if (num >= num2)
				{
					return true;
				}
			}
			File.Create(path);
			File.Delete(path);
			return true;
		}
		catch
		{
			return false;
		}
	}

	private string GenerateRandomDummyFilePath(string directoryPath)
	{
		int value = randomNumberGenerator.Next(1000000);
		string path = $"dummy{value}.dummy";
		return Path.Combine(directoryPath, path);
	}

	private bool TryCreateAndDeleteDirectory(string directoryPath)
	{
		string fullName = Directory.GetParent(directoryPath).FullName;
		if (!DirectoryExists(fullName))
		{
			return TryCreateAndDeleteDirectory(fullName);
		}
		try
		{
			Directory.CreateDirectory(directoryPath);
			Directory.Delete(directoryPath);
			return true;
		}
		catch
		{
			return false;
		}
	}

	public override bool CanReadPath(string path)
	{
		if (!DirectoryExists(path))
		{
			return CanWriteToPath(path);
		}
		return TryReadDirectoryContent(path);
	}

	private bool TryReadDirectoryContent(string directoryPath)
	{
		try
		{
			Directory.EnumerateFileSystemEntries(directoryPath).Any();
			return true;
		}
		catch
		{
			return false;
		}
	}

	public override bool PathExceedsMaxLength(string path)
	{
		if (PathHasUnicodeChars(path))
		{
			return Encoding.Unicode.GetByteCount(path) > MaxPathLengthInBytes;
		}
		return Encoding.ASCII.GetByteCount(path) > MaxPathLengthInBytes;
	}

	public override bool PathHasCorrectSyntax(string path)
	{
		return validPathPattern.IsMatch(path);
	}

	public override bool ArePathsEqual(string pathA, string pathB)
	{
		return string.Equals(Path.GetFullPath(pathA), Path.GetFullPath(pathB), StringComparison.Ordinal);
	}

	private static bool PathHasUnicodeChars(string path)
	{
		return path.ToCharArray().Any((char ch) => char.GetNumericValue(ch) > 255.0);
	}
}
