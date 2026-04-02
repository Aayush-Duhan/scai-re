using System;
using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.DataMigration.Cloud.Models;

[Serializable]
public class AggregatedPartitionCounts
{
	[JsonProperty("totalPartitions")]
	public int TotalPartitions { get; set; }

	[JsonProperty("pendingPartitions")]
	public int PendingPartitions { get; set; }

	[JsonProperty("extractingPartitions")]
	public int ExtractingPartitions { get; set; }

	[JsonProperty("loadingPartitions")]
	public int LoadingPartitions { get; set; }

	[JsonProperty("loadedPartitions")]
	public int LoadedPartitions { get; set; }

	[JsonProperty("failedPartitions")]
	public int FailedPartitions { get; set; }

	[JsonIgnore]
	public bool HasFailures => FailedPartitions > 0;
}
