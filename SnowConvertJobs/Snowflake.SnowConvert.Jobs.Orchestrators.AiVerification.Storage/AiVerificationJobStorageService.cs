using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Storage.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;
using Snowflake.SnowConvert.Jobs.Services.Project;
using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Storage;

[ExcludeFromCodeCoverage]
public class AiVerificationJobStorageService : IAiVerificationJobStorageService
{
	private readonly ILogger<AiVerificationJobStorageService> _logger;

	public AiVerificationJobStorageService(ILogger<AiVerificationJobStorageService> logger)
	{
		_logger = logger;
	}

	public async Task<Result> CreateJobAsync(string projectRootPath, JobRecord<AiVerificationStoredJobOptions> job)
	{
		if (string.IsNullOrEmpty(projectRootPath))
		{
			return Result.Failure("PRJ0010", ("projectRootPath", "null or empty"));
		}
		try
		{
			string jobFilePath = GetJobFilePath(projectRootPath, job.JobId, job.Options.JobType);
			string directoryName = Path.GetDirectoryName(jobFilePath);
			if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			if (File.Exists(jobFilePath))
			{
				_logger.LogWarning("Job {JobId} already exists for project {ProjectId}", job.JobId, job.MigrationProjectId);
				return Result.Success();
			}
			string contents = JsonConvert.SerializeObject(job, Formatting.Indented);
			await File.WriteAllTextAsync(jobFilePath, contents);
			_logger.LogInformation("Created job file {JobId} for project {ProjectId}", job.JobId, job.MigrationProjectId);
			return Result.Success();
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Failed to create job {JobId}", job.JobId);
			return Result.Failure("AIV9999", ("message", ex.Message));
		}
	}

	public async Task<Result<JobRecord<AiVerificationStoredJobOptions>?>> GetJobAsync(string projectRootPath, string migrationProjectId, string jobId, string? jobType = null)
	{
		if (string.IsNullOrEmpty(projectRootPath))
		{
			return Result<JobRecord<AiVerificationStoredJobOptions>>.Success(null);
		}
		try
		{
			string jobType2 = jobType ?? "DDL_VERIFICATION";
			string jobFilePath = GetJobFilePath(projectRootPath, jobId, jobType2);
			if (!File.Exists(jobFilePath))
			{
				return Result<JobRecord<AiVerificationStoredJobOptions>>.Success(null);
			}
			JobRecord<AiVerificationStoredJobOptions> jobRecord = JsonConvert.DeserializeObject<JobRecord<AiVerificationStoredJobOptions>>(await File.ReadAllTextAsync(jobFilePath));
			if (jobRecord != null && jobRecord.MigrationProjectId != migrationProjectId)
			{
				_logger.LogWarning("Job {JobId} belongs to different project {StoredProjectId}, requested {RequestedProjectId}", jobId, jobRecord.MigrationProjectId, migrationProjectId);
				return Result<JobRecord<AiVerificationStoredJobOptions>>.Success(null);
			}
			return Result<JobRecord<AiVerificationStoredJobOptions>>.Success(jobRecord);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Failed to get job {JobId}", jobId);
			return Result<JobRecord<AiVerificationStoredJobOptions>>.Failure("AIV9999", ("message", ex.Message));
		}
	}

	public async Task<Result<List<JobRecord<AiVerificationStoredJobOptions>>>> GetJobsAsync(string projectRootPath, string migrationProjectId, string? jobType = null)
	{
		if (string.IsNullOrEmpty(projectRootPath))
		{
			return Result<List<JobRecord<AiVerificationStoredJobOptions>>>.Success(new List<JobRecord<AiVerificationStoredJobOptions>>());
		}
		try
		{
			List<JobRecord<AiVerificationStoredJobOptions>> jobs = new List<JobRecord<AiVerificationStoredJobOptions>>();
			string jobType2 = jobType ?? "DDL_VERIFICATION";
			string jobsDirectory = GetJobsDirectory(projectRootPath, jobType2);
			if (!Directory.Exists(jobsDirectory))
			{
				return Result<List<JobRecord<AiVerificationStoredJobOptions>>>.Success(jobs);
			}
			string[] files = Directory.GetFiles(jobsDirectory, "*.json");
			string[] array = files;
			foreach (string jobFile in array)
			{
				try
				{
					JobRecord<AiVerificationStoredJobOptions> jobRecord = JsonConvert.DeserializeObject<JobRecord<AiVerificationStoredJobOptions>>(await File.ReadAllTextAsync(jobFile));
					if (jobRecord != null && jobRecord.MigrationProjectId == migrationProjectId)
					{
						jobs.Add(jobRecord);
					}
				}
				catch (Exception exception)
				{
					_logger.LogWarning(exception, "Failed to read job file {JobFile}, skipping", jobFile);
				}
			}
			return Result<List<JobRecord<AiVerificationStoredJobOptions>>>.Success(jobs);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Failed to get jobs for project {ProjectId}", migrationProjectId);
			return Result<List<JobRecord<AiVerificationStoredJobOptions>>>.Failure("AIV9999", ("message", ex.Message));
		}
	}

