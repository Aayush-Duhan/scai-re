using Newtonsoft.Json;

namespace Snowflake.AiVerification.Jobs.Results;

public abstract class BaseOrchestrationError
{
	[JsonProperty("kind")]
	public abstract string Kind { get; }

	[JsonProperty("internalMessage")]
	public string InternalMessage { get; set; } = string.Empty;

	public abstract string GenerateMessageForLog();
}
