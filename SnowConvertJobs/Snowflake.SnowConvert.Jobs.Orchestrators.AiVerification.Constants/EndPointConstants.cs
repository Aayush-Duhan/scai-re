using System.Diagnostics.CodeAnalysis;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Constants;

[ExcludeFromCodeCoverage]
public static class EndPointConstants
{
	private const string BaseUrlWithAccount = "https://:account.snowflakecomputing.com";

	public const string SessionTokenRequestEndPoint = "session/v1/login-request";

	public const string CreateMigrationEndpoint = "api/v2/migrations?createMode=ifNotExists";

	private const string CreateMigrationAgentJobEndPoint = "/api/v2/migrations/:migration_name/agent-jobs";

	private const string FetchAgentJobEndPoint = "/api/v2/migrations/:migration_name/agent-jobs/:job_id";

	private const string CancelAgentJobEndPoint = "/api/v2/migrations/:migration_name/agent-jobs/:job_id/cancel";

	public static string BuildAccountUrl(string accountUrl)
	{
		return "https://:account.snowflakecomputing.com".Replace(":account", accountUrl);
	}

	public static string BuildCreateAgentJobEndpoint(string migrationName)
	{
		return "/api/v2/migrations/:migration_name/agent-jobs".Replace(":migration_name", migrationName);
	}

	public static string BuildFetchAgentJobEndPoint(string migrationName, string jobId)
	{
		return "/api/v2/migrations/:migration_name/agent-jobs/:job_id".Replace(":migration_name", migrationName).Replace(":job_id", jobId);
	}

	public static string BuildCancelAgentJobEndPoint(string migrationName, string jobId)
	{
		return "/api/v2/migrations/:migration_name/agent-jobs/:job_id/cancel".Replace(":migration_name", migrationName).Replace(":job_id", jobId);
	}
}
