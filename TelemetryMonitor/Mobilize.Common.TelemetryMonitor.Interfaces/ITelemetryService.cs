using System;
using System.Collections.Generic;

namespace Mobilize.Common.TelemetryMonitor.Interfaces;

public interface ITelemetryService : ITelemetryClient, IAsyncDisposable, IDisposable
{
	Dictionary<string, string> CommonTags { get; }

	void TrackEvent(string name, object data, Dictionary<string, string> tags);

	void TrackException(Exception exception, object data, Dictionary<string, string> tags);

	void TrackMetric(string name, int value, Dictionary<string, string> tags);
}
