using System;

namespace Mobilize.Common.Contracts.CodeProcessor;

[Serializable]
public class ExecutionMetadata
{
	public string LicenseId { get; }

	public string SessionId { get; }

	public string ExecutionStartTimestamp { get; }

	public ExecutionMetadata(string licenseId, string sessionId, string executionStartTimestamp)
	{
		LicenseId = licenseId;
		SessionId = sessionId;
		ExecutionStartTimestamp = executionStartTimestamp;
	}
}
