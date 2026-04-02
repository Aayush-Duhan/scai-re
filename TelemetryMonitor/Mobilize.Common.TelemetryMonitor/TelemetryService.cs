using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mobilize.Common.TelemetryMonitor.Interfaces;
using Mobilize.Common.TelemetryMonitor.Models;

namespace Mobilize.Common.TelemetryMonitor;

public class TelemetryService : ITelemetryService, ITelemetryClient, IAsyncDisposable, IDisposable
{
	private readonly ITelemetryClient telemetryClient;

	public bool IsTelemetryEnabled { get; set; }

	public Dictionary<string, string> CommonTags { get; }

	public TelemetryService(string sessionId, ITelemetryClient telemetryClient, Dictionary<string, string> commonTags)
	{
		CommonTags = commonTags;
		this.telemetryClient = telemetryClient;
		CommonTags["SessionId"] = sessionId;
	}

	public void TrackEvent(string name, Dictionary<string, string> attributes)
	{
		telemetryClient.TrackEvent(name, new TelemetryOOBEvent(name, attributes)
		{
			Tags = CommonTags
		});
	}

	public void TrackEvent(string name, object data)
	{
		telemetryClient.TrackEvent(name, new TelemetryOOBEvent(name, data)
		{
			Tags = CommonTags
		});
	}

	public void TrackException(Exception exception, Dictionary<string, string> attributes)
	{
		telemetryClient.TrackEvent("Error", new TelemetryOOBEvent(exception.GetType().Name, new
		{
			Message = exception.Message,
			Stack = exception.StackTrace,
			Attributes = attributes
		})
		{
			Tags = CommonTags
		});
	}

	public void TrackException(Exception exception, object data)
	{
		telemetryClient.TrackEvent("Error", new TelemetryOOBEvent(exception.GetType().Name, data)
		{
			Tags = CommonTags
		});
	}

	public void Flush()
	{
		telemetryClient.Flush();
	}

	public Task FlushAsync()
	{
		return telemetryClient.FlushAsync();
	}

	public void TrackEvent(string name, object data, Dictionary<string, string> tags)
	{
		telemetryClient.TrackEvent(name, new TelemetryOOBEvent(name, data)
		{
			Tags = MergeTags(tags)
		});
	}

	public void TrackException(Exception exception, object data, Dictionary<string, string> tags)
	{
		telemetryClient.TrackEvent("Error", new TelemetryOOBEvent(exception.GetType().Name, new
		{
			Message = exception.Message,
			Stack = exception.StackTrace
		})
		{
			Tags = MergeTags(tags)
		});
	}

	public void TrackMetric(string name, int value, Dictionary<string, string> tags)
	{
		telemetryClient.TrackEvent(name, new TelemetryOOBEvent(name, value)
		{
			Tags = MergeTags(tags)
		});
	}

	public ValueTask DisposeAsync()
	{
		return telemetryClient.DisposeAsync();
	}

	public void Dispose()
	{
		telemetryClient.Dispose();
	}

	private Dictionary<string, string> MergeTags(Dictionary<string, string> tags)
	{
		return CommonTags.Concat<KeyValuePair<string, string>>(tags.Where<KeyValuePair<string, string>>((KeyValuePair<string, string> t) => !Enumerable.Contains(CommonTags.Keys, t.Key))).ToDictionary((KeyValuePair<string, string> t) => t.Key, (KeyValuePair<string, string> t) => t.Value);
	}
}
