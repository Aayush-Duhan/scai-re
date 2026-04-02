using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.ApiModels.LoginResponse;

[Serializable]
[ExcludeFromCodeCoverage]
public class LoginData
{
	[JsonProperty(PropertyName = "masterToken")]
	public string? MasterToken { get; set; }

	[JsonProperty(PropertyName = "additionalAuthnData", Required = Required.Always)]
	public required object AdditionalAuthnData { get; set; }

	[JsonProperty(PropertyName = "token", Required = Required.Always)]
	public required string Token { get; set; }

	[JsonProperty(PropertyName = "validityInSeconds", Required = Required.Always)]
	public int ValidityInSeconds { get; set; }

	[JsonProperty(PropertyName = "masterValidityInSeconds", Required = Required.Always)]
	public int MasterValidityInSeconds { get; set; }

	[JsonProperty(PropertyName = "displayUserName")]
	public string? DisplayUserName { get; set; }

	[JsonProperty(PropertyName = "serverVersion")]
	public string? ServerVersion { get; set; }

	[JsonProperty(PropertyName = "firstLogin", Required = Required.Always)]
	public bool FirstLogin { get; set; }

	[JsonProperty(PropertyName = "remMeToken")]
	public string? RemMeToken { get; set; }

	[JsonProperty(PropertyName = "remMeValidityInSeconds", Required = Required.Always)]
	public int RemMeValidityInSeconds { get; set; }

	[JsonProperty(PropertyName = "healthCheckInterval", Required = Required.Always)]
	public int HealthCheckInterval { get; set; }

	[JsonProperty(PropertyName = "newClientForUpgrade")]
	public object? NewClientForUpgrade { get; set; }

	[JsonProperty(PropertyName = "sessionId", Required = Required.Always)]
	public long SessionId { get; set; }

	[JsonProperty(PropertyName = "sessionInfo")]
	public SessionInfo? SessionInfo { get; set; }

	[JsonProperty(PropertyName = "idToken")]
	public string? IdToken { get; set; }

	[JsonProperty(PropertyName = "idTokenValidityInSeconds", Required = Required.Always)]
	public int IdTokenValidityInSeconds { get; set; }

	[JsonProperty(PropertyName = "responseData")]
	public object? ResponseData { get; set; }

	[JsonProperty(PropertyName = "mfaToken")]
	public string? MfaToken { get; set; }

	[JsonProperty(PropertyName = "mfaTokenValidityInSeconds", Required = Required.Always)]
	public int MfaTokenValidityInSeconds { get; set; }
}
