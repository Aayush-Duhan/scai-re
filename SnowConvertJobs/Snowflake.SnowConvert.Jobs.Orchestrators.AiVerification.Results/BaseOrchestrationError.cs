using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Results;

[ExcludeFromCodeCoverage]
public abstract class BaseOrchestrationError
{
	[JsonProperty("kind")]
	public abstract string Kind { get; }

	[JsonProperty("internalMessage")]
	public string InternalMessage { get; set; } = string.Empty;

	public abstract string GenerateMessageForLog();
}
