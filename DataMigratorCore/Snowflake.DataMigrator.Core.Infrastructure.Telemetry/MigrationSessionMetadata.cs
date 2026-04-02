using System;
using System.Collections.Generic;

namespace Snowflake.DataMigrator.Core.Infrastructure.Telemetry;

public class MigrationSessionMetadata
{
	public string SessionId { get; }

	public string Platform { get; }

	public int TableCount { get; }

	public DateTime StartTime { get; }

	public MigrationSessionMetadata(MigrationSettings migrationSettings, string sessionId)
	{
		SessionId = sessionId;
		Platform = migrationSettings.Platform;
		TableCount = migrationSettings.Tables.Count;
		StartTime = DateTime.UtcNow;
	}

	public Dictionary<string, string> ToDictionary()
	{
		return new Dictionary<string, string>
		{
			["SessionId"] = SessionId,
			["Platform"] = Platform,
			["TableCount"] = TableCount.ToString(),
			["StartTime"] = StartTime.ToString("O")
		};
	}
}
