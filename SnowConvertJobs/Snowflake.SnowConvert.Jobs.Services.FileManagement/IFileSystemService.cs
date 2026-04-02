using System;
using System.IO;
using System.Threading.Tasks;
using Snowflake.SnowConvert.Jobs.Services.FileManagement.Models;
using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Jobs.Services.FileManagement;

public interface IFileSystemService
{
	Task<Result<int>> CopyDirectoryAsync(CopyOperationParams copyOperationParams);

	bool FileExists(string filePath);

	bool DirectoryExists(string directoryPath);

	string[] GetFiles(string path, string searchPattern, SearchOption searchOption);

	string[] GetFiles(string path, string searchPattern);

	string? GetDirectoryName(string path);

	DateTime GetLastWriteTimeUtc(string path);

	DateTime GetCreationTimeUtc(string path);

	void DeleteFile(string path);
}
