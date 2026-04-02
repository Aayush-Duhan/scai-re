using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.AiVerification.Models.Status.Raw;

[Serializable]
[ExcludeFromCodeCoverage]
public class RawPythonEnum
{
	[JsonProperty(PropertyName = "_name_", Required = Required.Always)]
	public required string Value { get; set; }
}
