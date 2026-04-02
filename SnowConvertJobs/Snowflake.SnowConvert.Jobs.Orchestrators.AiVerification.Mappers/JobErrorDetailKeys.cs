using System.Diagnostics.CodeAnalysis;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Mappers;

[ExcludeFromCodeCoverage]
public static class JobErrorDetailKeys
{
	public const string Code = "code";

	public const string RequestId = "requestId";

	public const string ErrorCode = "errorCode";
}
