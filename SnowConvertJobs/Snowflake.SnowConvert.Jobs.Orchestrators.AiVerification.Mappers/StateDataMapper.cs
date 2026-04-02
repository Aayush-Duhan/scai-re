using System;
using System.Collections.Generic;
using System.Linq;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.ApiModels;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Mappers;

public static class StateDataMapper
{
	public static AiVerificationStateData CreateInitialState(string migrationProjectId, string jobId, List<AiVerificationCodeUnit> selectedObjects)
	{
		DateTime timestamp = DateTime.UtcNow;
		return new AiVerificationStateData
		{
			MigrationProjectId = migrationProjectId,
			Id = jobId,
			Status = JobStatus.Pending,
			ExitCode = string.Empty,
			ProcessedCodeUnits = 0,
			TotalCodeUnits = selectedObjects.Count,
			StartTime = timestamp,
			Timestamp = timestamp,
			CodeUnitResults = selectedObjects.Select((AiVerificationCodeUnit obj) => AiVerificationCodeUnitStatus.CreatePending(obj, timestamp)).ToList(),
			Mode = AiVerificationAgentJobMode.OneSided
		};
	}

	public static AiVerificationStateData MapFromAgentJob(AgentJob agentJob, string migrationProjectId, List<AiVerificationCodeUnitStatus>? existingCodeUnitResults = null)
	{
		JobStatus status = MapAgentJobStatusToJobStatus(agentJob.Status);
		string exitCode = agentJob.Status?.ExitCode ?? string.Empty;
		AiVerificationAgentJobMode mode = MapAgentJobMode(agentJob.JobOptions?.Mode);
		return new AiVerificationStateData
		{
			MigrationProjectId = migrationProjectId,
			Id = agentJob.JobId,
			Status = status,
			ExitCode = exitCode,
			ProcessedCodeUnits = 0,
			TotalCodeUnits = (agentJob.JobOptions?.Objects.Count ?? 0),
			StartTime = agentJob.CreatedOn,
			Timestamp = (agentJob.UpdatedOn ?? agentJob.CreatedOn ?? DateTime.UtcNow),
			CodeUnitResults = (existingCodeUnitResults ?? new List<AiVerificationCodeUnitStatus>()),
			Mode = mode
		};
	}

	public static JobStatus MapAgentJobStatusToJobStatus(AgentJobStatus? agentJobStatus)
	{
		if (agentJobStatus == null)
		{
			return JobStatus.Pending;
		}
		return JobStateMapper.MapSpcsStateToJobStatus(agentJobStatus.AgentStatus?.ToUpperInvariant() ?? string.Empty);
	}

	public static AiVerificationAgentJobMode MapAgentJobMode(AgentJobMode? mode)
	{
		return mode switch
		{
			AgentJobMode.OneSided => AiVerificationAgentJobMode.OneSided, 
			AgentJobMode.TwoSided => AiVerificationAgentJobMode.TwoSided, 
			_ => AiVerificationAgentJobMode.OneSided, 
		};
	}

	public static AgentJobMode MapToApiAgentJobMode(AiVerificationAgentJobMode mode)
	{
		return mode switch
		{
			AiVerificationAgentJobMode.OneSided => AgentJobMode.OneSided, 
			AiVerificationAgentJobMode.TwoSided => AgentJobMode.TwoSided, 
			_ => AgentJobMode.OneSided, 
		};
	}
}
