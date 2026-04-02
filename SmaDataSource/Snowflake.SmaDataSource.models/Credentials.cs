using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;
using Snowflake.SmaDataSource.interfaces;

namespace Snowflake.SmaDataSource.models;

[Serializable]
[ExcludeFromCodeCoverage]
public class Credentials : ICredentials
{
	[JsonProperty(Required = Required.Always, PropertyName = "account")]
	public string? Account { get; set; }

	[JsonProperty(Required = Required.Always, PropertyName = "user")]
	public string? User { get; set; }

	[JsonProperty(PropertyName = "password")]
	public string? Password { get; set; }

	[JsonProperty(PropertyName = "role")]
	public string? Role { get; set; }

	[JsonProperty(PropertyName = "warehouse")]
	public string? Warehouse { get; set; }

	[JsonProperty(PropertyName = "database")]
	public string? Database { get; set; }

	[JsonProperty(PropertyName = "schema")]
	public string? Schema { get; set; }

	[JsonProperty(PropertyName = "authenticator")]
	public string? Authenticator { get; set; }

	[JsonProperty(Required = Required.Always, PropertyName = "authenticationType")]
	public string? AuthenticationType { get; set; }

	[JsonProperty(PropertyName = "pat")]
	public string? Pat { get; set; }

	[JsonProperty(PropertyName = "databaseType")]
	public string? DatabaseType { get; set; }
}
