using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Storage.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Utils;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Storage;

[Serializable]
[ExcludeFromCodeCoverage]
public class AiVerificationStoredJobOptions
{
	[JsonProperty(PropertyName = "sourceCodePath")]
	public required string SourceCodePath { get; set; }

	[JsonProperty(PropertyName = "convertedCodePath")]
	public required string ConvertedCodePath { get; set; }

	[JsonProperty(PropertyName = "outputCodePath")]
	public required string OutputCodePath { get; set; }

	[JsonProperty(PropertyName = "credentialsId")]
	public required string CredentialsId { get; set; }

	[JsonProperty(PropertyName = "sourceDialect", NullValueHandling = NullValueHandling.Ignore)]
	public string? SourceDialect { get; set; }

	[JsonProperty(PropertyName = "jobType", NullValueHandling = NullValueHandling.Ignore)]
	public string? JobType { get; set; }

	[JsonProperty(PropertyName = "etlSourceDialect", NullValueHandling = NullValueHandling.Ignore)]
	public string? EtlSourceDialect { get; set; }

	[JsonProperty(PropertyName = "etlTargetDialect", NullValueHandling = NullValueHandling.Ignore)]
	public string? EtlTargetDialect { get; set; }

	[JsonProperty(PropertyName = "maxRetriesNode", NullValueHandling = NullValueHandling.Ignore)]
	public int? MaxRetriesNode { get; set; }

	[JsonProperty(PropertyName = "maxRetriesProject", NullValueHandling = NullValueHandling.Ignore)]
	public int? MaxRetriesProject { get; set; }

	[JsonProperty(PropertyName = "objects")]
	public required List<AiVerificationStoredCodeUnit> Objects { get; set; }

	public static AiVerificationStoredJobOptions FromStartingOptions(string projectRootPath, AiVerificationStartingOptions options)
	{
		return new AiVerificationStoredJobOptions
		{
			SourceCodePath = Path.GetRelativePath(projectRootPath, options.SourceCodeDirectoryPath),
			ConvertedCodePath = Path.GetRelativePath(projectRootPath, options.ConvertedCodeDirectoryPath),
			OutputCodePath = Path.GetRelativePath(projectRootPath, options.TargetCodeDirectoryPath),
			CredentialsId = options.CredentialsId,
			SourceDialect = options.SourceDialect,
			JobType = options.JobType,
			EtlSourceDialect = options.EtlSourceDialect,
			EtlTargetDialect = options.EtlTargetDialect,
			MaxRetriesNode = options.MaxRetriesNode,
			MaxRetriesProject = options.MaxRetriesProject,
			Objects = options.SelectedObjects.Select((AiVerificationCodeUnit o) => new AiVerificationStoredCodeUnit
			{
				Name = o.Id,
				Type = o.Type,
				SourcePath = o.SourcePath,
				ConvertedPath = o.ConvertedPath
			}).ToList()
		};
	}

	public AiVerificationLoadingOptions ToLoadingOptions(string projectRootPath, string migrationProjectId, string jobId)
	{
		return new AiVerificationLoadingOptions
		{
			SourceCodeDirectoryPath = Path.GetFullPath(Path.Combine(projectRootPath, SourceCodePath)),
			ConvertedCodeDirectoryPath = Path.GetFullPath(Path.Combine(projectRootPath, ConvertedCodePath)),
			TargetCodeDirectoryPath = Path.GetFullPath(Path.Combine(projectRootPath, OutputCodePath)),
			CredentialsId = CredentialsId,
			SelectedObjects = Objects.Select((AiVerificationStoredCodeUnit o) => new AiVerificationCodeUnit
			{
				Id = o.Name,
				Type = o.Type,
				SourcePath = o.SourcePath,
				ConvertedPath = o.ConvertedPath
			}).ToList(),
			ProjectGuid = migrationProjectId,
			JobId = jobId
		};
	}

	public AiVerificationStateData ToStateData(string projectRootPath, JobRecord<AiVerificationStoredJobOptions> jobRecord)
	{
		string absSourceBase = Path.GetFullPath(Path.Combine(projectRootPath, SourceCodePath));
		string absConvertedBase = Path.GetFullPath(Path.Combine(projectRootPath, ConvertedCodePath));
		string absOutputBase = Path.GetFullPath(Path.Combine(projectRootPath, OutputCodePath));
		return new AiVerificationStateData
		{
			MigrationProjectId = jobRecord.MigrationProjectId,
			Id = jobRecord.JobId,
			Status = jobRecord.Status,
			ExitCode = string.Empty,
			Timestamp = jobRecord.StartTime,
			TotalCodeUnits = Objects.Count,
			ProcessedCodeUnits = Objects.Count((AiVerificationStoredCodeUnit o) => !string.IsNullOrEmpty(o.UiStatus)),
			CodeUnitResults = Objects.Select(delegate(AiVerificationStoredCodeUnit o)
			{
				FileSystemUtils.FormatPathFragmentIfNeeded(o.SourcePath ?? o.ConvertedPath ?? string.Empty);
				string sourceCodePath = ((!string.IsNullOrEmpty(o.SourcePath)) ? Path.GetFullPath(Path.Combine(absSourceBase, FileSystemUtils.FormatPathFragmentIfNeeded(o.SourcePath))) : null);
				string convertedCodePath = null;
				if (!string.IsNullOrEmpty(o.ConvertedPath))
				{
					string fullPath = Path.GetFullPath(Path.Combine(absConvertedBase, "Output", "SnowConvert", FileSystemUtils.FormatPathFragmentIfNeeded(o.ConvertedPath)));
					string fullPath2 = Path.GetFullPath(Path.Combine(absConvertedBase, FileSystemUtils.FormatPathFragmentIfNeeded(o.ConvertedPath)));
					convertedCodePath = (File.Exists(fullPath) ? fullPath : fullPath2);
				}
				string fixedCodePath = ((o.UiStatus == "SUGGESTED_FIXES_WITH_AI" && !string.IsNullOrEmpty(o.SourcePath)) ? Path.GetFullPath(Path.Combine(absOutputBase, jobRecord.JobId, "fixed", FileSystemUtils.FormatPathFragmentIfNeeded(o.SourcePath))) : null);
				return new AiVerificationCodeUnitStatus
				{
					Id = o.Name,
					Type = o.Type,
					Timestamp = jobRecord.StartTime,
					SourceCodePath = sourceCodePath,
					ConvertedCodePath = convertedCodePath,
					FixedCodePath = fixedCodePath,
					UiStatus = (o.UiStatus ?? "PENDING"),
					Tests = ((o.PassedTests.HasValue || o.FailedTests.HasValue) ? (from _ in Enumerable.Range(0, o.PassedTests.GetValueOrDefault())
						select new AiVerificationRegressionTestResult
						{
							Outcome = "TEST_REPAIR_EXECUTION_SUCCESS",
							RepairedTestComparison = new AiVerificationTestComparisonResult
							{
								Outcome = "PASS"
							}
						}).Concat(from _ in Enumerable.Range(0, o.FailedTests.GetValueOrDefault())
						select new AiVerificationRegressionTestResult
						{
							Outcome = "TEST_REPAIR_FAILURE",
							RepairedTestComparison = new AiVerificationTestComparisonResult
							{
								Outcome = "FAIL"
							}
						}).ToList() : new List<AiVerificationRegressionTestResult>())
				};
			}).ToList()
		};
	}
}
