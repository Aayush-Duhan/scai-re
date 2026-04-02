using System;
using Newtonsoft.Json;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;

namespace Snowflake.SnowConvert.Jobs.Infrastructure.Common.Storage.Models;

[Serializable]
public class JobRecord<TOptions> where TOptions : class
{
	[JsonProperty(PropertyName = "jobId", Required = Required.Always)]
	public required string JobId { get; set; }

	[JsonProperty(PropertyName = "migrationProjectId", Required = Required.Always)]
	public required string MigrationProjectId { get; set; }

	[JsonProperty(PropertyName = "status", Required = Required.Always)]
	public required JobStatus Status { get; set; }

	[JsonProperty(PropertyName = "startTime", Required = Required.Always)]
	public required DateTime StartTime { get; set; }

	[JsonProperty(PropertyName = "endTime", NullValueHandling = NullValueHandling.Ignore)]
	public DateTime? EndTime { get; set; }

	[JsonProperty(PropertyName = "options", Required = Required.Always)]
	public required TOptions Options { get; set; }
}
