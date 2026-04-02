using System;
using System.Threading.Tasks;
using Mobilize.Common.TelemetryMonitor.TelemetryProcessor;

namespace Mobilize.Common.TelemetryMonitor.Interfaces;

public interface ITelemetryQueue : IAsyncDisposable
{
	Task AddItem(TelemetryDataItem<IEvent> item);

	Task ProcessCurrentQueue();
}
