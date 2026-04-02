using System;
using Snowflake.DataMigrator.Core.Infrastructure;
using Snowflake.DataMigrator.Core.Infrastructure.Enums;

namespace Snowflake.DataMigrator.Core.Extraction;

public class ExtractionResult
{
	public ExtractionStatus Status { get; }

	public string? StagePath { get; }

	public TimeSpan Duration { get; }

	public long TotalRows { get; }

	public string? Error { get; }

	public string? Strategy { get; }

	public TableMetadata TableMetadata { get; }

	public ExtractionResult(TableMetadata tableMetadata, string? stagePath, ExtractionStatus status, TimeSpan duration, long totalRows, string? strategy, string? error = null)
	{
		TableMetadata = tableMetadata;
		StagePath = stagePath;
		Status = status;
		Duration = duration;
		TotalRows = totalRows;
		Strategy = strategy;
		Error = error;
	}

	public static ExtractionResult Success(TableMetadata tableMetadata, string stagePath, TimeSpan duration, long extractedRows, string strategyName)
	{
		return new ExtractionResult(tableMetadata, stagePath, ExtractionStatus.Success, duration, extractedRows, strategyName);
	}

	public static ExtractionResult Failure(TableMetadata tableMetadata, string? stagePath, string strategyName, TimeSpan duration, long extractedRows, string errorMessage)
	{
		return new ExtractionResult(tableMetadata, stagePath, ExtractionStatus.Failure, duration, extractedRows, strategyName, errorMessage);
	}

	public static ExtractionResult Cancelled(TableMetadata tableMetadata, string? stagePath, TimeSpan duration, string strategyName, long totalRows)
	{
		return new ExtractionResult(tableMetadata, stagePath, ExtractionStatus.Cancelled, duration, totalRows, strategyName, "Extraction was cancelled");
	}
}
