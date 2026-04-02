using System;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Mobilize.Common.TelemetryMonitor.Interfaces;
using Mobilize.Common.TelemetryMonitor.Models;
using Newtonsoft.Json;

namespace Mobilize.Common.TelemetryMonitor.Wrappers;

[ExcludeFromCodeCoverage]
public sealed class HttpClient : IHttpClient, IAsyncDisposable
{
	private const int TimeoutInSeconds = 20;

	private readonly System.Net.Http.HttpClient internalHttpClient = new System.Net.Http.HttpClient();

	public HttpClient()
	{
		internalHttpClient.Timeout = TimeSpan.FromSeconds(20.0);
	}

	public async Task SendEventBatch(string telemetryApiUrl, ITelemetryBatch<Event> batchOfEvents)
	{
		StringContent content = new StringContent(JsonConvert.SerializeObject(batchOfEvents), Encoding.UTF8, "application/json");
		(await internalHttpClient.PostAsync(telemetryApiUrl + "/Events", content)).EnsureSuccessStatusCode();
	}

	public async Task SendExceptionEventBatch(string telemetryApiUrl, ITelemetryBatch<ExceptionEvent> batchOfExceptions)
	{
		StringContent content = new StringContent(JsonConvert.SerializeObject(batchOfExceptions), Encoding.UTF8, "application/json");
		(await internalHttpClient.PostAsync(telemetryApiUrl + "/ExceptionEvents", content)).EnsureSuccessStatusCode();
	}

	public ValueTask DisposeAsync()
	{
		internalHttpClient.Dispose();
		return ValueTask.CompletedTask;
	}
}
