using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Infrastructure.Common.Storage.Models;

[Serializable]
public class JobStorageFile<TOptions> where TOptions : class
{
	public const int CurrentSchemaVersion = 1;

	[JsonProperty(PropertyName = "schemaVersion")]
	public int SchemaVersion { get; set; } = 1;

	[JsonProperty(PropertyName = "jobs")]
	public List<JobRecord<TOptions>> Jobs { get; set; } = new List<JobRecord<TOptions>>();
}
