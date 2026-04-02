using System.Collections.Generic;
using Newtonsoft.Json;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.CodeDeployment.Models;

public class CodeDeploymentResult : JobExecutionResultBase
{
	[JsonProperty(PropertyName = "objectDeploymentResult")]
	public List<ObjectDeploymentResult> ObjectDeploymentResult { get; set; } = new List<ObjectDeploymentResult>();
}
