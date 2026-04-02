using System;
using System.IO;
using Snowflake.DataMigrator.Core.Infrastructure.FileSystem;

namespace Snowflake.DataMigrator.Core.Infrastructure.Configuration;

public class MigrationConfigurationProvider : IMigrationConfigurationProvider
{
	private readonly IFileSystemService _fileSystemService;

	private readonly IOperatingSystemService _operatingSystemService;

	public MigrationConfigurationProvider(IFileSystemService fileSystemService, IOperatingSystemService operatingSystemService)
	{
		_fileSystemService = fileSystemService;
		_operatingSystemService = operatingSystemService;
	}

	public string GetApplicationFolderPath()
	{
		string folderPath = _fileSystemService.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
		return _fileSystemService.JoinPaths(new string[2] { folderPath, "SnowflakeDataMigrator" });
	}

	public string GetLoggerPath()
	{
		string folderPath = _fileSystemService.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
		if (_operatingSystemService.IsMacOS)
		{
			string fullPath = Path.GetFullPath(_fileSystemService.PathCombine(folderPath, ".."));
			return _fileSystemService.PathCombine(fullPath, "Logs", "SnowflakeDataMigrator");
		}
		if (_operatingSystemService.IsWindows)
		{
			return _fileSystemService.PathCombine(folderPath, "Logs", "SnowflakeDataMigrator");
		}
		folderPath = _fileSystemService.GetFolderPath(Environment.SpecialFolder.Personal);
		return _fileSystemService.PathCombine(folderPath, ".config", "Logs", "SnowflakeDataMigrator");
	}
}
