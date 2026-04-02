using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Newtonsoft.Json;
using Snowflake.AiVerification.Jobs.Mappers;
using Snowflake.AiVerification.Models.SnowApiResponse;
using Snowflake.AiVerification.Utils;

namespace Snowflake.AiVerification.Models.Status;

[Serializable]
[ExcludeFromCodeCoverage]
public class JobStatus
{
	[JsonProperty(PropertyName = "migrationProjectId", Required = Required.Always)]
	public required string MigrationProjectId { get; set; }

	[JsonProperty(PropertyName = "id", Required = Required.Always)]
	public required string Id { get; set; }

	[JsonIgnore]
	public JobState Status { get; set; }

	[JsonProperty(PropertyName = "status", Required = Required.Always)]
	public string StatusString => JobStateMapper.MapJobStateToString(Status);

	[JsonProperty(PropertyName = "exitCode", Required = Required.Always)]
	public required string ExitCode { get; set; }

	[JsonProperty(PropertyName = "processedCodeUnits", Required = Required.Always)]
	public int ProcessedCodeUnits { get; set; }

	[JsonProperty(PropertyName = "verifiedCodeUnits", Required = Required.Always)]
	public int VerifiedCodeUnits => CodeUnitResults.Count(CodeUnitStatusWasVerified);

	[JsonProperty(PropertyName = "totalCodeUnits")]
	public int? TotalCodeUnits { get; set; }

	[JsonProperty(PropertyName = "timestamp", Required = Required.Always)]
	public DateTime Timestamp { get; set; }

	[JsonProperty(PropertyName = "codeUnitResults")]
	public required List<CodeUnitStatus> CodeUnitResults { get; set; }

	[JsonProperty(PropertyName = "mode")]
	public string Mode { get; set; } = "ONE_SIDED";

	[JsonIgnore]
	public bool HasFinished
	{
		get
		{
			JobState status = Status;
			if ((uint)(status - 2) <= 2u)
			{
				return true;
			}
			return false;
		}
	}

	public bool IsMoreRecentThan(JobStatus other)
	{
		if (!(Timestamp > other.Timestamp) && ProcessedCodeUnits <= other.ProcessedCodeUnits)
		{
			return HasFinished;
		}
		return true;
	}

	public static JobStatus FromSpcsState(string migrationProjectId, string jobId, string spcsState, string exitCode, List<CodeUnit> codeUnits, AgentJobMode mode = AgentJobMode.OneSided, int processedCodeUnits = 0, CodePaths? codePaths = null)
	{
		DateTime timestamp = DateTime.UnixEpoch;
		return new JobStatus
		{
			MigrationProjectId = migrationProjectId,
			Id = jobId,
			Status = JobStateMapper.MapSpcsStateToJobState(spcsState),
			ProcessedCodeUnits = processedCodeUnits,
			TotalCodeUnits = codeUnits.Count,
			Timestamp = timestamp,
			CodeUnitResults = codeUnits.Select((CodeUnit codeUnit) => CodeUnitStatus.CreatePendingCodeUnitStatus(codeUnit.Id, codeUnit.Type, timestamp, FileSystemUtils.ComputeFullSourcePath(codePaths, codeUnit.SourcePath), FileSystemUtils.ComputeFullConvertedPath(codePaths, codeUnit.ConvertedPath))).ToList(),
			Mode = ((mode == AgentJobMode.TwoSided) ? "TWO_SIDED" : "ONE_SIDED"),
			ExitCode = exitCode
		};
	}

	private static bool CodeUnitStatusWasVerified(CodeUnitStatus status)
	{
		string uiStatus = status.UiStatus;
		bool flag = ((uiStatus == "PENDING" || uiStatus == "IN_PROGRESS") ? true : false);
		return !flag;
	}
}
