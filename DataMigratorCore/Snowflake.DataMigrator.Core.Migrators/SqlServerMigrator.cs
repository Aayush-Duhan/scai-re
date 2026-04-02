using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.DataMigrator.Core.CopyIntoService;
using Snowflake.DataMigrator.Core.Extraction;
using Snowflake.DataMigrator.Core.Extraction.SqlServer;
using Snowflake.DataMigrator.Core.Infrastructure;
using Snowflake.DataMigrator.Core.Infrastructure.Dtos;
using Snowflake.DataMigrator.Core.Infrastructure.Enums;
using Snowflake.DataMigrator.Core.Infrastructure.Progress;
using Snowflake.DataMigrator.Core.Infrastructure.Telemetry;

namespace Snowflake.DataMigrator.Core.Migrators;

public class SqlServerMigrator : ISourceMigrator
{
	private readonly ILogger<SqlServerMigrator> _logger;

	private readonly IExtractionService _extractionService;

	private readonly ICopyIntoService _copyIntoService;

	private readonly IProgressReporter<TableDataMigrationProgressDto> _progressReporter;

	private readonly MigrationSettings _migrationSettings;

	private readonly IDataMigrationTelemetryService _telemetryService;

	private const int MAX_PARALLEL_EXTRACTIONS = 1;

	private const int MAX_PARALLEL_COPY_INTO = 5;

	private const string COPY_INTO_FILE_FORMAT = "PARQUET";

	public SqlServerMigrator(ICopyIntoService copyIntoService, IExtractionService extractionService, ILogger<SqlServerMigrator> logger, IProgressReporter<TableDataMigrationProgressDto> progressReporter, MigrationSettings migrationSettings, IDataMigrationTelemetryService telemetryService)
	{
		_logger = logger;
		_copyIntoService = copyIntoService;
		_extractionService = extractionService;
		_progressReporter = progressReporter;
		_migrationSettings = migrationSettings;
		_telemetryService = telemetryService;
	}

	public async Task MigrateAsync(CancellationToken cancellationToken)
	{
		_ = 3;
		try
		{
			cancellationToken.ThrowIfCancellationRequested();
			if (_extractionService is SqlServerExtractionService sqlServerExtractionService)
			{
				sqlServerExtractionService.MaxParallelExtractions = 1;
			}
			SemaphoreSlim semaphore = new SemaphoreSlim(5);
			List<Task> copyIntoTasks = new List<Task>();
			_logger.LogInformation("Starting data migration process");
			await foreach (ExtractionResult extractionResult in _extractionService.ExtractTablesAsync(_migrationSettings.Tables, cancellationToken))
			{
				await semaphore.WaitAsync(cancellationToken);
				copyIntoTasks.Add(ProcessExtractionResult(extractionResult, semaphore, cancellationToken));
			}
			await Task.WhenAll(copyIntoTasks);
			_logger.LogInformation("Data Migration process completed");
		}
		catch (OperationCanceledException exception)
		{
			_telemetryService.TrackException(exception, "SqlServerMigrator.MigrateAsync.Cancelled");
			_telemetryService.TrackCustomEvent(TelemetryEventNames.MigrationCancelled, new Dictionary<string, string>
			{
				["Platform"] = _migrationSettings.Platform,
				["Reason"] = "Operation was cancelled"
			});
			_logger.LogError(exception, "Data migration was cancelled.");
			throw;
		}
		catch (Exception ex)
		{
			_telemetryService.TrackException(ex, "SqlServerMigrator.MigrateAsync.CriticalError");
			_telemetryService.TrackCustomEvent(TelemetryEventNames.MigrationCriticalError, new Dictionary<string, string>
			{
				["Platform"] = _migrationSettings.Platform,
				["Error"] = ex.Message,
				["ExceptionType"] = ex.GetType().Name
			});
			_logger.LogError(ex, "Critical error during data migration.");
			throw;
		}
	}

