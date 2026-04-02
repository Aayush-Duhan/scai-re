using System;
using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;

public abstract class JobExecutionResultBase
{
	[JsonProperty(PropertyName = "units")]
	public int Units { get; set; }

	[JsonProperty(PropertyName = "errors")]
	public int Errors { get; set; }

	[JsonProperty(PropertyName = "status", Required = Required.Always)]
	public required JobStatus Status { get; set; }

	[JsonProperty(PropertyName = "startTime")]
	public DateTime StartTime { get; set; }

	[JsonProperty(PropertyName = "endTime")]
	public DateTime EndTime { get; set; }

	[JsonProperty(PropertyName = "executionTimeInMilliseconds")]
	public int ExecutionTimeInMilliseconds { get; set; }
}
