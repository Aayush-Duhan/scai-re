using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Storage.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;
using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Storage;

public interface IAiVerificationJobStorageService
{
	Task<Result> CreateJobAsync(string projectRootPath, JobRecord<AiVerificationStoredJobOptions> job);

	Task<Result<JobRecord<AiVerificationStoredJobOptions>?>> GetJobAsync(string projectRootPath, string migrationProjectId, string jobId, string? jobType = null);

	Task<Result<List<JobRecord<AiVerificationStoredJobOptions>>>> GetJobsAsync(string projectRootPath, string migrationProjectId, string? jobType = null);

	Task<Result<JobRecord<AiVerificationStoredJobOptions>?>> GetLastJobAsync(string projectRootPath, string migrationProjectId);

	Task<Result> UpdateJobStatusAsync(string projectRootPath, string migrationProjectId, string jobId, JobStatus status, DateTime? endTime = null);

	Task<Result> UpdateCodeUnitResultsAsync(string projectRootPath, string migrationProjectId, string jobId, List<AiVerificationCodeUnitStatus> results);
}
