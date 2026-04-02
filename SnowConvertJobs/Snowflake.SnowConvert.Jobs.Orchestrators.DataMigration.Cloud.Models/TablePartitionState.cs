using System;
using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.DataMigration.Cloud.Models;

[Serializable]
public class TablePartitionState
{
	[JsonProperty("tableName")]
	public string TableName { get; set; } = string.Empty;

	[JsonProperty("hasBeenPreprocessed")]
	public required bool HasBeenPreprocessed { get; set; }

	[JsonProperty("totalPartitions")]
	public int TotalPartitions { get; set; }

	[JsonProperty("partitionsInExtraction")]
	public int PartitionsInExtraction { get; set; }

	[JsonProperty("partitionsInLoading")]
	public int PartitionsInLoading { get; set; }

	[JsonProperty("loadedPartitions")]
	public int LoadedPartitions { get; set; }

	[JsonProperty("failedDuringExtraction")]
	public int FailedPartitions { get; set; }
}
