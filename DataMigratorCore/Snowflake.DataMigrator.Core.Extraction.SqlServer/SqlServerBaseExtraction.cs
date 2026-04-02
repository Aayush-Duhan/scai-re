using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using Snowflake.DataMigrator.Core.FileTransferServices;
using Snowflake.DataMigrator.Core.Infrastructure;
using Snowflake.DataMigrator.Core.Infrastructure.Configuration;
using Snowflake.DataMigrator.Core.Infrastructure.FileSystem;

namespace Snowflake.DataMigrator.Core.Extraction.SqlServer;

public abstract class SqlServerBaseExtraction : IExtractionStrategy
{
	private readonly IFileSystemService _fileSystemService;

	private readonly IFileTransferService _fileTransferService;

	protected readonly TimeoutConfiguration _timeoutConfiguration;

	public abstract string Name { get; }

	protected SqlServerBaseExtraction(IFileSystemService fileSystemService, IFileTransferService fileTransferService, TimeoutConfiguration timeoutConfiguration)
	{
		_fileSystemService = fileSystemService;
		_fileTransferService = fileTransferService;
		_timeoutConfiguration = timeoutConfiguration;
	}

	public virtual bool Qualifies(TableMetadata tableMetadata)
	{
		return tableMetadata.Columns.Any();
	}

	public abstract Task<ExtractionResult> ExtractAsync(TableMetadata tableMetadata, CancellationToken cancellationToken = default(CancellationToken));

	protected static List<string> DetermineSortingColumns(IReadOnlyCollection<ColumnMetadataSqlServer> sqlServerColumns)
	{
		List<string> list = (from c in sqlServerColumns
			where c.IsClusterIndex
			orderby c.KeyOrdinalPosition
			select SqlServerIdentifierHelper.SanitizeIdentifier(c.Name)).ToList();
		List<string> list2 = (from c in sqlServerColumns
			where c.IsPrimaryKey
			orderby c.KeyOrdinalPosition
			select SqlServerIdentifierHelper.SanitizeIdentifier(c.Name)).ToList();
		List<string> list3 = (from c in sqlServerColumns
			where c.IsIdentity
			select SqlServerIdentifierHelper.SanitizeIdentifier(c.Name)).ToList();
		List<string> list4 = (from c in sqlServerColumns
			where c.IsUniqueIndex
			select SqlServerIdentifierHelper.SanitizeIdentifier(c.Name)).ToList();
		return new List<string>[4] { list, list2, list4, list3 }.FirstOrDefault((List<string> source) => source.Any()) ?? new List<string>();
	}

	protected async Task<T> ExecuteWithRetryAsync<T>(Func<int, Task<T>> operation, Func<int, int, string> errorMessageFunc, Action<Exception, int, int>? onRetryAction = null, CancellationToken cancellationToken = default(CancellationToken))
	{
		int delay = 2000;
		int maxRetries = 3;
		int timeoutSeconds = 0;
		for (int attempt = 1; attempt <= maxRetries; attempt++)
		{
			try
			{
				timeoutSeconds = _timeoutConfiguration.CalculateSqlServerRetryTimeout(attempt);
				return await operation(timeoutSeconds);
			}
			catch (Exception arg) when (attempt < maxRetries)
			{
				onRetryAction?.Invoke(arg, attempt, timeoutSeconds);
				await Task.Delay(delay, cancellationToken);
				delay *= 2;
			}
			catch (Exception innerException)
			{
				throw new Exception(errorMessageFunc(attempt, timeoutSeconds), innerException);
			}
		}
		throw new InvalidOperationException("Unexpected retry loop exit");
	}

	protected static long CalculateBatches(decimal totalTableSizeMb, decimal averageRowSizeInBytes, decimal batchSizeMb, long totalRows)
	{
		if (totalTableSizeMb <= batchSizeMb)
		{
			return 1L;
		}
		ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(averageRowSizeInBytes, 0m, "averageRowSizeInBytes");
		decimal batchSizeInBytes = batchSizeMb * 1024m * 1024m;
		long num = CalculateRowsPerBatch(averageRowSizeInBytes, batchSizeInBytes);
		return Convert.ToInt64(Math.Ceiling((decimal)totalRows / (decimal)num));
	}

	protected static long CalculateRowsPerBatch(decimal averageRowSizeInBytes, decimal batchSizeInBytes)
	{
		ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(averageRowSizeInBytes, 0m, "averageRowSizeInBytes");
		if (!(averageRowSizeInBytes > batchSizeInBytes))
		{
			return Convert.ToInt64(batchSizeInBytes / averageRowSizeInBytes);
		}
		return 1L;
	}

	protected async Task TransferFilesAsync(TableMetadata tableMetadata, int filesUploadThreshold, string stagePath, Channel<string> fileTransferChannel, CancellationToken cancellationToken)
	{
		List<string> buffer = new List<string>(filesUploadThreshold);
		string currentFolder = null;
		await foreach (string item in fileTransferChannel.Reader.ReadAllAsync(cancellationToken))
		{
			if (currentFolder == null)
			{
				currentFolder = _fileSystemService.GetParentDirectory(item);
			}
			buffer.Add(item);
			if (buffer.Count >= filesUploadThreshold)
			{
				List<string> filePaths = buffer.ToList();
				buffer.Clear();
				await TransferChunkFilesToStageAsync(tableMetadata, currentFolder, filePaths, stagePath);
			}
		}
		if (buffer.Count > 0 && currentFolder != null)
		{
			await TransferChunkFilesToStageAsync(tableMetadata, currentFolder, buffer, stagePath);
		}
	}

	private async Task TransferChunkFilesToStageAsync(TableMetadata tableMetadata, string localFolderPath, List<string> filePaths, string stagePath)
	{
		string text = _fileSystemService.JoinPaths(new string[2]
		{
			localFolderPath,
			Guid.NewGuid().ToString()
		});
		_fileSystemService.CreateDirectory(text);
		foreach (string filePath in filePaths)
		{
			string destinationPath = _fileSystemService.JoinPaths(new string[2]
			{
				text,
				Path.GetFileName(filePath)
			});
			_fileSystemService.MoveFile(filePath, destinationPath, overwrite: true);
		}
		await _fileTransferService.TransferFolderAsync(text, stagePath);
	}
}
