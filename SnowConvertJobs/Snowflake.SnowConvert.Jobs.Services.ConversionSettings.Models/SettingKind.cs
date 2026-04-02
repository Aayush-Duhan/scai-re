using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Snowflake.SnowConvert.Jobs.Services.ConversionSettings.Models;

[JsonConverter(typeof(StringEnumConverter))]
public enum SettingKind
{
	[EnumMember(Value = "boolean")]
	Boolean,
	[EnumMember(Value = "choice")]
	Choice,
	[EnumMember(Value = "text")]
	Text,
	[EnumMember(Value = "list")]
	List,
	[EnumMember(Value = "int")]
	Int,
	[EnumMember(Value = "float")]
	Float,
	[EnumMember(Value = "file")]
	File
}
