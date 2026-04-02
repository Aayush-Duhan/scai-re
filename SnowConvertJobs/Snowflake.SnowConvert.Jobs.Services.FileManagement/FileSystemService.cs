using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Snowflake.SnowConvert.Jobs.Services.FileManagement.Models;
using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Jobs.Services.FileManagement;

public class FileSystemService : IFileSystemService
{
	public bool FileExists(string filePath)
	{
		return File.Exists(filePath);
	}

	public bool DirectoryExists(string directoryPath)
	{
		return Directory.Exists(directoryPath);
	}

	public string[] GetFiles(string path, string searchPattern, SearchOption searchOption)
	{
		return Directory.GetFiles(path, searchPattern, searchOption);
	}

	public string[] GetFiles(string path, string searchPattern)
	{
		return Directory.GetFiles(path, searchPattern);
	}

	public string? GetDirectoryName(string path)
	{
		return Path.GetDirectoryName(path);
	}

	public DateTime GetLastWriteTimeUtc(string path)
	{
		return File.GetLastWriteTimeUtc(path);
	}

	public DateTime GetCreationTimeUtc(string path)
	{
		return File.GetCreationTimeUtc(path);
	}

	public void DeleteFile(string path)
	{
		File.Delete(path);
	}

	public async Task<Result<int>> CopyDirectoryAsync(CopyOperationParams copyOperationParams)
	{
		string source = copyOperationParams.Source;
		string destination = copyOperationParams.Destination;
		string excludePath = copyOperationParams.ExcludePath;
		if (string.IsNullOrEmpty(source) || string.IsNullOrEmpty(destination))
		{
			return Result<int>.Failure("FDS0006", ("source", source), ("destination", destination));
		}
		try
		{
			return Result<int>.Success(await CopyDirectoryWithCountAsync(source, destination, excludePath));
		}
		catch (DirectoryNotFoundException ex)
		{
			return Result<int>.Failure("FDS0001", ("path", ex.Message));
		}
		catch (UnauthorizedAccessException ex2)
		{
			return Result<int>.Failure("FDS0003", ("details", ex2.Message));
		}
		catch (IOException ex3)
		{
			return Result<int>.Failure("FDS0004", ("details", ex3.Message));
		}
		catch (Exception ex4) when (ex4.Message.Contains("Destination directory already exists"))
		{
			return Result<int>.Failure("FDS0002", ("destination", destination));
		}
		catch (Exception ex5)
		{
			return Result<int>.Failure("FDS0005", ("details", ex5.Message));
		}
	}

	public async Task CopyDirectoryAsync(string source, string destination, string? excludePath = null)
	{
		await CopyDirectoryWithCountAsync(source, destination, excludePath);
	}

	private async Task<int> CopyDirectoryWithCountAsync(string source, string destination, string? excludePath = null)
	{
		string fullPath = Path.GetFullPath(source);
		string fullPath2 = Path.GetFullPath(destination);
		string excludePath2 = ((excludePath != null) ? Path.GetFullPath(excludePath) : null);
		ValidateSourceAndDestination(fullPath, fullPath2);
		List<string> allFiles = EnumerateFiles(fullPath, excludePath2).ToList();
		await ParallelCopyDirectory(allFiles, fullPath, fullPath2);
		return allFiles.Count;
	}

	private static IEnumerable<string> EnumerateFiles(string pathToCheck, string? excludePath = null)
	{
		if (excludePath == null)
		{
			return Directory.EnumerateFiles(pathToCheck, "*", SearchOption.AllDirectories);
		}
		return from file in Directory.EnumerateFiles(pathToCheck, "*", SearchOption.AllDirectories).Select(Path.GetFullPath)
			where !IsPathExcluded(file, excludePath)
			select file;
	}

	private static bool IsPathExcluded(string pathToCheck, string excludePath)
	{
		if (string.Equals(pathToCheck, excludePath, StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		string value = excludePath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
		return pathToCheck.StartsWith(value, StringComparison.OrdinalIgnoreCase);
	}

	private static void ValidateSourceAndDestination(string source, string destination)
	{
		if (!Directory.Exists(source))
		{
			throw new DirectoryNotFoundException("Source directory not found: " + source);
		}
		if (Directory.Exists(destination) && Directory.EnumerateFileSystemEntries(destination).Any())
		{
			throw new Exception("Destination directory already exists and is not empty: " + destination);
		}
		Directory.CreateDirectory(destination);
	}

	private static async Task ParallelCopyDirectory(IEnumerable<string> files, string source, string destination)
	{
		ParallelOptions parallelOptions = new ParallelOptions
		{
			MaxDegreeOfParallelism = Environment.ProcessorCount
		};
		await Parallel.ForEachAsync(files, parallelOptions, async delegate(string sourceFile, CancellationToken cancellationToken)
		{
			string relativePath = Path.GetRelativePath(source, sourceFile);
			string destFile = Path.Combine(destination, relativePath);
			Directory.CreateDirectory(Path.GetDirectoryName(destFile));
			await Task.Run(delegate
			{
				File.Copy(sourceFile, destFile, overwrite: true);
			}, cancellationToken);
		});
	}
}
