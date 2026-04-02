using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Snowflake.Chatbot.enums;

[JsonConverter(typeof(StringEnumConverter))]
public enum ChatbotModel
{
	[EnumMember(Value = "claude-4-opus")]
	Claude4Opus,
	[EnumMember(Value = "claude-4-sonnet")]
	Claude4Sonnet,
	[EnumMember(Value = "claude-3-7-sonnet")]
	Claude37Sonnet,
	[EnumMember(Value = "claude-3-5-sonnet")]
	Claude35Sonnet,
	[EnumMember(Value = "deepseek-r1")]
	DeepseekR1,
	[EnumMember(Value = "gemma-7b")]
	Gemma7b,
	[EnumMember(Value = "jamba-1.5-mini")]
	Jamba15Mini,
	[EnumMember(Value = "jamba-1.5-large")]
	Jamba15Large,
	[EnumMember(Value = "jamba-instruct")]
	JambaInstruct,
	[EnumMember(Value = "llama2-70b-chat")]
	Llama270bChat,
	[EnumMember(Value = "llama3-8b")]
	Llama38b,
	[EnumMember(Value = "llama3-70b")]
	Llama370b,
	[EnumMember(Value = "llama3.1-8b")]
	Llama31_8b,
	[EnumMember(Value = "llama3.1-70b")]
	Llama31_70b,
	[EnumMember(Value = "llama3.1-405b")]
	Llama31_405b,
	[EnumMember(Value = "llama3.2-1b")]
	Llama32_1b,
	[EnumMember(Value = "llama3.2-3b")]
	Llama32_3b,
	[EnumMember(Value = "llama3.3-70b")]
	Llama33_70b,
	[EnumMember(Value = "llama4-maverick")]
	Llama4Maverick,
	[EnumMember(Value = "llama4-scout")]
	Llama4Scout,
	[EnumMember(Value = "mistral-large")]
	MistralLarge,
	[EnumMember(Value = "mistral-large2")]
	MistralLarge2,
	[EnumMember(Value = "mistral-7b")]
	Mistral7b,
	[EnumMember(Value = "mixtral-8x7b")]
	Mixtral8x7b,
	[EnumMember(Value = "openai-gpt-4.1")]
	OpenAIGpt41,
	[EnumMember(Value = "openai-o4-mini")]
	OpenAIO4Mini,
	[EnumMember(Value = "reka-core")]
	RekaCore,
	[EnumMember(Value = "reka-flash")]
	RekaFlash,
	[EnumMember(Value = "snowflake-arctic")]
	SnowflakeArctic,
	[EnumMember(Value = "snowflake-llama-3.1-405b")]
	SnowflakeLlama31_405b,
	[EnumMember(Value = "snowflake-llama-3.3-70b")]
	SnowflakeLlama33_70b
}
