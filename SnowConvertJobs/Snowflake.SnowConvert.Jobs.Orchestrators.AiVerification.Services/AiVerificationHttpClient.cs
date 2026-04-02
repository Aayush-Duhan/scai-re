using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Snowflake.DataMigrator.Core.Connectors.ConnectionStringBuilders;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.ApiModels;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.ApiModels.LoginResponse;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Constants;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Services.Interfaces;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Utils;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Services;

public sealed class AiVerificationHttpClient : IAiVerificationHttpClient, IAsyncDisposable
{
	private const int TimeoutInSeconds = 60;

	private readonly HttpClient internalHttpClient = new HttpClient();

	private readonly ILogger? logger;

	public static string GetBaseUrl(SnowflakeConnectionStringBuilder connectionStringBuilder)
	{
		if (string.IsNullOrEmpty(connectionStringBuilder.Host))
		{
			return EndPointConstants.BuildAccountUrl(connectionStringBuilder.Account.Replace("\"", ""));
		}
		string host = connectionStringBuilder.Host;
		if (host.StartsWith("http://") || host.StartsWith("https://"))
		{
			return host;
		}
		string text = host;
		if (!string.IsNullOrEmpty(connectionStringBuilder.Port))
		{
			text = text + ":" + connectionStringBuilder.Port;
		}
		if (!string.IsNullOrEmpty(connectionStringBuilder.Scheme))
		{
			return connectionStringBuilder.Scheme + "://" + text;
		}
		return "https://" + text;
	}

	public AiVerificationHttpClient(string? baseUrl, string? token = null, ILogger? logger = null)
	{
		ConfigureHttpClient(baseUrl, token);
		this.logger = logger;
	}

	private void ConfigureHttpClient(string? baseUrl, string? token)
	{
		if (!string.IsNullOrEmpty(token))
		{
			internalHttpClient.DefaultRequestHeaders.Add("Authorization", "Snowflake Token=\"" + token + "\"");
		}
		internalHttpClient.DefaultRequestHeaders.Add("User-Agent", "SnowConvertAi/" + AiVerificationClientUtils.AppVersion.Value);
		internalHttpClient.DefaultRequestHeaders.Add("x-snowflake-snowconvert-version", AiVerificationClientUtils.AppVersion.Value ?? "");
		internalHttpClient.DefaultRequestHeaders.Add("Accept", "application/json");
		if (!string.IsNullOrEmpty(baseUrl))
		{
			internalHttpClient.BaseAddress = new Uri(baseUrl);
		}
		internalHttpClient.Timeout = TimeSpan.FromSeconds(60L);
	}

	public async Task<SnowflakeApiResponse<LoginResponse>> SnowflakeLogin(SnowflakeConnectionStringBuilder connectionStringBuilder)
	{
		string responseMessage = string.Empty;
		try
		{
			string text = connectionStringBuilder.Account.Replace("\"", "");
			string text2 = connectionStringBuilder.User.Replace("\"", "");
			string pASSWORD = connectionStringBuilder.ProgrammaticAccessToken ?? connectionStringBuilder.Password;
			string role = connectionStringBuilder.Role;
			Uri requestUri = (string.IsNullOrWhiteSpace(role) ? new Uri("session/v1/login-request", UriKind.Relative) : new Uri(QueryHelpers.AddQueryString("session/v1/login-request", new Dictionary<string, string> { { "roleName", role } }), UriKind.Relative));
			string value = AiVerificationClientUtils.AppVersion.Value;
			var value2 = new
			{
				data = new
				{
					ACCOUNT_NAME = text,
					LOGIN_NAME = text2,
					PASSWORD = pASSWORD,
					CLIENT_APP_ID = "SnowConvert AI",
					CLIENT_APP_VERSION = value,
					CLIENT_ENVIRONMENT = new
					{
						OS_VERSION = Environment.OSVersion.Version.ToString()
					}
				}
			};
			logger?.LogInformation("Logging in to Snowflake Account: {AccountName} with User: {UserName}", text, text2);
			HttpResponseMessage response = await internalHttpClient.PostAsync(requestUri, new StringContent(JsonConvert.SerializeObject(value2), Encoding.UTF8, "application/json"));
			string value3 = await response.Content.ReadAsStringAsync();
			responseMessage = $"Request message: {response.RequestMessage}\nResponse body: {value3}";
			if (!response.IsSuccessStatusCode)
			{
				logger?.LogError("HTTP request failed with status {StatusCode} ({ReasonPhrase}). {ResponseMessage}", response.StatusCode, response.ReasonPhrase, responseMessage);
				return SnowflakeApiResponse<LoginResponse>.FromError(new SnowflakeErrorResponse
				{
					Code = "HttpError",
					Message = $"HTTP request failed with status {response.StatusCode} ({response.ReasonPhrase}). Please review the logs."
				});
			}
			LoginResponse loginResponse = JsonConvert.DeserializeObject<LoginResponse>(value3) ?? throw new Exception("Failed to deserialize login response. Please review the logs.");
			if (!loginResponse.Success || string.IsNullOrEmpty(loginResponse.Data.Token))
			{
				return SnowflakeApiResponse<LoginResponse>.FromError(new SnowflakeErrorResponse
				{
					Code = loginResponse.Code,
					Message = loginResponse.Message
				});
			}
			return SnowflakeApiResponse<LoginResponse>.CreateSuccess(loginResponse);
		}
		catch (JsonException exception)
		{
			logger?.LogError(exception, "Failed to deserialize login response. {ResponseMessage}", responseMessage);
			return SnowflakeApiResponse<LoginResponse>.FromError(new SnowflakeErrorResponse
			{
				Code = "DeserializationError",
				Message = "Snowflake login response deserialization failed. Please review the logs."
			});
		}
		catch (Exception ex)
		{
			logger?.LogError(ex, "An error occurred during Snowflake login. {ResponseMessage}", responseMessage);
			return SnowflakeApiResponse<LoginResponse>.FromError(new SnowflakeErrorResponse
			{
				Code = "LoginError",
				Message = ex.Message
			});
		}
	}

