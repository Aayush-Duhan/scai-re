using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.SmaDataSource.models;

[Serializable]
[ExcludeFromCodeCoverage]
public class DataSourceOperationResult
{
	[JsonProperty(Required = Required.Always)]
	public required string Status { get; set; }

	[JsonProperty(Required = Required.Always)]
	public required string Message { get; set; }

	[JsonProperty]
	public Dictionary<string, object?>[]? Data { get; set; }
}
