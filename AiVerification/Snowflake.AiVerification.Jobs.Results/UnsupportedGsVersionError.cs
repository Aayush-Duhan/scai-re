using Newtonsoft.Json;
using Snowflake.AiVerification.Models;

namespace Snowflake.AiVerification.Jobs.Results;

public class UnsupportedGsVersionError : BaseOrchestrationError
{
	public override string Kind => "unsupported-gs-version";

	[JsonProperty("gsVersion")]
	public string GsVersion { get; }

	public UnsupportedGsVersionError(GsVersion currentVersion)
	{
		GsVersion = currentVersion.ToVersionString();
		base.InternalMessage = GenerateInternalMessage();
	}

	public override string GenerateMessageForLog()
	{
		return GenerateInternalMessage();
	}

	private string GenerateInternalMessage()
	{
		return "The current GS version (" + GsVersion + ") is not supported by this client. Update this client to a more recent version.";
	}
}
