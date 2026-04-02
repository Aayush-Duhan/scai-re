using System.Threading.Tasks;
using Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;
using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification;

public interface IAiVerificationOrchestrator : IAsyncJobOrchestrator<AiVerificationStartingOptions, AiVerificationLoadingOptions, AiVerificationStateData, AiVerificationStateData>, IJobOrchestrator<AiVerificationStartingOptions, AiVerificationStateData, AiVerificationStateData>
{
	Task<Result> CancelAiVerificationJobAsync(string migrationProjectId, string jobId, string credentialsId);

	Task<Result<AiVerificationCapabilitiesResult>> GetCapabilitiesAsync(string credentialsId);

	Task<Result<bool>> IsEtlVerificationEnabledAsync(string credentialsId);
}
