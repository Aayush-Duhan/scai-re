using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;

namespace Snowflake.DataMigrator.Core.Infrastructure.FileSystem;

[ExcludeFromCodeCoverage]
public class FileSystemService : IFileSystemService
{
	public string GetFolderPath(Environment.SpecialFolder folder)
	{
		string folderPath = Environment.GetFolderPath(folder);
		if (folderPath.Length == 0)
		{
			throw new DirectoryNotFoundException($"Could not get path for folder {folder}");
		}
		return folderPath;
	}

	public void CreateDirectory(string path)
	{
		try
		{
			Directory.CreateDirectory(path);
		}
		catch (Exception ex)
		{
			throw new IOException("Failed to create directory at " + path + ": " + ex.Message, ex);
		}
	}

	public string JoinPaths(string?[] paths)
	{
		if (paths == null || !paths.Any())
		{
			throw new ArgumentException("At least one path must be provided.", "paths");
		}
		return Path.Join(paths);
	}

	public string GetParentDirectory(string path)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(path, "path");
		return Path.GetDirectoryName(path) ?? throw new InvalidOperationException("Path '" + path + "' does not have a parent directory.");
	}

	public bool DirectoryExists(string path)
	{
		return Directory.Exists(path);
	}

	public void DeleteFile(string path)
	{
		if (File.Exists(path))
		{
			File.Delete(path);
		}
	}

	public void DeleteDirectory(string path, bool recursive = true)
	{
		if (Directory.Exists(path))
		{
			Directory.Delete(path, recursive);
		}
	}

	public void MoveFile(string sourcePath, string destinationPath, bool overwrite = false)
	{
		if (File.Exists(sourcePath))
		{
			File.Move(sourcePath, destinationPath, overwrite);
		}
	}

	public string PathCombine(params string[] paths)
	{
		return Path.Combine(paths);
	}

	public string[] GetFiles(string path)
	{
		return Directory.GetFiles(path);
	}

	public FileStream CreateFile(string path, int bufferSize, FileOptions options)
	{
		return File.Create(path, bufferSize, options);
	}
}
