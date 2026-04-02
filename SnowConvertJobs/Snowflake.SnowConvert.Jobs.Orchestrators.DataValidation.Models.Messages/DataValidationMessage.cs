using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.DataValidation.Models.Messages;

public class DataValidationMessage
{
	[JsonProperty(PropertyName = "channelName")]
	public string ChannelName { get; set; }

	[JsonProperty(PropertyName = "code")]
	public string Code { get; set; }
}
