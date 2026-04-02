using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.DataValidation.Models.Messages;

public class DataValidationProgressMessage : DataValidationMessage
{
	[JsonProperty(PropertyName = "progressCode")]
	public const string ProgressCode = "TableDataValidationProgress";

	[JsonProperty(PropertyName = "metadata")]
	public DataValidationProgressMetadata Metadata { get; set; }
}
