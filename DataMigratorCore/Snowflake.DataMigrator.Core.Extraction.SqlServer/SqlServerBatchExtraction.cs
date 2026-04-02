using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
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

public class SqlServerBatchExtraction : SqlServerBaseExtraction
{
	private readonly int _batchSizeMb;

	private readonly int _maxBatchesInParallel;

	private readonly int _maxFilesTransferInParallel;

	private decimal BatchSizeBytes => _batchSizeMb * 1024 * 1024;

	public override string Name => "Batch Extraction";

	public SqlServerBatchExtraction([FromKeyedServices("sqlserver")] IDbExecutor dbExecutor, IDataFileWriter dataFileWriter, IColumnCastingProvider columnCastingProvider, IFileTransferService fileTransferService, IFileSystemService fileSystemService, ILogger<SqlServerBatchExtraction> logger, TimeoutConfiguration timeoutConfiguration)
	{
		_003CdbExecutor_003EP = dbExecutor;
		_003CdataFileWriter_003EP = dataFileWriter;
		_003CcolumnCastingProvider_003EP = columnCastingProvider;
		_003Clogger_003EP = logger;
		_batchSizeMb = 150;
		_maxBatchesInParallel = 4;
		_maxFilesTransferInParallel = 10;
		base._002Ector(fileSystemService, fileTransferService, timeoutConfiguration);
	}

	public override bool Qualifies(TableMetadata tableMetadata)
	{
		IEnumerable<ColumnMetadataSqlServer> source = tableMetadata.Columns.Cast<ColumnMetadataSqlServer>();
		if (tableMetadata.TotalTableSizeInMb > 250m)
		{
			return source.Any((ColumnMetadataSqlServer c) => c.IsDeterministicSortColumn());
		}
		return false;
	}

	public override async Task<ExtractionResult> ExtractAsync(TableMetadata tableMetadata, CancellationToken cancellationToken = default(CancellationToken))
	{
		cancellationToken.ThrowIfCancellationRequested();
		_003Clogger_003EP.LogInformation($"Starting batch extraction for table {tableMetadata}");
		int totalExtractedRows = 0;
		string stagePath = SqlServerMigrationHelper.GenerateStageFolderName(tableMetadata);
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		Channel<string> fileTransferChannel = Channel.CreateBounded<string>(_maxFilesTransferInParallel);
		try
		{
			Task transferFilesTask = TransferFilesAsync(tableMetadata, _maxFilesTransferInParallel, stagePath, fileTransferChannel, cancellationToken);
			long rowsPerBatch = SqlServerBaseExtraction.CalculateRowsPerBatch(tableMetadata.AverageRowSizeInBytes, BatchSizeBytes);
			long totalBatches = SqlServerBaseExtraction.CalculateBatches(tableMetadata.TotalTableSizeInMb, tableMetadata.AverageRowSizeInBytes, _batchSizeMb, tableMetadata.TotalRows);
			_003Clogger_003EP.LogInformation($"Calculated a total of {totalBatches} batches with {rowsPerBatch} rows per batch for table {tableMetadata}");
			string query = BuildQuery(tableMetadata);
			await Parallel.ForEachAsync(LongRange(1L, totalBatches), new ParallelOptions
			{
				MaxDegreeOfParallelism = _maxBatchesInParallel,
				CancellationToken = cancellationToken
			}, async delegate(long batchNumber, CancellationToken _)
			{
				_ = 2;
				try
				{
					_003Clogger_003EP.LogDebug("Starting batch {batch} of {totalBatches} for table {table}", batchNumber, totalBatches, tableMetadata);
					List<Dictionary<string, object?>> data = await ExtractBatchWithRetryAsync(query, rowsPerBatch, batchNumber, tableMetadata, cancellationToken);
					string item = await _003CdataFileWriter_003EP.CreateDataFileAsync(data, tableMetadata, batchNumber);
					await fileTransferChannel.Writer.WriteAsync(item, cancellationToken);
					Interlocked.Add(ref totalExtractedRows, data.Count);
					_003Clogger_003EP.LogDebug("Finished batch {batch} of {totalBatches} for table {table}", batchNumber, totalBatches, tableMetadata);
				}
				catch (Exception exception)
				{
					_003Clogger_003EP.LogError(exception, $"Error extracting batch {batchNumber} for table {tableMetadata}");
					throw;
				}
			});
			fileTransferChannel.Writer.Complete();
			await transferFilesTask;
			stopwatch.Stop();
			_003Clogger_003EP.LogDebug($"Batch extraction for table {tableMetadata} completed.");
			return ExtractionResult.Success(tableMetadata, stagePath, stopwatch.Elapsed, totalExtractedRows, Name);
		}
		catch (Exception ex)
		{
			stopwatch.Stop();
			return ExtractionResult.Failure(tableMetadata, stagePath, Name, stopwatch.Elapsed, totalExtractedRows, Name + " failed: " + ex.Message);
		}
	}

	private string BuildQuery(TableMetadata tableMetadata)
	{
		List<string> castExpressions = _003CcolumnCastingProvider_003EP.GetCastExpressions(tableMetadata.Columns);
		List<string> values = SqlServerBaseExtraction.DetermineSortingColumns(tableMetadata.Columns.Cast<ColumnMetadataSqlServer>().ToList());
		string value = string.Join(", ", values);
		return $"WITH NumberedRows AS\r\n(\r\n    SELECT \r\n        {string.Join(", ", castExpressions)},\r\n        ROW_NUMBER() OVER (ORDER BY {value}) AS RowNum\r\n    FROM {SqlServerIdentifierHelper.SanitizeIdentifier(tableMetadata.Schema)}.{SqlServerIdentifierHelper.SanitizeIdentifier(tableMetadata.Name)}\r\n)\r\nSELECT *\r\nFROM NumberedRows\r\nWHERE RowNum BETWEEN @RowStart AND @RowEnd\r\nOPTION (MAXDOP 2);";
	}

	private async Task<List<Dictionary<string, object?>>> ExtractBatchWithRetryAsync(string query, long rowsPerBatch, long batchNumber, TableMetadata tableMetadata, CancellationToken cancellationToken)
	{
		long num = (batchNumber - 1) * rowsPerBatch + 1;
		long num2 = batchNumber * rowsPerBatch;
		Dictionary<string, object> parameters = new Dictionary<string, object>
		{
			{ "RowStart", num },
			{ "RowEnd", num2 }
		};
		return await ExecuteWithRetryAsync((int timeoutSeconds) => _003CdbExecutor_003EP.ExecuteQueryAsync(query, parameters, timeoutSeconds), (int attempt, int timeoutSeconds) => $"Batch extraction failed for table {tableMetadata}. Attempt: {attempt}. Batch number {batchNumber}. Timeout: {timeoutSeconds}s.", delegate(Exception ex, int attempt, int timeoutSeconds)
		{
			_003Clogger_003EP.LogError($"Batch extraction failed for table {tableMetadata}. Attempt: {attempt}. Timeout: {timeoutSeconds}s Error: {ex.Message}");
		}, cancellationToken);
	}

	private IEnumerable<long> LongRange(long start, long count)
	{
		for (long i = start; i < start + count; i++)
		{
			yield return i;
		}
	}
}
