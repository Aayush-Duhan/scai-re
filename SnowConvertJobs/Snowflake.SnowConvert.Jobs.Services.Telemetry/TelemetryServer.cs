using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Mobilize.Common.ElectronCGIAdapter;
using Mobilize.Common.TelemetryMonitor.Interfaces;
using Snowflake.SnowConvert.Jobs.Services.Telemetry.Models;
using Snowflake.SnowConvertDesktop.Common.Utils;

namespace Snowflake.SnowConvert.Jobs.Services.Telemetry;

[ExcludeFromCodeCoverage]
public class TelemetryServer : ICgiServer
{
	private static class Messages
	{
		public const string TrackEvent = "trackEvent";

		public const string TrackMetric = "trackMetric";

		public const string TrackError = "trackError";

		public const string SetAccountMetadata = "setAccountMetadata";
	}

	private readonly ITelemetryService telemetryService;

	private const string Process = "Process";

	private const string Main = "Main";

	public string Prefix => "telemetry";

	public TelemetryServer(ITelemetryService telemetryService)
	{
		this.telemetryService = telemetryService;
		InitializeTags();
	}

	private void InitializeTags()
	{
		telemetryService.CommonTags["Process"] = "Main";
	}

	public void SubscribeConnection(IExecutionConnection connection)
	{
		SubscribeTrackEvent(connection);
		SubscribeSetAccountMetadata(connection);
	}

	private void SubscribeTrackEvent(IExecutionConnection connection)
	{
		connection.OnAsync("trackEvent", delegate(TelemetryMessage message)
		{
			telemetryService.TrackEvent(message.EventName, message.Data, message.Tags);
			return Task.FromResult(MaybeError<string>.NoError());
		});
		connection.OnAsync("trackMetric", delegate(TelemetryMetric message)
		{
			telemetryService.TrackMetric(message.MetricName, message.Value, message.Tags);
			return Task.FromResult(MaybeError<string>.NoError());
		});
		connection.OnAsync("trackError", delegate(TelemetryErrorEvent error)
		{
			telemetryService.TrackException(new Exception(error.Message), error.Error, error.Tags);
			return Task.FromResult(MaybeError<string>.NoError());
		});
	}

	private void SubscribeSetAccountMetadata(IExecutionConnection connection)
	{
		connection.OnAsync("setAccountMetadata", delegate(SetAccountMetadataRequest request)
		{
			if (!string.IsNullOrEmpty(request.SnowflakeAccountId))
			{
				telemetryService.CommonTags["snowflakeAccountId"] = request.SnowflakeAccountId;
			}
			if (!string.IsNullOrEmpty(request.SnowflakeUser))
			{
				telemetryService.CommonTags["snowflakeUser"] = request.SnowflakeUser;
			}
			return Task.FromResult(MaybeError<string>.NoError());
		});
	}
}
