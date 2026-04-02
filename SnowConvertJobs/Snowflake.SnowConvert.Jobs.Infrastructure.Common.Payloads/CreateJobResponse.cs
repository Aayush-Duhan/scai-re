using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Infrastructure.Common.Payloads;

public class CreateJobResponse
{
	[JsonProperty(PropertyName = "jobId", Required = Required.Always)]
	public string JobId { get; set; }
}
