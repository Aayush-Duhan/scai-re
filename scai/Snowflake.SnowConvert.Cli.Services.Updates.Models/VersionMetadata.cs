using System;
using System.Collections.Generic;

namespace Snowflake.SnowConvert.Cli.Services.Updates.Models;

internal class VersionMetadata
{
	public string? Version { get; set; }

	public List<FileMetadata>? Files { get; set; }

	public string? Path { get; set; }

	public string? Sha256 { get; set; }

	public DateTime? ReleaseDate { get; set; }
}
