using System;
using Snowflake.DataMigrator.Core.Infrastructure.Dtos;
using Snowflake.DataMigrator.Core.Infrastructure.Progress;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Databases.Abstractions.Models;
using Snowflake.SnowConvert.Databases.Core.Identifiers;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.DataMigration.Models;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.DataMigration;

public class DataMigrationProgressReporter : IProgressReporter<TableDataMigrationProgressDto>
{
	private readonly JobContext<DataMigrationStateData> jobContext;

	private readonly DataMigrationResult result;

	private readonly DbType sourceDbType;

	public DataMigrationProgressReporter(JobContext<DataMigrationStateData> jobContext, DataMigrationResult result, DbType sourceDbType)
	{
		this.jobContext = jobContext;
		this.result = result;
		this.sourceDbType = sourceDbType;
	}

	private string GetCodeUnitId(TableDataMigrationProgressDto progressMetadata)
	{
		return sourceDbType switch
		{
			DbType.SqlServer => SqlIdentifiers.GetFullyQualifiedName(ObjectSelector.Table(progressMetadata.SourceTableName, progressMetadata.SourceSchemaName, progressMetadata.SourceDatabase), sourceDbType), 
			DbType.Redshift => $"{RedshiftIdentifiers.QuoteIdentifierPart(progressMetadata.SourceDatabase)}.{RedshiftIdentifiers.QuoteIdentifierPart(progressMetadata.SourceSchemaName)}.{RedshiftIdentifiers.QuoteIdentifierPart(progressMetadata.SourceTableName)}", 
			_ => string.Empty, 
		};
	}

	public void ReportProgress(TableDataMigrationProgressDto progressMetadata)
	{
		jobContext.ReportProgress(delegate(JobState<DataMigrationStateData> jobState)
		{
			JobState<DataMigrationStateData> jobState2 = jobState.Clone();
			string codeUnitId = GetCodeUnitId(progressMetadata);
			TableMigrationResult item = new TableMigrationResult
			{
				ObjectName = codeUnitId,
				SourceDatabase = progressMetadata.SourceDatabase,
				TargetDatabase = progressMetadata.TargetDatabase,
				SourceSchemaName = progressMetadata.SourceSchemaName,
				TargetSchemaName = progressMetadata.TargetSchemaName,
				SourceTableName = progressMetadata.SourceTableName,
				TargetTableName = progressMetadata.TargetTableName,
				SourceTableRows = progressMetadata.SourceTableRows,
				MigratedTableRows = progressMetadata.MigratedTableRows,
				Migrated = progressMetadata.IsTableMigrated,
				RowsMigrated = progressMetadata.MigratedTableRows,
				DataSizeBytes = (long)(progressMetadata.TableSizeInMb * 1024m * 1024m),
				ErrorMessage = progressMetadata.ErrorMessage
			};
			result.TableResults.Add(item);
			jobState2.Data.ProcessedTables++;
			jobState2.Percentage = 100f * (float)jobState2.Data.ProcessedTables / (float)jobState.Data.TotalTables;
			jobState2.Status = JobStatus.InProgress;
			jobState2.Data.Phase = DataMigrationPhase.DataTransfer;
			jobState2.Data.Timestamp = DateTime.UtcNow;
			jobState2.Data.CurrentTable = progressMetadata.SourceTableName;
			jobState2.Data.TotalRows = progressMetadata.SourceTableRows;
			jobState2.Data.RowsMigrated = progressMetadata.MigratedTableRows;
			if (!progressMetadata.IsTableMigrated)
			{
				jobState2.Data.FailedTables++;
			}
			if (progressMetadata.ErrorMessage != null)
			{
				jobState2.Data.ErrorMessages.Add(progressMetadata.ErrorMessage);
			}
			return jobState2;
		});
	}
}
