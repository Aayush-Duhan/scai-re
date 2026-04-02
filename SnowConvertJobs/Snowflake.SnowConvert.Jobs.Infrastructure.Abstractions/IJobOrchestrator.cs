using System;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Interfaces;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;

namespace Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;

public interface IJobOrchestrator<in TOptions, TResult, TState> where TState : ICloneable<TState>
{
	string JobType { get; }

	string StartJob(string migrationProjectId, TOptions options, Action<JobState<TState>> onStateChanged);

	JobResult<JobState<TState>> GetJobState(string migrationProjectId, string jobId);

	JobResult<TResult> GetJobResult(string migrationProjectId, string jobId);

	JobResult<string> CancelJob(string migrationProjectId, string jobId);

	TState CreateInitialState(TOptions options);
}
