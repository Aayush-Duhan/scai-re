using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using Mobilize.Common.Utils.FileSystemUtils.Interfaces;

namespace Mobilize.Common.Utils.FileSystemUtils;

public abstract class FileSystem : IFileSystem
{
	public const string AnyExtension = ".*";

	public static FileSystem CreateInstance()
	{
		if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX) || RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
		{
			return new UnixFileSystem();
		}
		return new WindowsFileSystem();
	}

	public void CreateDirectory(string path)
	{
		Directory.CreateDirectory(path);
	}

	public void DeleteDirectory(string path, bool recursive = false)
	{
		Directory.Delete(path, recursive);
	}

	public bool FileExists(string file)
	{
		return File.Exists(file);
	}

	public abstract bool PathHasCorrectSyntax(string path);

	public virtual bool IsNetworkPath(string path)
	{
		try
		{
			return new Uri(path).IsUnc;
		}
		catch
		{
			return false;
		}
	}

	public virtual bool IsValidPath(string path)
	{
		if (!PathHasInvalidChars(path) && !PathExceedsMaxLength(path))
		{
			return PathHasCorrectSyntax(path);
		}
		return false;
	}

	public abstract bool PathExceedsMaxLength(string path);

	public virtual bool ArePathsEqual(string pathA, string pathB)
	{
		try
		{
			return string.Equals(Path.GetFullPath(pathA), Path.GetFullPath(pathB), StringComparison.OrdinalIgnoreCase);
		}
		catch (ArgumentException)
		{
			return false;
		}
	}

	public string GetExtension(string filePath)
	{
		return Path.GetExtension(filePath)?.TrimStart('.');
	}

	public string ReadAllText(string file)
	{
		return File.ReadAllText(file);
	}

	public bool DirectoryExists(string directory)
	{
		return Directory.Exists(directory);
	}

	public bool PathIsFolder(string path)
	{
		try
		{
			FileAttributes attributes = File.GetAttributes(path);
			return attributes.HasFlag(FileAttributes.Directory);
		}
		catch
		{
			return false;
		}
	}

	public virtual bool IsDirectoryEmpty(string path)
	{
		if (Directory.Exists(path))
		{
			return !Directory.EnumerateFileSystemEntries(path).Any();
		}
		return true;
	}

	public bool FileHasExtension(string path, IEnumerable<string> extensions)
	{
		return FileHasExtension(new FileInfo(path), extensions);
	}

	public bool FileHasExtension(FileInfo fileInfo, IEnumerable<string> extensions)
	{
		try
		{
			return extensions.Contains<string>(fileInfo.Extension, StringComparer.OrdinalIgnoreCase);
		}
		catch (Exception)
		{
			return false;
		}
	}

	public virtual bool PathHasInvalidChars(string path)
	{
		if (!string.IsNullOrEmpty(path))
		{
			return path.IndexOfAny(Path.GetInvalidPathChars()) >= 0;
		}
		return false;
	}

	public bool FolderContainsExtension(string path, IEnumerable<string> extensions)
	{
		return EnumerateAllFiles(path).Any((string file) => FileHasExtension(file, extensions));
	}

	public IEnumerable<string> EnumerateFiles(string path, Action<string, Exception> errorHandler = null)
	{
		return EnumerateAllFiles(path, errorHandler);
	}

	public IEnumerable<string> EnumerateFiles(string path, string extension, Action<string, Exception> errorHandler = null)
	{
		if (string.IsNullOrEmpty(extension))
		{
			throw new ArgumentNullException(string.Empty, "A file extension must be provided");
		}
		return from filePath in EnumerateAllFiles(path, errorHandler)
			where GetExtension(filePath) == extension
			select filePath;
	}

	public IEnumerable<string> ReadLines(string file)
	{
		using StreamReader srFile = new StreamReader(file);
		string text;
		while ((text = srFile.ReadLine()) != null)
		{
			yield return text;
		}
	}

	public TextWriter CreateText(string filePath)
	{
		return new StreamWriter(File.OpenWrite(filePath));
	}

	public abstract bool CanReadPath(string path);

	public abstract bool CanWriteToPath(string path);

	private IEnumerable<string> EnumerateAllFiles(string path, Action<string, Exception> errorHandler = null)
	{
		try
		{
			IEnumerable<string> first = Directory.EnumerateFiles(path);
			IEnumerable<string> source = Directory.EnumerateDirectories(path);
			return first.Concat(source.SelectMany((string f) => EnumerateAllFiles(f, errorHandler)));
		}
		catch (Exception arg)
		{
			errorHandler?.Invoke("There is a problem trying to get the files from the following directory: " + path + ".", arg);
			return Enumerable.Empty<string>();
		}
	}

	public bool TryCreateFolder(string path)
	{
		try
		{
			Directory.CreateDirectory(path);
			bool result = Directory.Exists(path);
			Directory.Delete(path);
			return result;
		}
		catch
		{
			return false;
		}
	}
}
