using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Results;

public class UnavailableDatabaseError : BaseOrchestrationError
{
	public override string Kind => "unavailable-database";

	[JsonProperty("database")]
	public required string Database { get; set; }

	public override string GenerateMessageForLog()
	{
		return "Database " + Database + " does not exist (or role has no access to it) and it could not be created.";
	}
}
