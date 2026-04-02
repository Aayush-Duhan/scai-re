using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.DataMigrator.Core.CopyIntoService;
using Snowflake.DataMigrator.Core.Extraction;
using Snowflake.DataMigrator.Core.Infrastructure;
using Snowflake.DataMigrator.Core.Infrastructure.Dtos;
using Snowflake.DataMigrator.Core.Infrastructure.Enums;
using Snowflake.DataMigrator.Core.Infrastructure.Progress;
using Snowflake.DataMigrator.Core.Infrastructure.Telemetry;

namespace Snowflake.DataMigrator.Core.Migrators;

public class RedshiftMigrator : ISourceMigrator
{
	private readonly ILogger<RedshiftMigrator> _logger;

	private readonly IExtractionService _extractionService;

	private readonly ICopyIntoService _copyIntoService;

	private readonly IProgressReporter<TableDataMigrationProgressDto> _progressReporter;

	private readonly IDataMigrationTelemetryService _telemetryService;

	private readonly MigrationSettings _migrationSettings;

	private const string COPY_INTO_FILE_FORMAT = "PARQUET";

	public RedshiftMigrator(ILogger<RedshiftMigrator> logger, ICopyIntoService copyIntoService, IExtractionService extractionService, IProgressReporter<TableDataMigrationProgressDto> progressReporter, IDataMigrationTelemetryService telemetryService, MigrationSettings migrationSettings)
	{
		_logger = logger;
		_copyIntoService = copyIntoService;
		_extractionService = extractionService;
		_progressReporter = progressReporter;
		_telemetryService = telemetryService;
		_migrationSettings = migrationSettings;
	}

	private async Task ExecuteMigration()
	{
		_logger.LogInformation("Starting data migration process");
		IAsyncEnumerable<ExtractionResult> asyncEnumerable = _extractionService.ExtractTablesAsync(_migrationSettings.Tables);
		await foreach (ExtractionResult result in asyncEnumerable)
		{
			if (result.Status != ExtractionStatus.Success)
			{
				_logger.LogError($"Error during extraction of table {result.TableMetadata.Schema}.{result.TableMetadata.Name}: {result.Error}");
				ReportExtractionFailureResult(result);
				continue;
			}
			TrackTableExtraction(result);
			TableMetadataRedshift tableMetadataRedshift = (TableMetadataRedshift)result.TableMetadata;
			if (!tableMetadataRedshift.IsSnowflakeCompatible)
			{
				_logger.LogError($"Skipped COPY INTO for table {tableMetadataRedshift}. It is not compatible with Snowflake.");
				_telemetryService.TrackTableMigrationEvent(TelemetryEventNames.CopyIntoSkipped, new Dictionary<string, string>
				{
					["Reason"] = "Table is not Snowflake compatible",
					["SourceTable"] = tableMetadataRedshift.Name
				});
				ReportCopyIntoResult(CreateFailureCopyIntoResult(result.StagePath), result.TableMetadata);
			}
			else
			{
				CopyIntoSettings settings = BuildCopyIntoSettings(result);
				ReportCopyIntoResult(await _copyIntoService.ExecuteCopyIntoAsync(settings), result.TableMetadata);
			}
		}
	}

	private CopyIntoSettings BuildCopyIntoSettings(ExtractionResult result)
	{
		return new CopyIntoSettings
		{
			TableMetadata = result.TableMetadata,
			StagePath = result.StagePath,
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
		progressReporter.ReportProgress(new TableDataMigrationProgressDto(sourceTableName: tableMetadata.Name, sourceSchemaName: schema, targetDatabase: tableMetadata.TargetDatabase, targetSchemaName: tableMetadata.TargetSchema, sourceDatabase: sourceDatabase, targetTableName: tableMetadata.TargetName, migratedTableRows: summary.TotalRowsLoaded, isTableMigrated: !flag, errorMessage: null, sourceTableRows: tableMetadata.TotalRows, tableSizeInMb: tableMetadata.TotalTableSizeInMb));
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

	private static CopyIntoSummary CreateFailureCopyIntoResult(string stagePath)
	{
		CopyIntoSummary obj = new CopyIntoSummary
		{
			TotalFilesProcessed = 0,
			TotalRowsParsed = 0L,
			TotalRowsLoaded = 0L,
			TotalErrorsSeen = 1
		};
		int num = 1;
		List<string> list = new List<string>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<string> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = stagePath;
		obj.FailedFiles = list;
		return obj;
	}

	private void ReportExtractionFailureResult(ExtractionResult result)
	{
		IProgressReporter<TableDataMigrationProgressDto> progressReporter = _progressReporter;
		string sourceDatabase = result.TableMetadata.SourceDatabase;
		string schema = result.TableMetadata.Schema;
		string name = result.TableMetadata.Name;
		string targetDatabase = result.TableMetadata.TargetDatabase;
		string targetSchema = result.TableMetadata.TargetSchema;
		progressReporter.ReportProgress(new TableDataMigrationProgressDto(targetTableName: result.TableMetadata.TargetName, targetSchemaName: targetSchema, migratedTableRows: 0L, isTableMigrated: false, sourceTableRows: result.TableMetadata.TotalRows, tableSizeInMb: result.TableMetadata.TotalTableSizeInMb, sourceDatabase: sourceDatabase, sourceTableName: name, sourceSchemaName: schema, targetDatabase: targetDatabase, errorMessage: result.Error));
	}

	public async Task MigrateAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		try
		{
			await ExecuteMigration();
		}
		catch (Exception ex)
		{
			_logger.LogError("Error during migration: " + ex.Message);
			_telemetryService.TrackException(ex, "RedshiftMigrator.MigrateAsync.CriticalError");
			_telemetryService.TrackCustomEvent(TelemetryEventNames.MigrationCriticalError, new Dictionary<string, string>
			{
				["Platform"] = _migrationSettings.Platform,
				["Error"] = ex.Message,
				["ExceptionType"] = ex.GetType().Name
			});
			throw;
		}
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
