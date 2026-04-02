using System;

namespace Snowflake.DataMigrator.Core.Infrastructure.Dtos;

public class TelemetrySettingsDto
{
	private string? _sessionId;

	public string InstrumentationKey { get; init; } = string.Empty;

	public string TelemetryApiUrl { get; init; } = string.Empty;

	public bool IsEnabled { get; init; } = true;

	public string ProductName { get; init; } = "Snowflake.DataMigrator.Core";

	public string SessionId
	{
		get
		{
			return _sessionId ?? (_sessionId = Guid.NewGuid().ToString());
		}
		init
		{
			_sessionId = value;
		}
	}
}
