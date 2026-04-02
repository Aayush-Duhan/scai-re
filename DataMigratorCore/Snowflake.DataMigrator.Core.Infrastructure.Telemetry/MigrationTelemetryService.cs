using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mobilize.Common.TelemetryMonitor.Interfaces;

namespace Snowflake.DataMigrator.Core.Infrastructure.Telemetry;

public class MigrationTelemetryService : IDataMigrationTelemetryService
{
	private readonly ITelemetryService _telemetryService;

	private readonly object _lockObject = new object();

	public bool IsTelemetryEnabled
	{
		get
		{
			lock (_lockObject)
			{
				return _telemetryService.IsTelemetryEnabled;
			}
		}
		set
		{
			lock (_lockObject)
			{
				_telemetryService.IsTelemetryEnabled = value;
			}
		}
	}

	public MigrationTelemetryService(ITelemetryService telemetryService)
	{
		_telemetryService = telemetryService;
	}

	public void TrackMigrationStarted(MigrationSessionMetadata migrationMetadata)
	{
		if (!IsTelemetryEnabled)
		{
			return;
		}
		try
		{
			lock (_lockObject)
			{
				Dictionary<string, string> attributes = migrationMetadata.ToDictionary();
				TrackEventUnsafe(TelemetryEventNames.MigrationStarted, attributes);
			}
		}
		catch
		{
		}
	}

	public void TrackMigrationCompleted(MigrationSessionMetadata migrationMetadata, TimeSpan elapsedTime, bool isSuccessful)
	{
		if (!IsTelemetryEnabled)
		{
			return;
		}
		try
		{
			lock (_lockObject)
			{
				Dictionary<string, string> dictionary = migrationMetadata.ToDictionary();
				dictionary["ElapsedTimeSeconds"] = elapsedTime.TotalSeconds.ToString("F2");
				dictionary["IsSuccessful"] = isSuccessful.ToString();
				dictionary["EndTime"] = DateTime.UtcNow.ToString("O");
				TrackEventUnsafe(TelemetryEventNames.MigrationCompleted, dictionary);
			}
		}
		catch
		{
		}
	}

	public void TrackTableMigrationEvent(string eventType, Dictionary<string, string>? metadata = null)
	{
		if (!IsTelemetryEnabled)
		{
			return;
		}
		try
		{
			lock (_lockObject)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>
				{
					["EventType"] = eventType,
					["Timestamp"] = DateTime.UtcNow.ToString("O")
				};
				if (metadata != null)
				{
					foreach (KeyValuePair<string, string> metadatum in metadata)
					{
						dictionary[metadatum.Key] = metadatum.Value;
					}
				}
				TrackEventUnsafe(TelemetryEventNames.MigrationTableEvent, dictionary);
			}
		}
		catch
		{
		}
	}

	public void TrackPreMigrationValidation(string validationType, bool isSuccessful, Dictionary<string, string>? metadata = null)
	{
		if (!IsTelemetryEnabled)
		{
			return;
		}
		try
		{
			lock (_lockObject)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>
				{
					["ValidationType"] = validationType,
					["IsSuccessful"] = isSuccessful.ToString(),
					["Timestamp"] = DateTime.UtcNow.ToString("O")
				};
				if (metadata != null)
				{
					foreach (KeyValuePair<string, string> metadatum in metadata)
					{
						dictionary[metadatum.Key] = metadatum.Value;
					}
				}
				TrackEventUnsafe(TelemetryEventNames.PreMigrationValidation, dictionary);
			}
		}
		catch
		{
		}
	}

	public void TrackException(Exception exception, string context)
	{
		if (!IsTelemetryEnabled)
		{
			return;
		}
		try
		{
			lock (_lockObject)
			{
				Dictionary<string, string> attributes = new Dictionary<string, string>
				{
					["Context"] = context,
					["ExceptionType"] = exception.GetType().Name,
					["Timestamp"] = DateTime.UtcNow.ToString("O")
				};
				_telemetryService.TrackException(exception, attributes);
			}
		}
		catch
		{
		}
	}

	public void TrackCustomEvent(string eventName, Dictionary<string, string> attributes)
	{
		if (!IsTelemetryEnabled)
		{
			return;
		}
		try
		{
			lock (_lockObject)
			{
				Dictionary<string, string> attributes2 = new Dictionary<string, string>(attributes) { ["Timestamp"] = DateTime.UtcNow.ToString("O") };
				TrackEventUnsafe(eventName, attributes2);
			}
		}
		catch
		{
		}
	}

	public async Task FlushAsync()
	{
		if (!IsTelemetryEnabled)
		{
			return;
		}
		try
		{
			ITelemetryService telemetryService;
			lock (_lockObject)
			{
				telemetryService = _telemetryService;
			}
			await telemetryService.FlushAsync();
		}
		catch
		{
		}
	}

	private void TrackEventUnsafe(string eventName, Dictionary<string, string> attributes)
	{
		_telemetryService.TrackEvent(eventName, attributes);
	}
}
