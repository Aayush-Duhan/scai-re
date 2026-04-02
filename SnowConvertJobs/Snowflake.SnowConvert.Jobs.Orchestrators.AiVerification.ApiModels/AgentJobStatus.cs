using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.ApiModels;

[Serializable]
[ExcludeFromCodeCoverage]
public class AgentJobStatus
{
	[JsonProperty(PropertyName = "last_updated")]
	public DateTime? LastUpdated { get; set; }

	[JsonProperty(PropertyName = "agent_status")]
	public string? AgentStatus { get; set; }

	[JsonProperty(PropertyName = "exit_code")]
	public string? ExitCode { get; set; }

	public override string ToString()
	{
		return $"Last Updated: {LastUpdated}, Agent Status: {AgentStatus}, Exit Code: {ExitCode}";
	}
}
