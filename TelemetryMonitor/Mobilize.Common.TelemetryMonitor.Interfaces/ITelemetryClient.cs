using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mobilize.Common.TelemetryMonitor.Interfaces;

public interface ITelemetryClient : IAsyncDisposable, IDisposable
{
	bool IsTelemetryEnabled { get; set; }

	void TrackEvent(string name, Dictionary<string, string> attributes);

	void TrackEvent(string name, object data);

	void TrackException(Exception exception, Dictionary<string, string> attributes);

	void TrackException(Exception exception, object data);

	void Flush();

	Task FlushAsync();
}
