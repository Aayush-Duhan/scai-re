using System;
using Newtonsoft.Json;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Interfaces;

namespace Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;

public class JobState<TData> : ICloneable<JobState<TData>> where TData : ICloneable<TData>
{
	[JsonProperty(PropertyName = "migrationProjectId")]
	public required string MigrationProjectId { get; set; } = string.Empty;

	[JsonProperty(PropertyName = "jobId")]
	public required string JobId { get; set; } = string.Empty;

	[JsonProperty(PropertyName = "percentage")]
	public float Percentage { get; set; }

	[JsonProperty(PropertyName = "status")]
	public JobStatus Status { get; set; }

	[JsonProperty(PropertyName = "currentAction")]
	public required string Message { get; set; } = string.Empty;

	[JsonProperty(PropertyName = "timestamp", NullValueHandling = NullValueHandling.Ignore)]
	public DateTime Timestamp { get; set; } = DateTime.UtcNow;

	[JsonProperty(PropertyName = "data", NullValueHandling = NullValueHandling.Ignore)]
	public required TData Data { get; set; }

	public JobState<TData> Clone()
	{
		return new JobState<TData>
		{
			MigrationProjectId = MigrationProjectId,
			JobId = JobId,
			Percentage = Percentage,
			Status = Status,
			Message = Message,
			Timestamp = Timestamp,
			Data = Data.Clone()
		};
	}
}
