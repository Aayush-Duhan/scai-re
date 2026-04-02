using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mobilize.Common.TelemetryMonitor.Interfaces;
using Mobilize.Common.TelemetryMonitor.Models;
using Mobilize.Common.TelemetryMonitor.TelemetryProcessor;

namespace Mobilize.Common.TelemetryMonitor;

public sealed class TelemetryUploader : ITelemetryUploader, IAsyncDisposable
{
	private readonly IHttpClient httpClient;

	private readonly string telemetryApiUrl;

	private bool isDisposed;

	public TelemetryUploader(IHttpClient httpClient, string telemetryApiUrl)
	{
		this.httpClient = httpClient;
		this.telemetryApiUrl = telemetryApiUrl;
		isDisposed = false;
	}

	public async Task<List<TelemetryUploadResult>> UploadItems(IEnumerable<TelemetryDataItem<IEvent>> items)
	{
		TelemetryBatches preparedBatches = PrepareBatches(items);
		List<TelemetryUploadResult> results = new List<TelemetryUploadResult>();
		foreach (EventBatch normalBatch in preparedBatches.NormalBatches)
		{
			List<TelemetryUploadResult> list = results;
			list.Add(await UploadBatch(normalBatch));
		}
		foreach (ExceptionEventBatch exceptionBatch in preparedBatches.ExceptionBatches)
		{
			List<TelemetryUploadResult> list = results;
			list.Add(await UploadBatch(exceptionBatch));
		}
		if (preparedBatches.NonProcessableItems.Any())
		{
			string error = $"There are {preparedBatches.NonProcessableItems.Count} events that cannot be processed.";
			results.Add(TelemetryUploadResult.Failure(error, preparedBatches.NonProcessableItems));
		}
		return results;
	}

	private static TelemetryBatches PrepareBatches(IEnumerable<TelemetryDataItem<IEvent>> items)
	{
		TelemetryBatches telemetryBatches = new TelemetryBatches();
		foreach (IGrouping<string, TelemetryDataItem<IEvent>> item in from item in items
			group item by item.SessionId)
		{
			Guid sessionGuid = Guid.Parse(item.Key);
			string productName = item.First().ProductName;
			string instrumentationKey = item.First().InstrumentationKey;
			EventBatch eventBatch = new EventBatch(sessionGuid, productName, instrumentationKey);
			ExceptionEventBatch exceptionEventBatch = new ExceptionEventBatch(sessionGuid, productName, instrumentationKey);
			foreach (TelemetryDataItem<IEvent> item2 in item)
			{
				switch (item2.EventType)
				{
				case ItemType.EventTypeNormal:
					if (item2.TelemetryData is Event nextEvent2)
					{
						if (!eventBatch.TryAddEvent(nextEvent2))
						{
							telemetryBatches.NormalBatches.Add(eventBatch);
							eventBatch = new EventBatch(sessionGuid, productName, instrumentationKey);
							eventBatch.TryAddEvent(nextEvent2);
						}
						continue;
					}
					break;
				case ItemType.EventTypeException:
					if (item2.TelemetryData is ExceptionEvent nextEvent)
					{
						if (!exceptionEventBatch.TryAddEvent(nextEvent))
						{
							telemetryBatches.ExceptionBatches.Add(exceptionEventBatch);
							exceptionEventBatch = new ExceptionEventBatch(sessionGuid, productName, instrumentationKey);
							exceptionEventBatch.TryAddEvent(nextEvent);
						}
						continue;
					}
					break;
				}
				telemetryBatches.NonProcessableItems.Add(item2);
			}
			if (eventBatch.Events.Any())
			{
				telemetryBatches.NormalBatches.Add(eventBatch);
			}
			if (exceptionEventBatch.Events.Any())
			{
				telemetryBatches.ExceptionBatches.Add(exceptionEventBatch);
			}
		}
		return telemetryBatches;
	}

	private async Task<TelemetryUploadResult> UploadBatch(EventBatch batch)
	{
		try
		{
			await httpClient.SendEventBatch(telemetryApiUrl, batch);
			return TelemetryUploadResult.Success();
		}
		catch (Exception ex)
		{
			return TelemetryUploadResult.Failure(ex.Message, ExtractItemsFromBatch(batch));
		}
	}

	private static IEnumerable<TelemetryDataItem<IEvent>> ExtractItemsFromBatch<T>(ITelemetryBatch<T> batchOfEvents) where T : IEvent
	{
		return batchOfEvents.Events.Select((T @event) => new TelemetryDataItem<IEvent>(@event, batchOfEvents.ProductName, batchOfEvents.SessionGuid.ToString(), batchOfEvents.InstrumentationKey));
	}

	private async Task<TelemetryUploadResult> UploadBatch(ExceptionEventBatch batch)
	{
		try
		{
			await httpClient.SendExceptionEventBatch(telemetryApiUrl, batch);
			return TelemetryUploadResult.Success();
		}
		catch (Exception ex)
		{
			return TelemetryUploadResult.Failure(ex.Message, ExtractItemsFromBatch(batch));
		}
	}

	public async ValueTask DisposeAsync()
	{
		if (!isDisposed)
		{
			isDisposed = true;
			await httpClient.DisposeAsync();
		}
	}
}
