using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mobilize.Common.TelemetryMonitor.TelemetryProcessor;

namespace Mobilize.Common.TelemetryMonitor.Interfaces;

public interface ITelemetryUploader : IAsyncDisposable
{
	Task<List<TelemetryUploadResult>> UploadItems(IEnumerable<TelemetryDataItem<IEvent>> items);
}
