using System;
using System.Diagnostics.CodeAnalysis;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.ApiModels;

[Serializable]
[ExcludeFromCodeCoverage]
public class SnowflakeSessionInfo
{
	public required long Id { get; set; }

	public required string Token { get; set; }

	public required DateTime Expiration { get; set; }
}
