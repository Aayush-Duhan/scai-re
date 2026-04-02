using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Snowflake.SnowConvert.Jobs.Services.Credentials.Models;

[JsonConverter(typeof(StringEnumConverter))]
public enum SqlServerAuthMethod
{
	[EnumMember(Value = "standard")]
	Standard,
	[EnumMember(Value = "windows")]
	Windows
}
