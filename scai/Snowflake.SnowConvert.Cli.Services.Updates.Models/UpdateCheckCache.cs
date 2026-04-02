using System;

namespace Snowflake.SnowConvert.Cli.Services.Updates.Models;

internal class UpdateCheckCache
{
	public DateTime CheckedAt { get; set; }

	public string? AppVersion { get; set; }

	public UpdateInfo? UpdateInfo { get; set; }
}
