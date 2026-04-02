using Newtonsoft.Json;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Interfaces;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.CodeDeployment.Models;

public class CodeDeploymentStateData : ICloneable<CodeDeploymentStateData>
{
	[JsonProperty("deployedObjects")]
	public required int DeployedObjects { get; set; }

	[JsonProperty("failedObjects")]
	public required int FailedObjects { get; set; }

	[JsonProperty("totalObjects")]
	public required int TotalObjects { get; set; }

	public CodeDeploymentStateData Clone()
	{
		return new CodeDeploymentStateData
		{
			DeployedObjects = DeployedObjects,
			FailedObjects = FailedObjects,
			TotalObjects = TotalObjects
		};
	}
}