	public async Task<SnowflakeApiResponse<StatusResponse>> CreateMigrationProject(MigrationProject migrationProject)
	{
		StringContent content = new StringContent(JsonConvert.SerializeObject(migrationProject), Encoding.UTF8, "application/json");
		logger?.LogInformation("Creating migration project {MigrationProjectName} in Snowflake Account.", migrationProject.Name);
		return await SendRequestAsync<StatusResponse>(new HttpRequestMessage(HttpMethod.Post, "api/v2/migrations?createMode=ifNotExists")
		{
			Content = content
		});
	}

	public async Task<SnowflakeApiResponse<AgentJob>> CreateAgentJob(string migrationId, AgentJob agentJob)
	{
		StringContent content = new StringContent(JsonConvert.SerializeObject(agentJob, new JsonSerializerSettings
		{
			NullValueHandling = NullValueHandling.Ignore
		}), Encoding.UTF8, "application/json");
		string requestUri = EndPointConstants.BuildCreateAgentJobEndpoint(migrationId);
		logger?.LogInformation("Creating agent job for migration {MigrationId} in Snowflake Account.", migrationId);
		return await SendRequestAsync<AgentJob>(new HttpRequestMessage(HttpMethod.Post, requestUri)
		{
			Content = content
		});
	}

	public async Task<SnowflakeApiResponse<AgentJob>> GetAgentJobStatus(string migrationId, string jobId)
	{
		string requestUri = EndPointConstants.BuildFetchAgentJobEndPoint(migrationId, jobId);
		logger?.LogInformation("Getting status for agent job {JobId} in migration {MigrationId} in Snowflake Account.", jobId, migrationId);
		return await SendRequestAsync<AgentJob>(new HttpRequestMessage(HttpMethod.Get, requestUri));
	}

	public async Task<SnowflakeApiResponse<StatusResponse>> CancelAgentJob(string migrationId, string jobId)
	{
		string requestUri = EndPointConstants.BuildCancelAgentJobEndPoint(migrationId, jobId);
		logger?.LogInformation("Canceling agent job {JobId} in migration {MigrationId} in Snowflake Account.", jobId, migrationId);
		return await SendRequestAsync<StatusResponse>(new HttpRequestMessage(HttpMethod.Post, requestUri));
	}

	private async Task<SnowflakeApiResponse<T>> SendRequestAsync<T>(HttpRequestMessage request) where T : class
	{
		HttpResponseMessage response = await internalHttpClient.SendAsync(request);
		string text = await response.Content.ReadAsStringAsync();
		if (!response.IsSuccessStatusCode)
		{
			SnowflakeErrorResponse snowflakeErrorResponse = JsonConvert.DeserializeObject<SnowflakeErrorResponse>(text) ?? throw new Exception("Failed to send request: Invalid response from server. Response body: " + text);
			logger?.LogError("Error response from Snowflake API: {Code} - {RequestId} - {ErrorCode} - {Message}", snowflakeErrorResponse.Code, snowflakeErrorResponse.RequestId, snowflakeErrorResponse.ErrorCode, snowflakeErrorResponse.Message);
			return SnowflakeApiResponse<T>.FromError(snowflakeErrorResponse);
		}
		return SnowflakeApiResponse<T>.CreateSuccess(JsonConvert.DeserializeObject<T>(text) ?? throw new Exception("Failed to send request: Invalid response from server. Response body: " + text));
	}

	public ValueTask DisposeAsync()
	{
		internalHttpClient.Dispose();
		return ValueTask.CompletedTask;
	}
}
