using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Mobilize.Common.TelemetryMonitor.Interfaces;

namespace Snowflake.DataMigrator.Core.Infrastructure.Telemetry;

[ExcludeFromCodeCoverage]
public class NullTelemetryClient : ITelemetryService, ITelemetryClient, IAsyncDisposable, IDisposable
{
	public bool IsTelemetryEnabled { get; set; }

	public Dictionary<string, string> CommonTags { get; } = new Dictionary<string, string>();

	public void TrackEvent(string name, Dictionary<string, string> attributes)
	{
	}

	public void TrackEvent(string name, object data)
	{
	}

	public void TrackException(Exception exception, Dictionary<string, string> attributes)
	{
	}

	public void TrackException(Exception exception, object data)
	{
	}

	public void Flush()
	{
	}

	public Task FlushAsync()
	{
		return Task.CompletedTask;
	}

	public void Dispose()
	{
	}

	public ValueTask DisposeAsync()
	{
		return ValueTask.CompletedTask;
	}

	public void TrackEvent(string name, object data, Dictionary<string, string> tags)
	{
	}

	public void TrackException(Exception exception, object data, Dictionary<string, string> tags)
	{
	}

	public void TrackMetric(string name, int value, Dictionary<string, string> tags)
	{
	}
}
