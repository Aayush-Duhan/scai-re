namespace Snowflake.SnowConvert.Databases.Abstractions.Models.CloudDataMigration;

public class TablePartitionProgress
{
	public required string TableName { get; init; }

	public required bool HasBeenPreprocessed { get; init; }

	public required int TotalPartitions { get; init; }

	public required int PartitionsInExtractionPhase { get; init; }

	public required int PartitionsInLoadingPhase { get; init; }

	public required int LoadedPartitions { get; init; }

	public required int FailedPartitions { get; init; }

	public int PendingPartitions => TotalPartitions - PartitionsInExtractionPhase - PartitionsInLoadingPhase - LoadedPartitions - FailedPartitions;
}
