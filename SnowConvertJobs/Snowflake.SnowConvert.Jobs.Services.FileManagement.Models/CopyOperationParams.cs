namespace Snowflake.SnowConvert.Jobs.Services.FileManagement.Models;

public class CopyOperationParams
{
	public string Source { get; set; }

	public string Destination { get; set; }

	public string? ExcludePath { get; set; }
}
