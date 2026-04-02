using Newtonsoft.Json;
using Snowflake.SnowConvert.Databases.Snowflake.Models;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Results;

public class UnavailableObjectError : BaseOrchestrationError
{
	public override string Kind => "unavailable-object";

	[JsonProperty("database")]
	public required string Database { get; set; }

	[JsonProperty("schema")]
	public required string Schema { get; set; }

	[JsonProperty("name")]
	public required string Name { get; set; }

	public override string GenerateMessageForLog()
	{
		return $"Object {Database}.{Schema}.{Name} does not exist (or role has no access to it) and it could not be created.";
	}

	public static UnavailableObjectError FromIdentifier(SnowflakeIdentifier identifier, string? internalMessage)
	{
		return new UnavailableObjectError
		{
			Database = identifier.Database,
			Schema = identifier.Schema,
			Name = identifier.Name,
			InternalMessage = (internalMessage ?? string.Empty)
		};
	}
}
