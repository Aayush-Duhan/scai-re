using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace Mobilize.Common.Controller.Interfaces;

public interface IHttpClient
{
	void SetTimeout(TimeSpan timeSpan);

	Task<HttpResponseMessage> SendAsync(HttpRequestMessage request);
}
