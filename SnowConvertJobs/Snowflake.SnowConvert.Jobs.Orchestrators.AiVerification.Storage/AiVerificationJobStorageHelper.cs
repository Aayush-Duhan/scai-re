using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Storage.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;
using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Storage;

[ExcludeFromCodeCoverage]
public class AiVerificationJobStorageHelper
{
	private readonly IAiVerificationJobStorageService _storageService;

	private readonly ILogger<AiVerificationJobStorageHelper> _logger;

	public AiVerificationJobStorageHelper(IAiVerificationJobStorageService storageService, ILogger<AiVerificationJobStorageHelper> logger)
	{
		_storageService = storageService;
		_logger = logger;
	}

	public async Task<Result> SaveJobAsync(string projectRootPath, string migrationProjectId, string jobId, AiVerificationStartingOptions options, JobStatus status)
	{
		try
		{
			AiVerificationStoredJobOptions options2 = AiVerificationStoredJobOptions.FromStartingOptions(projectRootPath, options);
			JobRecord<AiVerificationStoredJobOptions> job = new JobRecord<AiVerificationStoredJobOptions>
			{
				JobId = jobId,
				MigrationProjectId = migrationProjectId,
				Status = status,
				StartTime = DateTime.UtcNow,
				Options = options2
			};
			return await _storageService.CreateJobAsync(projectRootPath, job);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Failed to save job {JobId} for project {ProjectId}", jobId, migrationProjectId);
			return Result.Failure("AIV9999", ("message", ex.Message));
		}
	}

	public async Task<Result<JobRecord<AiVerificationStoredJobOptions>?>> GetJobRecordAsync(string projectRootPath, string migrationProjectId, string jobId)
	{
		try
		{
			return await _storageService.GetJobAsync(projectRootPath, migrationProjectId, jobId);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Failed to get job record {JobId} for project {ProjectId}", jobId, migrationProjectId);
			return Result<JobRecord<AiVerificationStoredJobOptions>>.Failure("AIV9999", ("message", ex.Message));
		}
	}

	public async Task<Result<AiVerificationLoadingOptions?>> LoadJobAsync(string projectRootPath, string migrationProjectId, string jobId)
	{
		if (!(await GetJobRecordAsync(projectRootPath, migrationProjectId, jobId)).TryRead(out JobRecord<AiVerificationStoredJobOptions> data, out Error error))
		{
			return Result<AiVerificationLoadingOptions>.Failure(error);
		}
		if (data?.Options == null)
		{
			return Result<AiVerificationLoadingOptions>.Success(null);
		}
		return Result<AiVerificationLoadingOptions>.Success(data.Options.ToLoadingOptions(projectRootPath, migrationProjectId, jobId));
	}

	public async Task<Result<JobRecord<AiVerificationStoredJobOptions>?>> GetLastJobRecordAsync(string projectRootPath, string migrationProjectId)
	{
		try
		{
			return await _storageService.GetLastJobAsync(projectRootPath, migrationProjectId);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Failed to get last job record for project {ProjectId}", migrationProjectId);
			return Result<JobRecord<AiVerificationStoredJobOptions>>.Failure("AIV9999", ("message", ex.Message));
		}
	}

	public async Task<Result<AiVerificationLoadingOptions?>> GetLastJobAsync(string projectRootPath, string migrationProjectId)
	{
		if (!(await GetLastJobRecordAsync(projectRootPath, migrationProjectId)).TryRead(out JobRecord<AiVerificationStoredJobOptions> data, out Error error))
		{
			return Result<AiVerificationLoadingOptions>.Failure(error);
		}
		if (data?.Options == null)
		{
			return Result<AiVerificationLoadingOptions>.Success(null);
		}
		return Result<AiVerificationLoadingOptions>.Success(data.Options.ToLoadingOptions(projectRootPath, migrationProjectId, data.JobId));
	}

	public async Task<Result<List<AiVerificationLoadingOptions>>> GetAllJobsAsync(string projectRootPath, string migrationProjectId)
	{
		try
		{
			if (!(await _storageService.GetJobsAsync(projectRootPath, migrationProjectId)).TryRead(out List<JobRecord<AiVerificationStoredJobOptions>> data, out Error error))
			{
				return Result<List<AiVerificationLoadingOptions>>.Failure(error);
			}
			return Result<List<AiVerificationLoadingOptions>>.Success((from r in data?.Where((JobRecord<AiVerificationStoredJobOptions> r) => r.Options != null)
				select r.Options.ToLoadingOptions(projectRootPath, migrationProjectId, r.JobId)).ToList() ?? new List<AiVerificationLoadingOptions>());
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Failed to get all jobs for project {ProjectId}", migrationProjectId);
			return Result<List<AiVerificationLoadingOptions>>.Failure("AIV9999", ("message", ex.Message));
		}
	}

	public async Task<Result> UpdateJobStatusAsync(string projectRootPath, string migrationProjectId, string jobId, JobStatus status, DateTime? endTime = null)
	{
		return await _storageService.UpdateJobStatusAsync(projectRootPath, migrationProjectId, jobId, status, endTime);
	}

	public async Task<Result> SaveCodeUnitResultsAsync(string projectRootPath, string migrationProjectId, string jobId, List<AiVerificationCodeUnitStatus> results)
	{
		return await _storageService.UpdateCodeUnitResultsAsync(projectRootPath, migrationProjectId, jobId, results);
	}

	public async Task<Result<List<JobRecord<AiVerificationStoredJobOptions>>>> GetJobRecordsAsync(string projectRootPath, string migrationProjectId, string? jobType = null)
	{
		try
		{
			if (!(await _storageService.GetJobsAsync(projectRootPath, migrationProjectId, jobType)).TryRead(out List<JobRecord<AiVerificationStoredJobOptions>> data, out Error error))
			{
				return Result<List<JobRecord<AiVerificationStoredJobOptions>>>.Failure(error);
			}
			return Result<List<JobRecord<AiVerificationStoredJobOptions>>>.Success(data?.OrderByDescending((JobRecord<AiVerificationStoredJobOptions> r) => r.StartTime).ToList() ?? new List<JobRecord<AiVerificationStoredJobOptions>>());
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Failed to get job records for project {ProjectId}", migrationProjectId);
			return Result<List<JobRecord<AiVerificationStoredJobOptions>>>.Failure("AIV9999", ("message", ex.Message));
		}
	}
}
