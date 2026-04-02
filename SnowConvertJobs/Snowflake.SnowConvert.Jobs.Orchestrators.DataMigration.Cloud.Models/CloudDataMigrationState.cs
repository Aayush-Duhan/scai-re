using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Snowflake.SnowConvert.Databases.Abstractions.Models.CloudDataMigration;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Interfaces;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.DataMigration.Cloud.Models;

[Serializable]
public class CloudDataMigrationState : ICloneable<CloudDataMigrationState>
{
	[JsonProperty("timestamp")]
	public DateTime Timestamp { get; set; } = DateTime.UtcNow;

	[JsonProperty("workflowName")]
	public string? WorkflowName { get; set; }

	[JsonProperty("isFinished")]
	public bool IsFinished { get; set; }

	[JsonProperty("workflowStatus")]
	public DataMigrationWorkflow.WorkflowStatus WorkflowStatus { get; set; }

	[JsonProperty("totalTables")]
	public int TotalTables { get; set; }

	[JsonProperty("preprocessedTables")]
	public required int PreprocessedTables { get; set; }

	[JsonProperty("tablePartitions")]
	public List<TablePartitionState> TablePartitions { get; set; } = new List<TablePartitionState>();

	[JsonProperty("aggregatedCounts")]
	public AggregatedPartitionCounts AggregatedCounts { get; set; } = new AggregatedPartitionCounts();

	[JsonProperty("totalPartitions")]
	public int TotalPartitions
	{
		get
		{
			return AggregatedCounts.TotalPartitions;
		}
		set
		{
			AggregatedCounts.TotalPartitions = value;
		}
	}

	[JsonProperty("processedPartitions")]
	public int ProcessedPartitions
	{
		get
		{
			return AggregatedCounts.LoadedPartitions;
		}
		set
		{
			AggregatedCounts.LoadedPartitions = value;
		}
	}

	[JsonIgnore]
	public double TablePreprocessingPercentage
	{
		get
		{
			if (TotalTables <= 0)
			{
				return 0.0;
			}
			return (double)PreprocessedTables / (double)TotalTables * 100.0;
		}
	}

	[JsonIgnore]
	public bool AllTablesPreprocessed
	{
		get
		{
			if (TotalTables > 0)
			{
				return PreprocessedTables >= TotalTables;
			}
			return false;
		}
	}

	public CloudDataMigrationState Clone()
	{
		return new CloudDataMigrationState
		{
			Timestamp = Timestamp,
			WorkflowName = WorkflowName,
			IsFinished = IsFinished,
			WorkflowStatus = WorkflowStatus,
			TotalTables = TotalTables,
			PreprocessedTables = PreprocessedTables,
			TablePartitions = TablePartitions.Select((TablePartitionState t) => new TablePartitionState
			{
				TableName = t.TableName,
				HasBeenPreprocessed = t.HasBeenPreprocessed,
				TotalPartitions = t.TotalPartitions,
				PartitionsInExtraction = t.PartitionsInExtraction,
				PartitionsInLoading = t.PartitionsInLoading,
				LoadedPartitions = t.LoadedPartitions,
				FailedPartitions = t.FailedPartitions
			}).ToList(),
			AggregatedCounts = new AggregatedPartitionCounts
			{
				TotalPartitions = AggregatedCounts.TotalPartitions,
				PendingPartitions = AggregatedCounts.PendingPartitions,
				ExtractingPartitions = AggregatedCounts.ExtractingPartitions,
				LoadingPartitions = AggregatedCounts.LoadingPartitions,
				LoadedPartitions = AggregatedCounts.LoadedPartitions,
				FailedPartitions = AggregatedCounts.FailedPartitions
			}
		};
	}
}
