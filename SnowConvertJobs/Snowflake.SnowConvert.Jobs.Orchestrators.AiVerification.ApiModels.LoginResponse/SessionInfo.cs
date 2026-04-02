using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.ApiModels.LoginResponse;

[Serializable]
[ExcludeFromCodeCoverage]
public class SessionInfo
{
	[JsonProperty(PropertyName = "databaseName")]
	public string? DatabaseName { get; set; }

	[JsonProperty(PropertyName = "schemaName")]
	public string? SchemaName { get; set; }

	[JsonProperty(PropertyName = "warehouseName")]
	public string? WarehouseName { get; set; }

	[JsonProperty(PropertyName = "roleName")]
	public string? RoleName { get; set; }
}
