using System;
using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Snowflake.AiVerification.Models.SnowApiResponse;

[Serializable]
[JsonConverter(typeof(StringEnumConverter))]
public enum AgentJobMode
{
	[EnumMember(Value = "ONE_SIDED")]
	OneSided,
	[EnumMember(Value = "TWO_SIDED")]
	TwoSided
}
