using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.DataMigrator.Core.Infrastructure.Configuration;
using Snowflake.DataMigrator.Core.Infrastructure.FileSystem;

namespace Snowflake.DataMigrator.Core.PreMigration;

public class EnvironmentSetupHandler : PreMigrationHandler
{
	private readonly IMigrationConfigurationProvider _migrationConfigurationProvider;

	private readonly IFileSystemService _fileSystemService;

	private readonly ILogger<EnvironmentSetupHandler> _logger;

	private readonly string _unauthorizedAccessMessage = "Unauthorized {action} access to folder: {dirPath}";

	public EnvironmentSetupHandler(IMigrationConfigurationProvider configurationProvider, IFileSystemService fileSystemService, ILogger<EnvironmentSetupHandler> logger)
		: base("Local Environment Setup")
	{
		_migrationConfigurationProvider = configurationProvider;
		_fileSystemService = fileSystemService;
		_logger = logger;
	}

	public override Task RunAsync()
	{
		try
		{
			string applicationFolderPath = _migrationConfigurationProvider.GetApplicationFolderPath();
			string loggerPath = _migrationConfigurationProvider.GetLoggerPath();
			CleanupDirectory(applicationFolderPath);
			CheckDirectoryIsWritable(applicationFolderPath);
			CheckDirectoryIsReadable(applicationFolderPath);
			CheckDirectoryIsWritable(loggerPath);
			UpdateStatus(PreMigrationHandlerStatus.Successful);
		}
		catch (Exception ex)
		{
			UpdateStatus(PreMigrationHandlerStatus.Failed, ex.Message);
		}
		return Task.CompletedTask;
	}

	private void CheckDirectoryIsWritable(string dirPath)
	{
		try
		{
			string path = _fileSystemService.PathCombine(dirPath, Path.GetRandomFileName());
			using (_fileSystemService.CreateFile(path, 1, FileOptions.DeleteOnClose))
			{
			}
		}
		catch (UnauthorizedAccessException exception)
		{
			_logger.LogError(exception, _unauthorizedAccessMessage, "write", dirPath);
			throw;
		}
		catch (Exception exception2)
		{
			_logger.LogError(exception2, "Error when checking write access to folder: {dirPath}", dirPath);
			throw;
		}
	}

	private void CheckDirectoryIsReadable(string dirPath)
	{
		try
		{
			_fileSystemService.GetFiles(dirPath);
		}
		catch (UnauthorizedAccessException exception)
		{
			_logger.LogError(exception, _unauthorizedAccessMessage, "read", dirPath);
			throw;
		}
		catch (Exception exception2)
		{
			_logger.LogError(exception2, "Error when checking read permission to folder: {dirPath}", dirPath);
			throw;
		}
	}

	private void CleanupDirectory(string dirPath)
	{
		try
		{
			if (_fileSystemService.DirectoryExists(dirPath))
			{
				_fileSystemService.DeleteDirectory(dirPath);
			}
			_fileSystemService.CreateDirectory(dirPath);
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "Error when cleaning up folder: {dirPath}", dirPath);
			throw;
		}
	}
}
