using Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;
using Snowflake.SnowConvert.Jobs.Orchestrators.CodeDeployment.Models;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.CodeDeployment;

public interface ICodeDeploymentOrchestrator : IJobOrchestrator<CodeDeploymentOptions, CodeDeploymentResult, CodeDeploymentStateData>
{
}
