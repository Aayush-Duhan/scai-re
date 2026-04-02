using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Storage.Models;
using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Jobs.Infrastructure.Common.Storage;

public abstract class JobStorageServiceBase<TOptions> : IJobStorageService<TOptions>, IDisposable where TOptions : class
{
	private readonly ILogger _logger;

	private readonly SemaphoreSlim _fileLock = new SemaphoreSlim(1, 1);

	private bool _disposed;

	protected abstract string StorageFilePath { get; }

	protected JobStorageServiceBase(ILogger logger)
	{
		_logger = logger;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			if (disposing)
			{
				_fileLock.Dispose();
			}
			_disposed = true;
		}
	}

	public async Task<Result> CreateJobAsync(string projectRootPath, JobRecord<TOptions> job)
	{
		return await ExecuteWithLockAsync(projectRootPath, "create job " + job.JobId, delegate(JobStorageFile<TOptions> storageFile)
		{
			if (storageFile.Jobs.Any((JobRecord<TOptions> j) => j.JobId == job.JobId && j.MigrationProjectId == job.MigrationProjectId))
			{
				_logger.LogWarning("Job {JobId} already exists for project {ProjectId}", job.JobId, job.MigrationProjectId);
				return Task.FromResult((storageFile, false));
			}
			storageFile.Jobs.Add(job);
			_logger.LogInformation("Created job {JobId} for project {ProjectId}", job.JobId, job.MigrationProjectId);
			return Task.FromResult((storageFile, true));
		}, requirePath: true);
	}

	public async Task<Result<JobRecord<TOptions>?>> GetJobAsync(string projectRootPath, string migrationProjectId, string jobId)
	{
		return await ExecuteReadOnlyAsync(projectRootPath, "get job " + jobId, (JobStorageFile<TOptions> storageFile) => storageFile.Jobs.FirstOrDefault((JobRecord<TOptions> j) => j.JobId == jobId && j.MigrationProjectId == migrationProjectId), null);
	}

	public async Task<Result<List<JobRecord<TOptions>>>> GetJobsAsync(string projectRootPath, string migrationProjectId)
	{
		return await ExecuteReadOnlyAsync(projectRootPath, "get jobs for project " + migrationProjectId, (JobStorageFile<TOptions> storageFile) => storageFile.Jobs.Where((JobRecord<TOptions> j) => j.MigrationProjectId == migrationProjectId).ToList(), new List<JobRecord<TOptions>>());
	}

	public async Task<Result<JobRecord<TOptions>?>> GetLastJobAsync(string projectRootPath, string migrationProjectId)
	{
		return await ExecuteReadOnlyAsync(projectRootPath, "get last job for project " + migrationProjectId, (JobStorageFile<TOptions> storageFile) => (from j in storageFile.Jobs
			where j.MigrationProjectId == migrationProjectId
			orderby j.StartTime descending
			select j).FirstOrDefault(), null);
	}

	public async Task<Result> UpdateJobStatusAsync(string projectRootPath, string migrationProjectId, string jobId, JobStatus status, DateTime? endTime = null)
	{
		return await ExecuteWithLockAsync(projectRootPath, "update job " + jobId + " status", delegate(JobStorageFile<TOptions> storageFile)
		{
			JobRecord<TOptions> jobRecord = storageFile.Jobs.FirstOrDefault((JobRecord<TOptions> j) => j.JobId == jobId && j.MigrationProjectId == migrationProjectId);
			if (jobRecord == null)
			{
				_logger.LogWarning("Job {JobId} not found for project {ProjectId}", jobId, migrationProjectId);
				return Task.FromResult((storageFile, false));
			}
			jobRecord.Status = status;
			if (endTime.HasValue)
			{
				jobRecord.EndTime = endTime.Value;
			}
			_logger.LogDebug("Updated job {JobId} status to {Status}", jobId, status);
			return Task.FromResult((storageFile, true));
		}, requirePath: true, "AIV0002");
	}

	public async Task<Result> DeleteJobAsync(string projectRootPath, string migrationProjectId, string jobId)
	{
		return await ExecuteWithLockAsync(projectRootPath, "delete job " + jobId, delegate(JobStorageFile<TOptions> storageFile)
		{
			int num = storageFile.Jobs.RemoveAll((JobRecord<TOptions> j) => j.JobId == jobId && j.MigrationProjectId == migrationProjectId);
			if (num > 0)
			{
				_logger.LogInformation("Deleted job {JobId} for project {ProjectId}", jobId, migrationProjectId);
			}
			return Task.FromResult((storageFile, num > 0));
		}, requirePath: false);
	}

	private async Task<Result<T>> ExecuteReadOnlyAsync<T>(string projectRootPath, string operationName, Func<JobStorageFile<TOptions>, T> operation, T defaultOnEmptyPath)
	{
		ObjectDisposedException.ThrowIf(_disposed, this);
		if (string.IsNullOrEmpty(projectRootPath))
		{
			return Result<T>.Success(defaultOnEmptyPath);
		}
		try
		{
			await _fileLock.WaitAsync();
			try
			{
				return Result<T>.Success(operation(await LoadStorageFileAsync(projectRootPath)));
			}
			finally
			{
				_fileLock.Release();
			}
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Failed to {Operation}", operationName);
			return Result<T>.Failure("AIV9999", ("message", ex.Message));
		}
	}

	private async Task<Result> ExecuteWithLockAsync(string projectRootPath, string operationName, Func<JobStorageFile<TOptions>, Task<(JobStorageFile<TOptions> file, bool shouldSave)>> operation, bool requirePath, string? notFoundError = null)
	{
		ObjectDisposedException.ThrowIf(_disposed, this);
		if (string.IsNullOrEmpty(projectRootPath))
		{
			return requirePath ? Result.Failure("PRJ0010", ("projectRootPath", "null or empty")) : Result.Success();
		}
		try
		{
			await _fileLock.WaitAsync();
			try
			{
				(JobStorageFile<TOptions>, bool) obj = await operation(await LoadStorageFileAsync(projectRootPath));
				var (storageFile, _) = obj;
				if (obj.Item2)
				{
					await SaveStorageFileAsync(projectRootPath, storageFile);
				}
				else if (notFoundError != null)
				{
					return Result.Failure(notFoundError, ("message", "Job not found"));
				}
				return Result.Success();
			}
			finally
			{
				_fileLock.Release();
			}
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Failed to {Operation}", operationName);
			return Result.Failure("AIV9999", ("message", ex.Message));
		}
	}

	private string GetStorageFilePath(string projectRootPath)
	{
		return Path.Combine(projectRootPath, StorageFilePath);
	}

	private async Task<JobStorageFile<TOptions>> LoadStorageFileAsync(string projectRootPath)
	{
		string storageFilePath = GetStorageFilePath(projectRootPath);
		if (!File.Exists(storageFilePath))
		{
			return new JobStorageFile<TOptions>();
		}
		string value = await File.ReadAllTextAsync(storageFilePath);
		if (string.IsNullOrWhiteSpace(value))
		{
			return new JobStorageFile<TOptions>();
		}
		JobStorageFile<TOptions> jobStorageFile = JsonConvert.DeserializeObject<JobStorageFile<TOptions>>(value) ?? new JobStorageFile<TOptions>();
		if (jobStorageFile.SchemaVersion < 1)
		{
			jobStorageFile = MigrateSchema(jobStorageFile);
		}
		return jobStorageFile;
	}

	protected virtual JobStorageFile<TOptions> MigrateSchema(JobStorageFile<TOptions> storageFile)
	{
		_logger.LogInformation("Migrating storage file from schema version {OldVersion} to {NewVersion}", storageFile.SchemaVersion, 1);
		storageFile.SchemaVersion = 1;
		return storageFile;
	}

	private async Task SaveStorageFileAsync(string projectRootPath, JobStorageFile<TOptions> storageFile)
	{
		string storageFilePath = GetStorageFilePath(projectRootPath);
		string directoryName = Path.GetDirectoryName(storageFilePath);
		if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		storageFile.SchemaVersion = 1;
		string contents = JsonConvert.SerializeObject(storageFile, Formatting.Indented);
		await File.WriteAllTextAsync(storageFilePath, contents);
	}
}
