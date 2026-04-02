using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Controller.Configuration;

[Serializable]
[ExcludeFromCodeCoverage]
public class StartupOptions
{
	public string Environment { get; set; } = "dev";

	public string SessionId { get; set; } = Guid.CreateVersion7().ToString();

	public string InstrumentationKey { get; set; } = string.Empty;

	public bool HasPermissionToReportTelemetryData { get; set; }

	public bool HasPermissionToReportAssessmentData { get; set; }

	public string LogFilesDirectory { get; set; } = string.Empty;

	public string ExecutionTimestamp { get; set; } = DateTime.UtcNow.ToString("yyyy-MM-dd_HH-mm-ss-fff");

	public bool IsSmaMode { get; set; }

	public static StartupOptions ParseStartupOptions(string[] args)
	{
		return JsonConvert.DeserializeObject<StartupOptions>(args[0]);
	}
}
