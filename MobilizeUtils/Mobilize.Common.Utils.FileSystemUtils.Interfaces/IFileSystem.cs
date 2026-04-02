using System;
using System.Collections.Generic;
using System.IO;

namespace Mobilize.Common.Utils.FileSystemUtils.Interfaces;

public interface IFileSystem
{
	void CreateDirectory(string path);

	void DeleteDirectory(string path, bool recursive = false);

	bool FileExists(string file);

	bool PathHasCorrectSyntax(string path);

	bool IsNetworkPath(string path);

	bool IsValidPath(string path);

	bool PathExceedsMaxLength(string path);

	bool ArePathsEqual(string pathA, string pathB);

	string ReadAllText(string file);

	bool DirectoryExists(string directory);

	bool PathIsFolder(string path);

	bool IsDirectoryEmpty(string path);

	bool FileHasExtension(string path, IEnumerable<string> extensions);

	bool FileHasExtension(FileInfo fileInfo, IEnumerable<string> extensions);

	bool PathHasInvalidChars(string path);

	bool FolderContainsExtension(string path, IEnumerable<string> extensions);

	string GetExtension(string filePath);

	IEnumerable<string> EnumerateFiles(string path, Action<string, Exception> errorHandler = null);

	IEnumerable<string> EnumerateFiles(string path, string extension, Action<string, Exception> errorHandler = null);

	IEnumerable<string> ReadLines(string file);

	TextWriter CreateText(string filePath);

	bool CanReadPath(string path);

	bool CanWriteToPath(string path);

	bool TryCreateFolder(string path);
}
