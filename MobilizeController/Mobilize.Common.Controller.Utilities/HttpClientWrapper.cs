using System;
using System.Net.Http;
using System.Threading.Tasks;
using Mobilize.Common.Controller.Interfaces;

namespace Mobilize.Common.Controller.Utilities;

public class HttpClientWrapper : IHttpClient
{
	private readonly HttpClient httpClient = new HttpClient();

	public async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request)
	{
		return await httpClient.SendAsync(request);
	}

	public void SetTimeout(TimeSpan timeSpan)
	{
		httpClient.Timeout = timeSpan;
	}
}
