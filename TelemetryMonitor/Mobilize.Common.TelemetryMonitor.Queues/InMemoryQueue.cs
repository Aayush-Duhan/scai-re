using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mobilize.Common.TelemetryMonitor.Interfaces;
using Mobilize.Common.TelemetryMonitor.TelemetryProcessor;
using Mobilize.Common.Utils.LoggerUtils;

namespace Mobilize.Common.TelemetryMonitor.Queues;

public sealed class InMemoryQueue : ITelemetryQueue, IAsyncDisposable
{
	private readonly ITelemetryUploader uploader;

	private readonly ConcurrentQueue<TelemetryDataItem<IEvent>> internalQueue;

	private readonly ILogger logger;

	private bool isDisposed;

	private bool ShouldContinueToEnqueue => !isDisposed;

	private bool ShouldContinueToProcess => !isDisposed;

	public InMemoryQueue(ITelemetryUploader uploader, ILogger logger)
	{
		this.uploader = uploader;
		this.logger = logger;
		internalQueue = new ConcurrentQueue<TelemetryDataItem<IEvent>>();
		isDisposed = false;
	}

	public Task AddItem(TelemetryDataItem<IEvent> item)
	{
		if (ShouldContinueToEnqueue)
		{
			internalQueue.Enqueue(item);
		}
		return Task.CompletedTask;
	}

	private async Task AddItems(IEnumerable<TelemetryDataItem<IEvent>> items)
	{
		if (!ShouldContinueToEnqueue)
		{
			return;
		}
		foreach (TelemetryDataItem<IEvent> item in items)
		{
			await AddItem(item);
		}
	}

	public async Task ProcessCurrentQueue()
	{
		if (!ShouldContinueToProcess)
		{
			return;
		}
		List<TelemetryDataItem<IEvent>> list = new List<TelemetryDataItem<IEvent>>();
		TelemetryDataItem<IEvent> result;
		while (internalQueue.TryDequeue(out result))
		{
			list.Add(result);
		}
		if (!list.Any())
		{
			return;
		}
		foreach (TelemetryUploadResult item in await uploader.UploadItems(list))
		{
			if (!item.TryRead(out string error, out IEnumerable<TelemetryDataItem<IEvent>> eventsThatWereNotUploaded))
			{
				logger.LogError("An error occurred while uploading a batch of telemetry events: $" + error);
				await AddItems(eventsThatWereNotUploaded);
			}
		}
	}

	public async ValueTask DisposeAsync()
	{
		if (!isDisposed)
		{
			isDisposed = true;
			await uploader.DisposeAsync();
		}
	}
}
