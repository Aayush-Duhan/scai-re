using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Infrastructure.Common.Payloads;

public class CreateJobRequest<TOptions>
{
	[JsonProperty(PropertyName = "migrationProjectId", Required = Required.Always)]
	public required string MigrationProjectId { get; set; }

	[JsonProperty(PropertyName = "options", Required = Required.Always)]
	public required TOptions Options { get; set; }
}
