using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.ApiModels;

[Serializable]
[ExcludeFromCodeCoverage]
public class MigrationProject
{
	[JsonProperty(PropertyName = "name", Required = Required.Always)]
	public required string Name { get; set; }

	[JsonProperty(PropertyName = "source_dialect", Required = Required.Always)]
	public required string SourceDialect { get; set; }
}
