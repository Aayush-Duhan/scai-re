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

public class SqlServerSingleQueryExtraction : SqlServerBaseExtraction
{
	private readonly decimal _batchSizeMb;

	public override string Name => "Single Query Extraction";

	public SqlServerSingleQueryExtraction([FromKeyedServices("sqlserver")] IDbExecutor dbExecutor, IDataFileWriter dataFileWriter, IFileSystemService fileSystemService, IColumnCastingProvider columnCastingProvider, IFileTransferService fileTransferService, ILogger<SqlServerSingleQueryExtraction> logger, TimeoutConfiguration timeoutConfiguration)
	{
		_003CdbExecutor_003EP = dbExecutor;
		_003CdataFileWriter_003EP = dataFileWriter;
		_003CcolumnCastingProvider_003EP = columnCastingProvider;
		_003Clogger_003EP = logger;
		_batchSizeMb = 250m;
		base._002Ector(fileSystemService, fileTransferService, timeoutConfiguration);
	}

	public override bool Qualifies(TableMetadata tableMetadata)
	{
		IEnumerable<ColumnMetadataSqlServer> source = tableMetadata.Columns.Cast<ColumnMetadataSqlServer>();
		if (tableMetadata.TotalTableSizeInMb <= _batchSizeMb)
		{
			return source.Any((ColumnMetadataSqlServer c) => c.IsDeterministicSortColumn());
		}
		return false;
	}

	public override async Task<ExtractionResult> ExtractAsync(TableMetadata tableMetadata, CancellationToken cancellationToken = default(CancellationToken))
	{
		_003Clogger_003EP.LogDebug($"Starting full extraction for table {tableMetadata}");
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		string stagePath = SqlServerMigrationHelper.GenerateStageFolderName(tableMetadata);
		try
		{
			Channel<string> fileTransferChannel = Channel.CreateBounded<string>(1);
			Task filesUploadAsync = TransferFilesAsync(tableMetadata, 1, stagePath, fileTransferChannel, cancellationToken);
			string extractionQuery = GetExtractionQuery(tableMetadata);
			List<Dictionary<string, object?>> data = await GetDataWithRetryAsync(extractionQuery, tableMetadata, cancellationToken);
			string item = await _003CdataFileWriter_003EP.CreateDataFileAsync(data, tableMetadata, null);
			await fileTransferChannel.Writer.WriteAsync(item, cancellationToken);
			fileTransferChannel.Writer.Complete();
			await filesUploadAsync;
			stopwatch.Stop();
			_003Clogger_003EP.LogDebug($"Full extraction for table {tableMetadata} completed");
			return ExtractionResult.Success(tableMetadata, stagePath, stopwatch.Elapsed, data.Count, Name);
		}
		catch (Exception ex)
		{
			stopwatch.Stop();
			return ExtractionResult.Failure(tableMetadata, stagePath, Name, stopwatch.Elapsed, 0L, Name + " failed: " + ex.Message);
		}
	}

	private string GetExtractionQuery(TableMetadata tableMetadata)
	{
		List<string> values = SqlServerBaseExtraction.DetermineSortingColumns(tableMetadata.Columns.Cast<ColumnMetadataSqlServer>().ToList());
		string value = string.Join(", ", values);
		List<string> castExpressions = _003CcolumnCastingProvider_003EP.GetCastExpressions(tableMetadata.Columns);
		return $"SELECT {string.Join(", ", castExpressions)}\r\n   FROM {SqlServerIdentifierHelper.SanitizeIdentifier(tableMetadata.Schema)}.{SqlServerIdentifierHelper.SanitizeIdentifier(tableMetadata.Name)} \r\nORDER BY {value}";
	}

	private async Task<List<Dictionary<string, object?>>> GetDataWithRetryAsync(string query, TableMetadata tableMetadata, CancellationToken cancellationToken)
	{
		return await ExecuteWithRetryAsync((int timeoutSeconds) => _003CdbExecutor_003EP.ExecuteQueryAsync(query, null, timeoutSeconds), (int attempt, int timeoutSeconds) => $"Full extraction failed for table {tableMetadata} after {attempt} attempts with timeout {timeoutSeconds}s.", delegate(Exception ex, int attempt, int timeoutSeconds)
		{
			_003Clogger_003EP.LogError(ex, $"Retrying full extraction for table {tableMetadata}. Attempt: {attempt}. Timeout: {timeoutSeconds}s Error: {ex.Message}");
		}, cancellationToken);
	}
}
