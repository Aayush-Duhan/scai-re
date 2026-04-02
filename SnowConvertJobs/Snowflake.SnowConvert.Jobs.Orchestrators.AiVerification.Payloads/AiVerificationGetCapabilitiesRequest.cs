using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Payloads;

public class AiVerificationGetCapabilitiesRequest
{
	[JsonProperty(PropertyName = "credentialsId", Required = Required.Always)]
	public required string CredentialsId { get; set; }
}
