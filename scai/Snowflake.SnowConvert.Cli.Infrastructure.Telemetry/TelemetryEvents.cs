using System.Diagnostics.CodeAnalysis;

namespace Snowflake.SnowConvert.Cli.Infrastructure.Telemetry;

[ExcludeFromCodeCoverage]
public static class TelemetryEvents
{
	public const string CREATE_NEW_PROJECT = "Cli project {name} created successfully";
}
