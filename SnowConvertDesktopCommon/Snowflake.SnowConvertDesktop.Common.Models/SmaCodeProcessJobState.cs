using System;

namespace Snowflake.SnowConvertDesktop.Common.Models;

public class SmaCodeProcessJobState
{
	public required string MigrationProjectId { get; set; }

	public required string JobId { get; set; }

	public double Percentage { get; set; }

	public required string Status { get; set; }

	public DateTime Timestamp { get; set; }

	public SmaCodeProcessStateData? Data { get; set; }
}
