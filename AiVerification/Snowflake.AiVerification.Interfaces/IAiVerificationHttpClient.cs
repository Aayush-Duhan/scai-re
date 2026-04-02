using System;
using System.Threading.Tasks;
using Snowflake.AiVerification.Models.SnowApiResponse;
using Snowflake.AiVerification.Models.SnowApiResponse.LoginResponse;
using Snowflake.DataMigrator.Core.Connectors.ConnectionStringBuilders;

namespace Snowflake.AiVerification.Interfaces;

public interface IAiVerificationHttpClient : IAsyncDisposable
{
	Task<SnowflakeApiResponse<LoginResponse>> SnowflakeLogin(SnowflakeConnectionStringBuilder connectionStringBuilder);

	Task<SnowflakeApiResponse<StatusResponse>> CreateMigrationProject(MigrationProject migrationProject);

	Task<SnowflakeApiResponse<AgentJob>> CreateAgentJob(string migrationId, AgentJob agentJob);

	Task<SnowflakeApiResponse<AgentJob>> GetAgentJobStatus(string migrationId, string jobId);

	Task<SnowflakeApiResponse<StatusResponse>> CancelAgentJob(string migrationId, string jobId);
}
