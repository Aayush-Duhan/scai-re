using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.DataMigrator.Core.Infrastructure;
using Snowflake.DataMigrator.Core.Infrastructure.Configuration;
using Snowflake.DataMigrator.Core.Infrastructure.FileSystem;

namespace Snowflake.DataMigrator.Core.DataWriters;

public abstract class DataFileWriter<TFileSystem> : IDataFileWriter where TFileSystem : IFileSystemService
{
	private readonly IMigrationConfigurationProvider migrationConfigurationProvider;

	private readonly ILogger logger;

	protected abstract string FileExtension { get; }

	protected TFileSystem FileSystemService { get; }

	protected DataFileWriter(TFileSystem fileSystemService, IMigrationConfigurationProvider migrationConfigurationProvider, ILogger logger)
	{
		FileSystemService = fileSystemService;
		this.logger = logger;
		this.migrationConfigurationProvider = migrationConfigurationProvider;
	}

	public async Task<string> CreateDataFileAsync(List<Dictionary<string, object?>> tableRows, TableMetadata tableMetadata, long? batchId = null)
	{
		try
		{
			string text = CreateUnloadedDataDirectory(tableMetadata);
			string fileName = GetFileName(tableMetadata, batchId);
			TFileSystem fileSystemService = FileSystemService;
			string[] paths = new string[2] { text, fileName };
			string tableFilePath = fileSystemService.JoinPaths(paths);
			await WriteDataAsync(tableFilePath, tableRows, tableMetadata);
			return tableFilePath;
		}
		catch (Exception ex)
		{
			logger.LogError("An error occurred while writing a data file for batch {batchId} of table {tableName} from schema {schemaName}: {error}", batchId, tableMetadata.Name, tableMetadata.Schema, ex.Message);
			throw new DataFileWriterException("Failed to write data to " + FileExtension + " format", ex);
		}
	}

	protected abstract Task WriteDataAsync(string filePath, List<Dictionary<string, object?>> tableRows, TableMetadata tableMetadata);

	private string CreateUnloadedDataDirectory(TableMetadata tableMetadata)
	{
		string applicationFolderPath = migrationConfigurationProvider.GetApplicationFolderPath();
		string text = FileSystemService.JoinPaths(new string[3] { applicationFolderPath, tableMetadata.Schema, tableMetadata.Name });
		FileSystemService.CreateDirectory(text);
		return text;
	}

	private string GetFileName(TableMetadata tableMetadata, long? batchId)
	{
		if (!batchId.HasValue)
		{
			return tableMetadata.Name + "." + FileExtension;
		}
		return $"{tableMetadata.Name}_{batchId}.{FileExtension}";
	}
}
