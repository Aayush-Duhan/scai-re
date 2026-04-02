using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Storage.Models;
using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Jobs.Infrastructure.Common.Storage;

public interface IJobStorageService<TOptions> where TOptions : class
{
	Task<Result> CreateJobAsync(string projectRootPath, JobRecord<TOptions> job);

	Task<Result<JobRecord<TOptions>?>> GetJobAsync(string projectRootPath, string migrationProjectId, string jobId);

	Task<Result<List<JobRecord<TOptions>>>> GetJobsAsync(string projectRootPath, string migrationProjectId);

	Task<Result<JobRecord<TOptions>?>> GetLastJobAsync(string projectRootPath, string migrationProjectId);

	Task<Result> UpdateJobStatusAsync(string projectRootPath, string migrationProjectId, string jobId, JobStatus status, DateTime? endTime = null);

	Task<Result> DeleteJobAsync(string projectRootPath, string migrationProjectId, string jobId);
}
