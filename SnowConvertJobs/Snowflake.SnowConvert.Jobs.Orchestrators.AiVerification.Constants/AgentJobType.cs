using System.Diagnostics.CodeAnalysis;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Constants;

[ExcludeFromCodeCoverage]
public static class AgentJobType
{
	public const string DdlVerification = "DDL_VERIFICATION";

	public const string EtlVerification = "ETL_VERIFICATION";
}
