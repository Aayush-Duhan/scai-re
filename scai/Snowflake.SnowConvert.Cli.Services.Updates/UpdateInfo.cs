using System;

namespace Snowflake.SnowConvert.Cli.Services.Updates;

public class UpdateInfo
{
	public required string Version { get; set; }

	public DateTime? ReleaseDate { get; set; }

	public string? DownloadUrl { get; set; }
}
