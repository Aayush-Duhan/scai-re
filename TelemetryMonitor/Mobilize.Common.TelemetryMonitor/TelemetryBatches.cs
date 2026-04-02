using System.Collections.Generic;
using Mobilize.Common.TelemetryMonitor.Interfaces;
using Mobilize.Common.TelemetryMonitor.Models;
using Mobilize.Common.TelemetryMonitor.TelemetryProcessor;

namespace Mobilize.Common.TelemetryMonitor;

public class TelemetryBatches
{
	public List<EventBatch> NormalBatches { get; } = new List<EventBatch>();

	public List<ExceptionEventBatch> ExceptionBatches { get; } = new List<ExceptionEventBatch>();

	public List<TelemetryDataItem<IEvent>> NonProcessableItems { get; } = new List<TelemetryDataItem<IEvent>>();
}
