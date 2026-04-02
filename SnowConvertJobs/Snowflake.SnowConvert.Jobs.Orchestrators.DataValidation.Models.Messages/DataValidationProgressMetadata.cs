using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.DataValidation.Models.Messages;

public class DataValidationProgressMetadata
{
	public string Table { get; set; }

	public string[] Columns { get; set; }

	[JsonProperty(PropertyName = "run_id")]
	public string RunId { get; set; }

	[JsonProperty(PropertyName = "run_start_time")]
	public string RunStartTime { get; set; }

	public string? ErrorMessage { get; set; }
}
