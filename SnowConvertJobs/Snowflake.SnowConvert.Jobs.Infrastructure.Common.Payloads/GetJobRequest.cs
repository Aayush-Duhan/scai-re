using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Infrastructure.Common.Payloads;

public class GetJobRequest
{
	[JsonProperty(PropertyName = "migrationProjectId")]
	public required string MigrationProjectId { get; set; }

	[JsonProperty(PropertyName = "jobId")]
	public required string JobId { get; set; }
}
