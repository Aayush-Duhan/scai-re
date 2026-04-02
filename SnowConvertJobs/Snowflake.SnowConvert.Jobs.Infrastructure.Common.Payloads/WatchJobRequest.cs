using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Infrastructure.Common.Payloads;

public class WatchJobRequest<TLoadingOptions>
{
	[JsonProperty(PropertyName = "migrationProjectId", Required = Required.Always)]
	public required string MigrationProjectId { get; set; }

	[JsonProperty(PropertyName = "jobId", Required = Required.Always)]
	public required string JobId { get; set; }

	[JsonProperty(PropertyName = "loadingOptions", Required = Required.Always)]
	public required TLoadingOptions LoadingOptions { get; set; }
}
