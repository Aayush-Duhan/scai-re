namespace Snowflake.SnowConvert.Cli.Services.Updates.Models;

internal record FileMetadata
{
	public string? Url { get; set; }

	public string? Sha256 { get; set; }

	public long? Size { get; set; }
}
