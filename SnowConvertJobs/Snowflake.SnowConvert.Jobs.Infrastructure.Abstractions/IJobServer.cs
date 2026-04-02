using Mobilize.Common.ElectronCGIAdapter;

namespace Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;

public interface IJobServer<TState>
{
	void SubscribeStartJob(IExecutionConnection connection);

	void SubscribeGetJobState(IExecutionConnection connection);

	void SubscribeGetJobResult(IExecutionConnection connection);

	void SubscribeCancelJob(IExecutionConnection connection);
}
