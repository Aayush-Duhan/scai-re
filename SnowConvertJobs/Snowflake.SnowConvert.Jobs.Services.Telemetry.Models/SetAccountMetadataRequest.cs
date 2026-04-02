namespace Snowflake.SnowConvert.Jobs.Services.Telemetry.Models;

public class SetAccountMetadataRequest
{
	public string SnowflakeAccountId { get; set; } = string.Empty;

	public string SnowflakeUser { get; set; } = string.Empty;
}
