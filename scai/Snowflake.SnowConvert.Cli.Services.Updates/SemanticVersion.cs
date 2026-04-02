using System;

namespace Snowflake.SnowConvert.Cli.Services.Updates;

public record SemanticVersion(Version BaseVersion, string[]? PrereleaseIdentifiers);
