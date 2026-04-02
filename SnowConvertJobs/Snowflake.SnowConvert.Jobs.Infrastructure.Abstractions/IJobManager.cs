using System;
using System.Diagnostics.CodeAnalysis;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Interfaces;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;

namespace Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;

public interface IJobManager<TResult, TState> where TState : ICloneable<TState>
{
	JobContext<TState> CreateJob(string migrationProjectId, Action<JobState<TState>> onJobStateChanged, TState initialState);

	JobContext<TState> LoadJob(string migrationProjectId, string jobId, Action<JobState<TState>> onJobStateChanged, TState currentState);

	JobContext<TState>? GetJob(string migrationProjectId, string jobId);

	bool CancelJob(string migrationProjectId, string jobId);

	void StoreResult(string migrationProjectId, string jobId, TResult result);

	bool TryGetResult(string migrationProjectId, string jobId, [MaybeNullWhen(false)] out TResult result);

	void CleanupOldJobs(TimeSpan age);
}
