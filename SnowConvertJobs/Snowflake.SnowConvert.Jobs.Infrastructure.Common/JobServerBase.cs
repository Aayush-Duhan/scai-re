using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Mobilize.Common.ElectronCGIAdapter;
using Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Interfaces;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Payloads;

namespace Snowflake.SnowConvert.Jobs.Infrastructure.Common;

[ExcludeFromCodeCoverage]
public abstract class JobServerBase<TOptions, TResult, TState>(IJobOrchestrator<TOptions, TResult, TState> orchestrator) : ICgiServer, IJobServer<TState> where TState : ICloneable<TState>
{
	public abstract string Prefix { get; }

	public virtual void SubscribeConnection(IExecutionConnection connection)
	{
		SubscribeStartJob(connection);
		SubscribeGetJobState(connection);
		SubscribeGetJobResult(connection);
		SubscribeCancelJob(connection);
	}

	public virtual void SubscribeStartJob(IExecutionConnection connection)
	{
		connection.OnAsync("startJob", delegate(CreateJobRequest<TOptions> payload)
		{
			string jobId = _003Corchestrator_003EP.StartJob(payload.MigrationProjectId, payload.Options, delegate(JobState<TState> jobState)
			{
				OnJobStateChanged(jobState, connection);
			});
			return Task.FromResult(JobResult<CreateJobResponse>.Success(new CreateJobResponse
			{
				JobId = jobId
			}));
		});
	}

	public virtual void SubscribeGetJobState(IExecutionConnection connection)
	{
		connection.OnAsync("getJobProgress", (GetJobRequest payload) => Task.FromResult(_003Corchestrator_003EP.GetJobState(payload.MigrationProjectId, payload.JobId)));
	}

	public virtual void SubscribeGetJobResult(IExecutionConnection connection)
	{
		connection.OnAsync("getJobResult", (GetJobRequest payload) => Task.FromResult(_003Corchestrator_003EP.GetJobResult(payload.MigrationProjectId, payload.JobId)));
	}

	public virtual void SubscribeCancelJob(IExecutionConnection connection)
	{
		connection.OnAsync("cancelJob", (GetJobRequest payload) => Task.FromResult(_003Corchestrator_003EP.CancelJob(payload.MigrationProjectId, payload.JobId)));
	}

	protected virtual void OnJobStateChanged(JobState<TState> jobState, IExecutionConnection connection)
	{
		connection.Send("jobStateChanged", jobState);
	}
}
