using System;
using System.Diagnostics.CodeAnalysis;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Results;

[Serializable]
[ExcludeFromCodeCoverage]
public class UnexpectedError : BaseOrchestrationError
{
	public override string Kind => "unexpected";

	public override string GenerateMessageForLog()
	{
		if (!string.IsNullOrEmpty(base.InternalMessage))
		{
			return "An unexpected error occurred: " + base.InternalMessage;
		}
		return "An unexpected error occurred.";
	}
}
