using Newtonsoft.Json;
using Snowflake.SnowConvert.Databases.Abstractions.Models;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.CodeDeployment.Models;

public class ObjectDeploymentResult
{
	[JsonProperty(PropertyName = "objectName", Required = Required.Always)]
	public required string ObjectName { get; set; }

	[JsonProperty(PropertyName = "deployed", Required = Required.Always)]
	public required bool Deployed { get; set; }

	[JsonProperty(PropertyName = "objectType", Required = Required.Always)]
	public required TopLevelObjectType ObjectType { get; set; }

	[JsonProperty(PropertyName = "errorMessage", NullValueHandling = NullValueHandling.Ignore)]
	public string? ErrorMessage { get; set; }
}
