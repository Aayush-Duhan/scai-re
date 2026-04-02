using System;
using System.Threading.Tasks;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Interfaces;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;

public interface IAsyncJobOrchestrator<in TOptions, in TLoadingOptions, TResult, TStateData> : IJobOrchestrator<TOptions, TResult, TStateData> where TStateData : ICloneable<TStateData>
{
	Task<Result<TStateData>> WatchJobAsync(string migrationProjectId, string jobId, TLoadingOptions options, Action<JobState<TStateData>> onStateChanged, bool startPolling = true);

	void StopPollingStateChanges(string migrationProjectId, string jobId);
}
