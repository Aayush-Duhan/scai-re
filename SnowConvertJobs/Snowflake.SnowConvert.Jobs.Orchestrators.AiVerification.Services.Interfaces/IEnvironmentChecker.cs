using System.Threading.Tasks;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Results;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Services.Interfaces;

public interface IEnvironmentChecker
{
	Task<PartialOrchestrationResult> CheckEnvironmentAsync();
}
