using System;
using Mobilize.Common.TelemetryMonitor.Interfaces;
using Mobilize.Common.TelemetryMonitor.Utils;
using Mobilize.Common.TelemetryMonitor.Wrappers;
using Mobilize.Common.Utils.LoggerUtils;

namespace Mobilize.Common.TelemetryMonitor;

public class TelemetryConfiguration
{
	public IHttpClient HttpClient { get; set; }

	public ILogger Logger { get; set; }

	public string ProductName { get; }

	public string InstrumentationKey { get; }

	public TimeSpan FlushingCycleDuration { get; set; }

	public string TelemetryApiUrl { get; set; }

	public string? PathForLocalStorage { get; set; }

	public bool RequiresTrackingSessionEvents { get; set; }

	public bool IsTelemetryEnabled { get; set; }

	public TelemetryConfiguration(string productName, string instrumentationKey, string telemetryApiUrl, string? pathForLocalStorage = null, IHttpClient? httpClient = null, ILogger? logger = null, bool requiresTrackSessionEvents = true, bool isTelemetryEnabled = true)
	{
		ProductName = productName;
		InstrumentationKey = instrumentationKey;
		PathForLocalStorage = pathForLocalStorage;
		HttpClient = httpClient ?? new HttpClient();
		Logger = logger ?? new NullLogger();
		FlushingCycleDuration = TimeSpan.FromSeconds(30.0);
		TelemetryApiUrl = telemetryApiUrl;
		RequiresTrackingSessionEvents = requiresTrackSessionEvents;
		IsTelemetryEnabled = isTelemetryEnabled;
	}
}
