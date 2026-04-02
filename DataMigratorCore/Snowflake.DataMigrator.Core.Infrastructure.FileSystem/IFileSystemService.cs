using System;
using System.IO;

namespace Snowflake.DataMigrator.Core.Infrastructure.FileSystem;

public interface IFileSystemService
{
	string GetFolderPath(Environment.SpecialFolder folder);

	void CreateDirectory(string path);

	string JoinPaths(string?[] paths);

	string GetParentDirectory(string path);

	bool DirectoryExists(string path);

	void DeleteFile(string path);

	void DeleteDirectory(string path, bool recursive = true);

	void MoveFile(string sourcePath, string destinationPath, bool overwrite = false);

	string PathCombine(params string[] paths);

	string[] GetFiles(string path);

	FileStream CreateFile(string path, int bufferSize, FileOptions options);
}
