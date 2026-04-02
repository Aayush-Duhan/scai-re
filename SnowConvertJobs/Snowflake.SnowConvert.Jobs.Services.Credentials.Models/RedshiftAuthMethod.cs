using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Snowflake.SnowConvert.Jobs.Services.Credentials.Models;

[JsonConverter(typeof(StringEnumConverter))]
public enum RedshiftAuthMethod
{
	[EnumMember(Value = "iam-provisioned-cluster")]
	IamProvisionedCluster,
	[EnumMember(Value = "iam-serverless")]
	IamServerless,
	[EnumMember(Value = "standard")]
	Standard
}
