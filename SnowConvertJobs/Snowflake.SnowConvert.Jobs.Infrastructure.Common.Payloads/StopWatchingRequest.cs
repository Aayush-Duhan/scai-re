using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Infrastructure.Common.Payloads;

public class StopWatchingRequest
{
	[JsonProperty(PropertyName = "migrationProjectId", Required = Required.Always)]
	public required string MigrationProjectId { get; set; }

	[JsonProperty(PropertyName = "jobId", Required = Required.Always)]
	public required string JobId { get; set; }
}
