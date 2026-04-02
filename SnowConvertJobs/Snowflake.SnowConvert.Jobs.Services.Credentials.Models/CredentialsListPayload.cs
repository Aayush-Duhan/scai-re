using System.Collections.Generic;

namespace Snowflake.SnowConvert.Jobs.Services.Credentials.Models;

public class CredentialsListPayload
{
	public List<CredentialsEntry> Entries { get; set; } = new List<CredentialsEntry>();
}
