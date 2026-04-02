using System;
using Newtonsoft.Json;
using Snowflake.Chatbot.enums;

namespace Snowflake.Chatbot.models;

[Serializable]
public class ChatbotQuestion
{
	[JsonProperty(Required = Required.Always, PropertyName = "question")]
	public required string Question { get; set; }

	[JsonProperty(Required = Required.Always, PropertyName = "executionId")]
	public required string ExecutionId { get; set; }

	[JsonProperty(Required = Required.Always, PropertyName = "model")]
	public required ChatbotModel Model { get; set; }

	[JsonProperty(Required = Required.Always, PropertyName = "connectionId")]
	public required Guid ConnectionId { get; set; }
}
