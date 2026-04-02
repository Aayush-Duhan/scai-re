using System.Diagnostics.CodeAnalysis;

namespace Snowflake.AiVerification;

[ExcludeFromCodeCoverage]
public static class MessagesV2
{
	public const string StartJob = "startJob";

	public const string LoadJob = "loadJob";

	public const string ReportProgress = "reportProgress";

	public const string GetJobStatus = "getJobStatus";

	public const string StopListeningForJobStatus = "stopListeningForJobStatus";

	public const string CancelAgentJob = "cancelAgentJob";

	public const string GetCapabilities = "getCapabilities";
}
