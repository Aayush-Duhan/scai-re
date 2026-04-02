using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Snowflake.DataMigrator.Core.DataWriters;
using Snowflake.DataMigrator.Core.DbExecutors;
using Snowflake.DataMigrator.Core.FileTransferServices;
using Snowflake.DataMigrator.Core.Infrastructure;
using Snowflake.DataMigrator.Core.Infrastructure.Configuration;
using Snowflake.DataMigrator.Core.Infrastructure.FileSystem;

namespace Snowflake.DataMigrator.Core.Extraction.SqlServer;

public class SqlServerStreamingExtraction : SqlServerBaseExtraction
{
	private readonly int _batchSizeMb;

	private readonly int _maxRowsPerBatchFallback;

	public override string Name => "Streaming extraction";

	private decimal BatchSizeBytes => _batchSizeMb * 1024 * 1024;

	public SqlServerStreamingExtraction([FromKeyedServices("sqlserver")] IDbStreamExecutor dbExecutor, IDataFileWriter dataFileWriter, IColumnCastingProvider columnCastingProvider, IFileSystemService fileSystemService, IFileTransferService fileTransferService, ILogger<SqlServerSingleQueryExtraction> logger, TimeoutConfiguration timeoutConfiguration)
	{
		_003CdbExecutor_003EP = dbExecutor;
		_003CdataFileWriter_003EP = dataFileWriter;
		_003CcolumnCastingProvider_003EP = columnCastingProvider;
		_003Clogger_003EP = logger;
		_batchSizeMb = 250;
		_maxRowsPerBatchFallback = 10000000;
		base._002Ector(fileSystemService, fileTransferService, timeoutConfiguration);
	}

	public override bool Qualifies(TableMetadata tableMetadata)
	{
		return true;
	}

	public override async Task<ExtractionResult> ExtractAsync(TableMetadata tableMetadata, CancellationToken cancellationToken = default(CancellationToken))
	{
		cancellationToken.ThrowIfCancellationRequested();
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		long totalRowsExtracted = 0L;
		string stagePath = SqlServerMigrationHelper.GenerateStageFolderName(tableMetadata);
		_003Clogger_003EP.LogInformation("Starting streaming extraction for table {table}", tableMetadata);
		try
		{
			string query = BuildQuery(tableMetadata);
			int num = 10;
			Channel<string> fileTransferChannel = Channel.CreateBounded<string>(num);
			Task filesUploadAsync = TransferFilesAsync(tableMetadata, num, stagePath, fileTransferChannel, cancellationToken);
			long calculatedBatches = SqlServerBaseExtraction.CalculateBatches(tableMetadata.TotalTableSizeInMb, tableMetadata.AverageRowSizeInBytes, _batchSizeMb, tableMetadata.TotalRows);
			long rowsChunkSize = ((calculatedBatches > 1) ? SqlServerBaseExtraction.CalculateRowsPerBatch(tableMetadata.AverageRowSizeInBytes, BatchSizeBytes) : tableMetadata.TotalRows);
			_003Clogger_003EP.LogInformation($"Calculated a total of {calculatedBatches} batches with {rowsChunkSize} rows per batch for table {tableMetadata}");
			if (rowsChunkSize >= int.MaxValue)
			{
				_003Clogger_003EP.LogWarning($"Total rows per batch {rowsChunkSize} exceeds maximum allowed value. Falling back to {_maxRowsPerBatchFallback} rows per batch.");
				rowsChunkSize = _maxRowsPerBatchFallback;
			}
			long batch = 1L;
			List<Dictionary<string, object?>> rowBuffer = new List<Dictionary<string, object>>((int)rowsChunkSize);
			await foreach (Dictionary<string, object> item3 in _003CdbExecutor_003EP.ExecuteQueryStream(query, null, _timeoutConfiguration.SqlServerStreamingTimeoutSeconds, cancellationToken))
			{
				rowBuffer.Add(item3);
				if (rowBuffer.Count >= rowsChunkSize)
				{
					_003Clogger_003EP.LogDebug("Writing data buffer into parquet files for table {tableMetadata}. Stream Batch #{batch}", tableMetadata, batch);
					string item = await _003CdataFileWriter_003EP.CreateDataFileAsync(rowBuffer, tableMetadata, batch++);
					await fileTransferChannel.Writer.WriteAsync(item, cancellationToken);
					Interlocked.Add(ref totalRowsExtracted, rowBuffer.Count);
					rowBuffer.Clear();
					_003Clogger_003EP.LogInformation("Batch # {Batch}/{CalculatedBatches} extracted successfully for table {Table}", batch - 1, calculatedBatches, tableMetadata);
				}
			}
			if (rowBuffer.Count > 0)
			{
				_003Clogger_003EP.LogDebug("Writing remaining data buffer into parquet files for table {tableMetadata}. Stream Batch #{batch}", tableMetadata, batch);
				string item2 = await _003CdataFileWriter_003EP.CreateDataFileAsync(rowBuffer, tableMetadata, batch);
				await fileTransferChannel.Writer.WriteAsync(item2, cancellationToken);
				totalRowsExtracted += rowBuffer.Count;
				rowBuffer.Clear();
				_003Clogger_003EP.LogInformation("Batch # {Batch}/{CalculatedBatches} extracted successfully for table {Table}", batch, calculatedBatches, tableMetadata);
			}
			fileTransferChannel.Writer.Complete();
			await filesUploadAsync;
			stopwatch.Stop();
			_003Clogger_003EP.LogInformation("Streaming extraction for table {table} completed", tableMetadata);
			return ExtractionResult.Success(tableMetadata, stagePath, stopwatch.Elapsed, totalRowsExtracted, Name);
		}
		catch (Exception ex)
		{
			stopwatch.Stop();
			return ExtractionResult.Failure(tableMetadata, stagePath, Name, stopwatch.Elapsed, totalRowsExtracted, Name + " failed: " + ex.Message);
		}
	}

	private string BuildQuery(TableMetadata tableMetadata)
	{
		List<string> castExpressions = _003CcolumnCastingProvider_003EP.GetCastExpressions(tableMetadata.Columns);
		return $"SELECT {string.Join(", ", castExpressions)}\r\nFROM {SqlServerIdentifierHelper.SanitizeIdentifier(tableMetadata.Schema)}.{SqlServerIdentifierHelper.SanitizeIdentifier(tableMetadata.Name)}\r\nOPTION (MAXDOP 1);";
	}
}
