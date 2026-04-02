using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Mobilize.Common.TelemetryMonitor.TelemetryProcessor;

namespace Mobilize.Common.TelemetryMonitor.Interfaces;

public class TelemetryUploadResult
{
	private readonly bool ok;

	private readonly string? internalError;

	private readonly IEnumerable<TelemetryDataItem<IEvent>>? internalItemsThatWereNotUploaded;

	private TelemetryUploadResult(bool ok, string? error = null, IEnumerable<TelemetryDataItem<IEvent>>? itemsThatWereNotUploaded = null)
	{
		this.ok = ok;
		internalError = error;
		internalItemsThatWereNotUploaded = itemsThatWereNotUploaded;
	}

	public bool TryRead([MaybeNullWhen(true)] out string error, [MaybeNullWhen(true)] out IEnumerable<TelemetryDataItem<IEvent>> eventsThatWereNotUploaded)
	{
		if (ok)
		{
			error = null;
			eventsThatWereNotUploaded = null;
			return true;
		}
		error = internalError;
		eventsThatWereNotUploaded = internalItemsThatWereNotUploaded;
		return false;
	}

	public static TelemetryUploadResult Success()
	{
		return new TelemetryUploadResult(ok: true);
	}

	public static TelemetryUploadResult Failure(string error, IEnumerable<TelemetryDataItem<IEvent>> events)
	{
		return new TelemetryUploadResult(ok: false, error, events);
	}
}
