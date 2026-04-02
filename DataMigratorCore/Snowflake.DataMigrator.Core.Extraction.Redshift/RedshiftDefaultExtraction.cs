using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Snowflake.DataMigrator.Core.DbExecutors;
using Snowflake.DataMigrator.Core.Infrastructure;
using Snowflake.DataMigrator.Core.Infrastructure.Configuration;
using Snowflake.DataMigrator.Core.Infrastructure.Enums;
using Snowflake.DataMigrator.Core.Infrastructure.Extensions;

namespace Snowflake.DataMigrator.Core.Extraction.Redshift;

public class RedshiftDefaultExtraction : RedshiftBaseExtraction
{
	private readonly IDbExecutor _dbExecutor;

	private readonly IColumnCastingProvider _columnCastingProvider;

	private readonly RedshiftMigrationSettings _migrationSettings;

	private readonly ILogger<RedshiftDefaultExtraction> _logger;

	public override string Name => "Default Extraction";

	public RedshiftDefaultExtraction([FromKeyedServices("redshift")] IDbExecutor dbExecutor, [FromKeyedServices("UNLOAD")] IColumnCastingProvider columnCastingProvider, ILogger<RedshiftDefaultExtraction> logger, MigrationSettings migrationSettings, TimeoutConfiguration timeoutConfiguration)
		: base(timeoutConfiguration)
	{
		_dbExecutor = dbExecutor;
		_columnCastingProvider = columnCastingProvider;
		_migrationSettings = (RedshiftMigrationSettings)migrationSettings;
		_logger = logger;
	}

	public override async Task<ExtractionResult> ExtractAsync(TableMetadata tableMetadata, CancellationToken cancellationToken = default(CancellationToken))
	{
		cancellationToken.ThrowIfCancellationRequested();
		TableMetadataRedshift redshiftTableMetadata = (TableMetadataRedshift)tableMetadata;
		string iamRole = _migrationSettings.IamRole;
		string tablePath = _migrationSettings.GetTableStagePath(tableMetadata);
		if (!redshiftTableMetadata.IsSnowflakeCompatible)
		{
			return new ExtractionResult(tableMetadata, tablePath, ExtractionStatus.Failure, TimeSpan.FromSeconds(0L), redshiftTableMetadata.TotalRows, Name);
		}
		string value = string.Join(',', _columnCastingProvider.GetCastExpressions(redshiftTableMetadata.Columns));
		string value2 = RedshiftIdentifierHelper.NormalizeIdentifier(redshiftTableMetadata.Schema);
		string value3 = RedshiftIdentifierHelper.NormalizeIdentifier(redshiftTableMetadata.Name);
		string sql = $"UNLOAD ('SELECT {value} FROM {value2}.{value3}')\r\nTO '{tablePath}'\r\nIAM_ROLE '{iamRole}'\r\nFORMAT AS PARQUET\r\nMAXFILESIZE AS 100 MB\r\nALLOWOVERWRITE;";
		DateTime startTime = DateTime.UtcNow;
		try
		{
			await _dbExecutor.ExecuteNonQueryAsync(sql, null, _timeoutConfiguration.RedshiftUnloadTimeoutSeconds);
			DateTime utcNow = DateTime.UtcNow;
			return new ExtractionResult(tableMetadata, tablePath, ExtractionStatus.Success, TimeSpan.FromSeconds((utcNow - startTime).Seconds), redshiftTableMetadata.TotalRows, Name);
		}
		catch (Exception ex)
		{
			_logger.LogError($"Failed to extract table {redshiftTableMetadata} from Redshift to stage {tablePath}.", ex);
			DateTime utcNow2 = DateTime.UtcNow;
			return new ExtractionResult(tableMetadata, tablePath, ExtractionStatus.Failure, TimeSpan.FromSeconds((utcNow2 - startTime).Seconds), redshiftTableMetadata.TotalRows, Name, ex.Message);
		}
	}
}
