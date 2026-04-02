namespace Snowflake.SnowConvertDesktop.Common.Models;

public class SmaConversionState
{
	public required bool IsRunning { get; set; }

	public int? Progress { get; set; }

	public string? Message { get; set; }

	public string? Error { get; set; }
}
