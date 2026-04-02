using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;

[Serializable]
[ExcludeFromCodeCoverage]
public record AiVerificationCapabilitiesResult
{
	[JsonPropertyName("enabled")]
	public required bool Enabled { get; init; }

	[JsonPropertyName("max_input_objects_per_agent_job")]
	public required int MaxInputObjectsPerAgentJob { get; init; }

	[JsonPropertyName("max_parallel_agent_jobs")]
	public int? MaxParallelAgentJobs { get; init; }

	[JsonPropertyName("agent_job_creation_enabled")]
	public required bool JobCreationEnabled { get; init; }

	[JsonPropertyName("allowed_source_dialects_for_agent_jobs")]
	public required List<string> AllowedSourceDialectsForAgentJobs { get; init; }

	[JsonPropertyName("agent_version")]
	public required string AgentVersion { get; init; }

	[JsonPropertyName("allowed_source_dialects_for_two_sided_jobs")]
	public required List<string> AllowedSourceDialectsForTwoSidedJobs { get; init; }

	[JsonPropertyName("model")]
	public required string Model { get; init; }

	[CompilerGenerated]
	[SetsRequiredMembers]
	protected AiVerificationCapabilitiesResult(AiVerificationCapabilitiesResult original)
	{
		Enabled = original.Enabled;
		MaxInputObjectsPerAgentJob = original.MaxInputObjectsPerAgentJob;
		MaxParallelAgentJobs = original.MaxParallelAgentJobs;
		JobCreationEnabled = original.JobCreationEnabled;
		AllowedSourceDialectsForAgentJobs = original.AllowedSourceDialectsForAgentJobs;
		AgentVersion = original.AgentVersion;
		AllowedSourceDialectsForTwoSidedJobs = original.AllowedSourceDialectsForTwoSidedJobs;
		Model = original.Model;
	}

	public AiVerificationCapabilitiesResult()
	{
	}
}
