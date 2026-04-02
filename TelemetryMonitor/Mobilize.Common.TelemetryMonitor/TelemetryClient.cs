using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Mobilize.Common.TelemetryMonitor.Interfaces;
using Mobilize.Common.TelemetryMonitor.Models;
using Mobilize.Common.TelemetryMonitor.Queues;
using Mobilize.Common.TelemetryMonitor.TelemetryProcessor;
using Mobilize.Common.TelemetryMonitor.Utils;
using Mobilize.Common.Utils.LoggerUtils;
using Newtonsoft.Json;

namespace Mobilize.Common.TelemetryMonitor;

public sealed class TelemetryClient : ITelemetryClient, IAsyncDisposable, IDisposable
{
	private readonly string sessionId;

	private readonly TelemetryConfiguration config;

	private readonly ITelemetryQueue queue;

	private readonly ILogger logger;

	private readonly BackgroundThread autoFlushThread;

	private readonly object autoFlushThreadLockObject = new object();

	private readonly bool requiresTrackSessionEvents;

	private bool hasAutoFlushStarted;

	private long sequenceNumber;

	private bool isDisposed;

	private bool sessionClosedEventHasBeenTracked;

	private bool isTelemetryEnabled = true;

	private bool ShouldTrackAndFlushEvents
	{
		get
		{
			if (IsTelemetryEnabled)
			{
				return !isDisposed;
			}
			return false;
		}
	}

	public bool IsTelemetryEnabled
	{
		get
		{
			return isTelemetryEnabled;
		}
		set
		{
			isTelemetryEnabled = value;
			if (!isTelemetryEnabled)
			{
				logger.LogWarning("[Telemetry Monitor] Telemetry has been disabled.");
			}
		}
	}

	public TelemetryClient(Guid sessionId, TelemetryConfiguration config, ILogger? logger = null, Dictionary<string, string>? initialEventAttributes = null)
		: this(sessionId.ToString(), config, logger, initialEventAttributes)
	{
	}

	public TelemetryClient(string sessionId, TelemetryConfiguration config, ILogger? logger = null, Dictionary<string, string>? initialEventAttributes = null)
		: this(sessionId, config, CreateDefaultQueue(config, logger ?? CreateDefaultLogger()), logger, initialEventAttributes)
	{
	}

	public TelemetryClient(string sessionId, TelemetryConfiguration config, ITelemetryQueue queue, ILogger? logger = null, Dictionary<string, string>? initialEventAttributes = null)
	{
		this.logger = new RobustLogger(logger ?? CreateDefaultLogger());
		requiresTrackSessionEvents = config.RequiresTrackingSessionEvents;
		IsTelemetryEnabled = config.IsTelemetryEnabled;
		this.sessionId = sessionId;
		this.queue = queue;
		this.config = config;
		autoFlushThread = new BackgroundThread(async delegate(CancellationToken cancellationToken)
		{
			await FlushAsync().WaitAsync(cancellationToken);
		}, executeManyTimes: true, config.FlushingCycleDuration);
		hasAutoFlushStarted = false;
		sequenceNumber = 0L;
		isDisposed = false;
		StartSession(initialEventAttributes);
	}

	private void StartSession(Dictionary<string, string>? initialEventAttributes)
	{
		if (requiresTrackSessionEvents)
		{
			if (initialEventAttributes == null)
			{
				initialEventAttributes = new Dictionary<string, string>();
			}
			TrackEvent("Session Started", initialEventAttributes);
		}
	}

	public void CloseSession()
	{
		CloseSessionAsync().Wait();
	}

	public async Task CloseSessionAsync()
	{
		if (requiresTrackSessionEvents && !sessionClosedEventHasBeenTracked)
		{
			TrackEvent("Session Finished", new Dictionary<string, string>());
			sessionClosedEventHasBeenTracked = true;
		}
		await FlushAsync();
	}

	private static ITelemetryQueue CreateDefaultQueue(TelemetryConfiguration config, ILogger logger)
	{
		ITelemetryUploader uploader = new TelemetryUploader(config.HttpClient, config.TelemetryApiUrl);
		if (string.IsNullOrEmpty(config.PathForLocalStorage))
		{
			return new InMemoryQueue(uploader, logger);
		}
		try
		{
			return new SqliteQueue(uploader, config.PathForLocalStorage, logger, config.InstrumentationKey);
		}
		catch (Exception exception)
		{
			logger.LogError(exception, "[Telemetry Monitor] An error occurred while creating the telemetry client's queue.");
			return new InMemoryQueue(uploader, logger);
		}
	}

	private static ILogger CreateDefaultLogger()
	{
		return new NullLogger();
	}

	public void TrackEvent(string name, Dictionary<string, string> attributes)
	{
		try
		{
			if (ShouldTrackAndFlushEvents)
			{
				Event telemetryData = new Event(name, sequenceNumber++, attributes);
				TrackItem(new TelemetryDataItem<IEvent>(telemetryData, config.ProductName, sessionId, config.InstrumentationKey));
			}
		}
		catch (Exception exception)
		{
			logger.LogError(exception, "[Telemetry Monitor] An exception was thrown while trying to track event '" + name + "'");
		}
	}

	public void TrackEvent(string name, object data)
	{
		TrackEvent(name, new Dictionary<string, string> { 
		{
			"payload",
			JsonConvert.SerializeObject(data)
		} });
	}

	public void TrackException(Exception exception, object data)
	{
		TrackException(exception, new Dictionary<string, string> { 
		{
			"payload",
			JsonConvert.SerializeObject(data)
		} });
	}

	public void TrackException(Exception exception, Dictionary<string, string> attributes)
	{
		try
		{
			if (ShouldTrackAndFlushEvents)
			{
				ExceptionEvent telemetryData = new ExceptionEvent(exception, sequenceNumber++, attributes);
				TrackItem(new TelemetryDataItem<IEvent>(telemetryData, config.ProductName, sessionId, config.InstrumentationKey));
			}
		}
		catch (Exception exception2)
		{
			logger.LogError(exception2, "[Telemetry Monitor] An exception was thrown while trying to track an exception event '" + exception.Message + "'");
		}
	}

	private void TrackItem(TelemetryDataItem<IEvent> item)
	{
		queue.AddItem(item);
		StartAutoFlushIfNecessary();
	}

	private void StartAutoFlushIfNecessary()
	{
		lock (autoFlushThreadLockObject)
		{
			if (!hasAutoFlushStarted)
			{
				autoFlushThread.Start();
				hasAutoFlushStarted = true;
			}
		}
	}

	public void Flush()
	{
		FlushAsync().Wait();
	}

	public async Task FlushAsync()
	{
		if (!ShouldTrackAndFlushEvents)
		{
			return;
		}
		try
		{
			await queue.ProcessCurrentQueue();
		}
		catch (OperationCanceledException)
		{
		}
	}

	public async ValueTask DisposeAsync()
	{
		if (!isDisposed)
		{
			await CloseSessionAsync();
			isDisposed = true;
			await autoFlushThread.DisposeAsync();
			await queue.DisposeAsync();
			logger.Dispose();
		}
	}

	public void Dispose()
	{
		DisposeAsync().AsTask().GetAwaiter().GetResult();
	}
}
