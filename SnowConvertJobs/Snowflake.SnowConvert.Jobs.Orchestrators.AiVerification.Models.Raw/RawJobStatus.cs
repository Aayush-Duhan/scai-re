using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models.Raw;

[Serializable]
[ExcludeFromCodeCoverage]
public class RawJobStatus
{
	[JsonProperty(PropertyName = "status", Required = Required.Always)]
	public string Status { get; set; } = string.Empty;

	[JsonProperty(PropertyName = "num_processed_code_units")]
	public int NumProcessedCodeUnits { get; set; }

	[JsonProperty(PropertyName = "num_all_code_units")]
	public int? NumAllCodeUnits { get; set; }

	[JsonProperty(PropertyName = "last_update_datetime", Required = Required.Always)]
	public DateTime LastUpdateDatetime { get; set; }

	[JsonProperty(PropertyName = "code_units_progress", Required = Required.Always)]
	public Dictionary<string, RawCodeUnitProgress> CodeUnitsProgress { get; set; } = new Dictionary<string, RawCodeUnitProgress>();
}
