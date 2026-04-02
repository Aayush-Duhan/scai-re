namespace Snowflake.SnowConvert.Jobs.Services.Credentials.Models;

public class CredentialsEntry
{
	public required string Key { get; set; }

	public required DbCredentials Value { get; set; }
}
