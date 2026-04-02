using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Infrastructure.Common.Payloads;

public class CancelAsyncJobRequest
{
	[JsonProperty(PropertyName = "migrationProjectId", Required = Required.Always)]
	public required string MigrationProjectId { get; set; }

	[JsonProperty(PropertyName = "jobId", Required = Required.Always)]
	public required string JobId { get; set; }

	[JsonProperty(PropertyName = "credentialsId", Required = Required.Always)]
	public required string CredentialsId { get; set; }
}