	private async Task ProcessExtractionResult(ExtractionResult extractionResult, SemaphoreSlim semaphore, CancellationToken cancellationToken)
	{
		string tableName = extractionResult.TableMetadata.Schema + "." + extractionResult.TableMetadata.Name;
		try
		{
			cancellationToken.ThrowIfCancellationRequested();
			TrackTableExtraction(extractionResult);
			if (extractionResult.Status != ExtractionStatus.Success)
			{
				_logger.LogWarning($"Table {extractionResult.TableMetadata} was not extracted successfully. Skipping COPY INTO.");
				IProgressReporter<TableDataMigrationProgressDto> progressReporter = _progressReporter;
				string sourceDatabase = extractionResult.TableMetadata.SourceDatabase;
				string schema = extractionResult.TableMetadata.Schema;
				string name = extractionResult.TableMetadata.Name;
				string sourceSchemaName = schema;
				string targetDatabase = extractionResult.TableMetadata.TargetDatabase;
				string targetSchema = extractionResult.TableMetadata.TargetSchema;
				progressReporter.ReportProgress(new TableDataMigrationProgressDto(targetTableName: extractionResult.TableMetadata.TargetName, targetSchemaName: targetSchema, migratedTableRows: 0L, isTableMigrated: false, sourceTableRows: extractionResult.TableMetadata.TotalRows, tableSizeInMb: extractionResult.TableMetadata.TotalTableSizeInMb, sourceDatabase: sourceDatabase, sourceTableName: name, sourceSchemaName: sourceSchemaName, targetDatabase: targetDatabase, errorMessage: extractionResult.Error));
			}
			else
			{
				CopyIntoSettings settings = BuildCopyIntoSettings(extractionResult);
				ReportCopyIntoResult(await _copyIntoService.ExecuteCopyIntoAsync(settings), extractionResult.TableMetadata);
			}
		}
		catch (Exception ex)
		{
			_telemetryService.TrackException(ex, "ProcessExtractionResult." + tableName);
			_telemetryService.TrackTableMigrationEvent(TelemetryEventNames.CopyIntoFail, new Dictionary<string, string>
			{
				["Table"] = tableName,
				["Error"] = ex.Message,
				["ExceptionType"] = ex.GetType().Name
			});
			IProgressReporter<TableDataMigrationProgressDto> progressReporter2 = _progressReporter;
			string sourceDatabase2 = extractionResult.TableMetadata.SourceDatabase;
			string targetSchema = extractionResult.TableMetadata.Schema;
			string name2 = extractionResult.TableMetadata.Name;
			string sourceSchemaName2 = targetSchema;
			string targetDatabase2 = extractionResult.TableMetadata.TargetDatabase;
			string schema = extractionResult.TableMetadata.TargetSchema;
			progressReporter2.ReportProgress(new TableDataMigrationProgressDto(targetTableName: extractionResult.TableMetadata.TargetName, targetSchemaName: schema, migratedTableRows: 0L, isTableMigrated: false, sourceTableRows: extractionResult.TableMetadata.TotalRows, tableSizeInMb: extractionResult.TableMetadata.TotalTableSizeInMb, sourceDatabase: sourceDatabase2, sourceTableName: name2, sourceSchemaName: sourceSchemaName2, targetDatabase: targetDatabase2, errorMessage: ex.Message));
			_logger.LogError(ex, "Unexpected error in copy into service.");
		}
		finally
		{
			semaphore.Release();
		}
	}

	private CopyIntoSettings BuildCopyIntoSettings(ExtractionResult extractionResult)
	{
		return new CopyIntoSettings
		{
			TableMetadata = extractionResult.TableMetadata,
			StagePath = extractionResult.StagePath,
			Purge = _migrationSettings.Purge,
			MatchByColumnName = "CASE_INSENSITIVE",
			FileFormatOptions = new Dictionary<string, object>
			{
				{ "TYPE", "PARQUET" },
				{ "BINARY_AS_TEXT", false },
				{ "USE_VECTORIZED_SCANNER", true }
			}
		};
	}

	private void ReportCopyIntoResult(CopyIntoSummary summary, TableMetadata tableMetadata)
	{
		bool flag = summary.TotalErrorsSeen > 0 || summary.TotalFailedFiles > 0;
		IProgressReporter<TableDataMigrationProgressDto> progressReporter = _progressReporter;
		string sourceDatabase = tableMetadata.SourceDatabase;
		string schema = tableMetadata.Schema;
		string name = tableMetadata.Name;
		string targetDatabase = tableMetadata.TargetDatabase;
		string targetSchema = tableMetadata.TargetSchema;
		progressReporter.ReportProgress(new TableDataMigrationProgressDto(targetTableName: tableMetadata.TargetName, targetSchemaName: targetSchema, migratedTableRows: summary.TotalRowsLoaded, tableSizeInMb: tableMetadata.TotalTableSizeInMb, sourceDatabase: sourceDatabase, sourceTableName: name, sourceSchemaName: schema, targetDatabase: targetDatabase, isTableMigrated: !flag, errorMessage: null, sourceTableRows: tableMetadata.TotalRows));
		_telemetryService.TrackTableMigrationEvent(TelemetryEventNames.CopyInto, new Dictionary<string, string>
		{
			["SourceTable"] = tableMetadata.Name,
			["TargetTable"] = tableMetadata.TargetName,
			["TotalRowsLoaded"] = summary.TotalRowsLoaded.ToString(),
			["ErrorsSeen"] = summary.TotalErrorsSeen.ToString(),
			["FailedFiles"] = summary.TotalFailedFiles.ToString(),
			["IsSuccessful"] = (summary != null && summary.TotalErrorsSeen == 0 && summary.TotalFailedFiles == 0).ToString(),
			["TotalFilesProcessed"] = summary.TotalFilesProcessed.ToString(),
			["TotalRowsParsed"] = summary.TotalRowsParsed.ToString()
		});
	}

	private void TrackTableExtraction(ExtractionResult extractionResult)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>
		{
			["Status"] = extractionResult.Status.ToString(),
			["ExtractedRows"] = extractionResult.TotalRows.ToString(),
			["Strategy"] = extractionResult.Strategy ?? "Unknown",
			["Duration"] = extractionResult.Duration.TotalSeconds.ToString("F2"),
			["SourceTable"] = extractionResult.TableMetadata.Name
		};
		if (extractionResult.Status == ExtractionStatus.Failure)
		{
			dictionary["Error"] = extractionResult.Error ?? "Unknown extraction error";
		}
		_telemetryService.TrackTableMigrationEvent(TelemetryEventNames.TableDataExtraction, dictionary);
	}
}
