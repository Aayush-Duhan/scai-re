using System.Threading.Tasks;
using Snowflake.AiVerification.Jobs.Results;

namespace Snowflake.AiVerification.Interfaces;

public interface IEnvironmentChecker
{
	Task<PartialOrchestrationResult> CheckEnvironmentAsync();
}
