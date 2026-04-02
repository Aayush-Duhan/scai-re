using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Interfaces;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Mappers;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Results;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Utils;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;

[Serializable]
[ExcludeFromCodeCoverage]
public class AiVerificationStateData : ICloneable<AiVerificationStateData>
{
	[JsonProperty(PropertyName = "migrationProjectId", Required = Required.Always)]
	public required string MigrationProjectId { get; set; }

	[JsonProperty(PropertyName = "id", Required = Required.Always)]
	public required string Id { get; set; }

	[JsonProperty(PropertyName = "status", Required = Required.Always)]
	[JsonConverter(typeof(StringEnumConverter))]
	public JobStatus Status { get; set; }

	[JsonProperty(PropertyName = "exitCode", Required = Required.Always)]
	public required string ExitCode { get; set; }

	[JsonProperty(PropertyName = "processedCodeUnits", Required = Required.Always)]
	public int ProcessedCodeUnits { get; set; }

	[JsonProperty(PropertyName = "verifiedCodeUnits", Required = Required.Always)]
	public int VerifiedCodeUnits => CodeUnitResults.Count(delegate(AiVerificationCodeUnitStatus u)
	{
		string uiStatus = u.UiStatus;
		bool flag = ((uiStatus == "PENDING" || uiStatus == "IN_PROGRESS") ? true : false);
		return !flag;
	});

	[JsonProperty(PropertyName = "totalCodeUnits")]
	public int? TotalCodeUnits { get; set; }

	[JsonProperty(PropertyName = "targetCodeDirectoryPath")]
	public string? TargetCodeDirectoryPath { get; set; }

	[JsonProperty(PropertyName = "startTime")]
	public DateTime? StartTime { get; set; }

	[JsonProperty(PropertyName = "timestamp", Required = Required.Always)]
	public DateTime Timestamp { get; set; }

	[JsonProperty(PropertyName = "codeUnitResults")]
	public required List<AiVerificationCodeUnitStatus> CodeUnitResults { get; set; }

	[JsonProperty(PropertyName = "mode")]
	[JsonConverter(typeof(StringEnumConverter))]
	public AiVerificationAgentJobMode Mode { get; set; }

	[JsonProperty(PropertyName = "jobType", NullValueHandling = NullValueHandling.Ignore)]
	public string? JobType { get; set; }

	[JsonIgnore]
	public bool HasFinished
	{
		get
		{
			JobStatus status = Status;
			if ((uint)(status - 2) <= 2u)
			{
				return true;
			}
			return false;
		}
	}

	[JsonProperty(PropertyName = "lastError", NullValueHandling = NullValueHandling.Ignore)]
	public BaseOrchestrationError? LastError { get; set; }

	public AiVerificationStateData Clone()
	{
		return new AiVerificationStateData
		{
			MigrationProjectId = MigrationProjectId,
			Id = Id,
			Status = Status,
			ExitCode = ExitCode,
			ProcessedCodeUnits = ProcessedCodeUnits,
			TotalCodeUnits = TotalCodeUnits,
			Timestamp = Timestamp,
			CodeUnitResults = CodeUnitResults.Select((AiVerificationCodeUnitStatus c) => c.Clone()).ToList(),
			Mode = Mode,
			LastError = LastError,
			JobType = JobType
		};
	}

	public static AiVerificationStateData FromSpcsState(string migrationProjectId, string jobId, string spcsState, string exitCode, List<AiVerificationCodeUnit> codeUnits, AiVerificationAgentJobMode mode = AiVerificationAgentJobMode.OneSided, CodePaths? codePaths = null, int processedCodeUnits = 0, string? jobType = null)
	{
		DateTime timestamp = DateTime.UtcNow;
		return new AiVerificationStateData
		{
			MigrationProjectId = migrationProjectId,
			Id = jobId,
			Status = JobStateMapper.MapSpcsStateToJobStatus(spcsState),
			ExitCode = exitCode,
			ProcessedCodeUnits = processedCodeUnits,
			TotalCodeUnits = codeUnits.Count,
			TargetCodeDirectoryPath = codePaths?.AiVerificationOutputPath,
			Timestamp = timestamp,
			CodeUnitResults = codeUnits.Select((AiVerificationCodeUnit codeUnit) => AiVerificationCodeUnitStatus.CreatePendingCodeUnitStatus(codeUnit.Id, codeUnit.Type, timestamp, FileSystemUtils.ComputeFullSourcePath(codePaths, codeUnit.SourcePath), FileSystemUtils.ComputeFullConvertedPath(codePaths, codeUnit.ConvertedPath))).ToList(),
			Mode = mode,
			JobType = jobType
		};
	}
}
