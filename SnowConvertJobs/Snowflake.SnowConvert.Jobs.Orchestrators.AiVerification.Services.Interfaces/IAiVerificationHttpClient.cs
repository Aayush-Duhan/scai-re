using System;
using System.Threading.Tasks;
using Snowflake.DataMigrator.Core.Connectors.ConnectionStringBuilders;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.ApiModels;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.ApiModels.LoginResponse;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Services.Interfaces;

public interface IAiVerificationHttpClient : IAsyncDisposable
{
	Task<SnowflakeApiResponse<LoginResponse>> SnowflakeLogin(SnowflakeConnectionStringBuilder connectionStringBuilder);

	Task<SnowflakeApiResponse<StatusResponse>> CreateMigrationProject(MigrationProject migrationProject);

	Task<SnowflakeApiResponse<AgentJob>> CreateAgentJob(string migrationId, AgentJob agentJob);

	Task<SnowflakeApiResponse<AgentJob>> GetAgentJobStatus(string migrationId, string jobId);

	Task<SnowflakeApiResponse<StatusResponse>> CancelAgentJob(string migrationId, string jobId);
}
