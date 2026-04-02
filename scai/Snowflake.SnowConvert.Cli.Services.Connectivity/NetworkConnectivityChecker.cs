using System;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Snowflake.SnowConvert.Cli.Services.Connectivity;

[ExcludeFromCodeCoverage(Justification = "This is a simple implementation of a network connectivity checker.")]
public sealed class NetworkConnectivityChecker : INetworkConnectivityChecker
{
	private static readonly Uri ProbeUri = new Uri("https://app.snowflake.com/");

	private readonly IHttpClientFactory httpClientFactory;

	private readonly ILogger<NetworkConnectivityChecker> logger;

	public NetworkConnectivityChecker(IHttpClientFactory httpClientFactory, ILogger<NetworkConnectivityChecker> logger)
	{
		this.httpClientFactory = httpClientFactory;
		this.logger = logger;
	}

	public async Task<bool> IsInternetAvailableAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!NetworkInterface.GetIsNetworkAvailable())
		{
			return false;
		}
		try
		{
			using HttpClient client = httpClientFactory.CreateClient();
			client.Timeout = TimeSpan.FromSeconds(2L);
			using HttpResponseMessage httpResponseMessage = await client.GetAsync(ProbeUri, cancellationToken);
			return httpResponseMessage.IsSuccessStatusCode;
		}
		catch (Exception exception)
		{
			logger.LogDebug(exception, "Network connectivity probe failed.");
			return false;
		}
	}
}
