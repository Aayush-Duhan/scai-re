using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Results;

public class UnavailableSchemaError : BaseOrchestrationError
{
	public override string Kind => "unavailable-schema";

	[JsonProperty("database")]
	public required string Database { get; set; }

	[JsonProperty("schema")]
	public required string Schema { get; set; }

	public override string GenerateMessageForLog()
	{
		return $"Schema {Database}.{Schema} does not exist (or role has no access to it) and it could not be created.";
	}
}
