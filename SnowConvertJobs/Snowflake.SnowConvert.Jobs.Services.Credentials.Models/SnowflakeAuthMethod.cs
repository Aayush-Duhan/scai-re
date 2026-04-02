using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Snowflake.SnowConvert.Jobs.Services.Credentials.Models;

[JsonConverter(typeof(StringEnumConverter))]
public enum SnowflakeAuthMethod
{
	[EnumMember(Value = "username_password_mfa")]
	Standard,
	[EnumMember(Value = "snowflake")]
	Snowflake,
	[EnumMember(Value = "programmatic_access_token")]
	ProgrammaticAccessToken,
	[EnumMember(Value = "snowflake_jwt")]
	KeyPair,
	[EnumMember(Value = "externalbrowser")]
	SingleSignOn
}
