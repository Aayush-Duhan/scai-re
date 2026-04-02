using System;
using System.Threading.Tasks;
using Mobilize.Common.TelemetryMonitor.Models;

namespace Mobilize.Common.TelemetryMonitor.Interfaces;

public interface IHttpClient : IAsyncDisposable
{
	Task SendEventBatch(string telemetryApiUrl, ITelemetryBatch<Event> batchOfEvents);

	Task SendExceptionEventBatch(string telemetryApiUrl, ITelemetryBatch<ExceptionEvent> batchOfExceptions);
}