	public async Task<Result<JobRecord<AiVerificationStoredJobOptions>?>> GetLastJobAsync(string projectRootPath, string migrationProjectId)
	{
		if (!(await GetJobsAsync(projectRootPath, migrationProjectId)).TryRead(out List<JobRecord<AiVerificationStoredJobOptions>> data, out Error error))
		{
			return Result<JobRecord<AiVerificationStoredJobOptions>>.Failure(error);
		}
		return Result<JobRecord<AiVerificationStoredJobOptions>>.Success(data.OrderByDescending((JobRecord<AiVerificationStoredJobOptions> j) => j.StartTime).FirstOrDefault());
	}

	public async Task<Result> UpdateJobStatusAsync(string projectRootPath, string migrationProjectId, string jobId, JobStatus status, DateTime? endTime = null)
	{
		if (string.IsNullOrEmpty(projectRootPath))
		{
			return Result.Failure("PRJ0010", ("projectRootPath", "null or empty"));
		}
		try
		{
			string jobFilePath = GetJobFilePath(projectRootPath, jobId, "DDL_VERIFICATION");
			if (!File.Exists(jobFilePath))
			{
				jobFilePath = GetJobFilePath(projectRootPath, jobId, "ETL_VERIFICATION");
			}
			if (!File.Exists(jobFilePath))
			{
				_logger.LogWarning("Job {JobId} not found for project {ProjectId}", jobId, migrationProjectId);
				return Result.Failure("AIV0002", ("message", "Job not found"));
			}
			JobRecord<AiVerificationStoredJobOptions> jobRecord = JsonConvert.DeserializeObject<JobRecord<AiVerificationStoredJobOptions>>(await File.ReadAllTextAsync(jobFilePath));
			if (jobRecord == null || jobRecord.MigrationProjectId != migrationProjectId)
			{
				return Result.Failure("AIV0002", ("message", "Job not found"));
			}
			jobRecord.Status = status;
			if (endTime.HasValue)
			{
				jobRecord.EndTime = endTime.Value;
			}
			string contents = JsonConvert.SerializeObject(jobRecord, Formatting.Indented);
			await File.WriteAllTextAsync(jobFilePath, contents);
			_logger.LogDebug("Updated job {JobId} status to {Status}", jobId, status);
			return Result.Success();
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Failed to update job {JobId} status", jobId);
			return Result.Failure("AIV9999", ("message", ex.Message));
		}
	}

	public async Task<Result> UpdateCodeUnitResultsAsync(string projectRootPath, string migrationProjectId, string jobId, List<AiVerificationCodeUnitStatus> results)
	{
		if (string.IsNullOrEmpty(projectRootPath))
		{
			return Result.Failure("PRJ0010", ("projectRootPath", "null or empty"));
		}
		try
		{
			string jobFilePath = GetJobFilePath(projectRootPath, jobId);
			if (!File.Exists(jobFilePath))
			{
				_logger.LogWarning("Job {JobId} not found for project {ProjectId}", jobId, migrationProjectId);
				return Result.Failure("AIV0002", ("message", "Job not found"));
			}
			JobRecord<AiVerificationStoredJobOptions> jobRecord = JsonConvert.DeserializeObject<JobRecord<AiVerificationStoredJobOptions>>(await File.ReadAllTextAsync(jobFilePath));
			if (jobRecord == null || jobRecord.MigrationProjectId != migrationProjectId)
			{
				return Result.Failure("AIV0002", ("message", "Job not found"));
			}
			foreach (AiVerificationCodeUnitStatus result in results)
			{
				AiVerificationStoredCodeUnit aiVerificationStoredCodeUnit = jobRecord.Options.Objects.FirstOrDefault((AiVerificationStoredCodeUnit o) => o.Name == result.Id);
				if (aiVerificationStoredCodeUnit == null)
				{
					continue;
				}
				aiVerificationStoredCodeUnit.UiStatus = result.UiStatus.ToString();
				int num = 0;
				int num2 = 0;
				foreach (AiVerificationRegressionTestResult test in result.Tests)
				{
					switch (test.RepairedTestComparison?.Outcome ?? test.TargetTestComparison?.Outcome)
					{
					case "PASS":
					case "PASS_PARTIAL":
						num++;
						continue;
					default:
						if (!(test.Outcome == "TEST_REPAIR_FAILURE") && !(test.Outcome == "TEST_GENERATION_FAILURE"))
						{
							continue;
						}
						break;
					case "FAIL":
						break;
					}
					num2++;
				}
				aiVerificationStoredCodeUnit.PassedTests = num;
				aiVerificationStoredCodeUnit.FailedTests = num2;
			}
			string contents = JsonConvert.SerializeObject(jobRecord, Formatting.Indented);
			await File.WriteAllTextAsync(jobFilePath, contents);
			_logger.LogDebug("Updated job {JobId} code unit results in storage", jobId);
			return Result.Success();
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Failed to update code unit results for job {JobId}", jobId);
			return Result.Failure("AIV9999", ("message", ex.Message));
		}
	}

	private static string GetJobsDirectory(string projectRootPath, string? jobType = null)
	{
		string path = ((jobType == "ETL_VERIFICATION") ? ProjectPaths.EtlVerificationJobsDirectory : ProjectPaths.AiVerificationJobsDirectory);
		return Path.Combine(projectRootPath, path);
	}

	private static string GetJobFilePath(string projectRootPath, string jobId, string? jobType = null)
	{
		string path = ((jobType == "ETL_VERIFICATION") ? ProjectPaths.EtlVerificationJobsDirectory : ProjectPaths.AiVerificationJobsDirectory);
		return Path.Combine(projectRootPath, path, jobId + ".json");
	}
}
