using System.Threading.Tasks;
using Snowflake.AiVerification.Jobs.Results;

namespace Snowflake.AiVerification.Interfaces;

public interface IVerificationJob : IProgressManager
{
	string JobId { get; }

	Task<OrchestrationResult> CancelAsync();
}
