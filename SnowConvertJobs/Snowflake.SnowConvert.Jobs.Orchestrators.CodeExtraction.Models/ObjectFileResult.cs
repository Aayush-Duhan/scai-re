using Newtonsoft.Json;
using Snowflake.SnowConvert.Databases.Abstractions.Models;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.CodeExtraction.Models;

public class ObjectFileResult
{
	[JsonProperty(PropertyName = "objectName", Required = Required.Always)]
	public required string ObjectName { get; set; }

	[JsonProperty(PropertyName = "objectType", Required = Required.Always)]
	public required TopLevelObjectType ObjectType { get; set; }

	[JsonProperty(PropertyName = "filePath", Required = Required.Always)]
	public required string FilePath { get; set; }

	[JsonProperty(PropertyName = "success", Required = Required.Always)]
	public bool Success { get; set; }

	[JsonProperty(PropertyName = "errorMessage", NullValueHandling = NullValueHandling.Ignore)]
	public string? ErrorMessage { get; set; }

	[JsonProperty(PropertyName = "selector", NullValueHandling = NullValueHandling.Ignore)]
	public ObjectSelector? Selector { get; set; }
}
