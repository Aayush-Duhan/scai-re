namespace Snowflake.DataMigrator.Core.Infrastructure.Dtos;

public class SnowflakePutResponseDto
{
	public string SourceFileName { get; set; }

	public string DestinationFileName { get; set; }

	public long SourceFileSize { get; set; }

	public long DestinationFileSize { get; set; }

	public string SourceCompressionType { get; set; }

	public string DestinationCompressionType { get; set; }

	public string ResultStatus { get; set; }

	public string? ErrorDetails { get; set; }
}
