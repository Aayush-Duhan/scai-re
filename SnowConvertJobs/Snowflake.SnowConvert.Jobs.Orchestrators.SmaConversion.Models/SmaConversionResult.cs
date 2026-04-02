using Newtonsoft.Json;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.SmaConversion.Models;

public class SmaConversionResult : JobExecutionResultBase
{
	[JsonProperty(PropertyName = "filesProcessed")]
	public int FilesProcessed { get; set; }

	[JsonProperty(PropertyName = "outputPath")]
	public required string OutputPath { get; set; }

	[JsonProperty(PropertyName = "errorMessage")]
	public string? ErrorMessage { get; set; }
}
