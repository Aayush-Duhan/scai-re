using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.AiVerification.Models.SnowApiResponse;
using Snowflake.AiVerification.Models.SnowApiResponse.LoginResponse;
using Snowflake.AiVerification.Wrappers.HttpClient;
using Snowflake.DataMigrator.Core.Connectors.ConnectionStringBuilders;

namespace Snowflake.AiVerification;

public sealed class SessionManager
{
	private readonly ILogger? logger;

	private static SessionManager? _instance;

	private readonly Dictionary<string, SnowflakeSessionInfo> userSessionHash = new Dictionary<string, SnowflakeSessionInfo>();

	private SessionManager(ILogger? logger)
	{
		this.logger = logger;
	}

	public static SessionManager GetInstance(ILogger? logger)
	{
		if (_instance == null)
		{
			_instance = new SessionManager(logger);
		}
		return _instance;
	}

	public async Task<SnowflakeSessionInfo> GetSessionInfo(SnowflakeConnectionStringBuilder connectionStringBuilder)
	{
		string key = GetConnectionKey(connectionStringBuilder);
		if (userSessionHash.TryGetValue(key, out SnowflakeSessionInfo value))
		{
			if (value.Expiration > DateTime.UtcNow)
			{
				return value;
			}
			userSessionHash.Remove(key);
		}
		await TryLogin(connectionStringBuilder, key);
		return userSessionHash[key];
	}

	private async Task TryLogin(SnowflakeConnectionStringBuilder connectionStringBuilder, string key)
	{
		string baseUrl = AiVerificationHttpClient.GetBaseUrl(connectionStringBuilder);
		logger?.LogInformation("Attempting to log in to Snowflake at {BaseUrl}", baseUrl);
		logger?.LogInformation("Authenticating user: {User}", connectionStringBuilder.User);
		logger?.LogInformation("Using role: {Role}", connectionStringBuilder.Role);
		logger?.LogInformation("Using account: {Account}", connectionStringBuilder.Account);
		SnowflakeApiResponse<LoginResponse> snowflakeApiResponse = await new AiVerificationHttpClient(baseUrl, null, logger).SnowflakeLogin(connectionStringBuilder);
		if (!snowflakeApiResponse.IsSuccessResponse)
		{
			throw new Exception(snowflakeApiResponse.ErrorInfo.Message);
		}
		LoginData data = snowflakeApiResponse.Data.Data;
		DateTime expiration = DateTime.UtcNow.AddSeconds(data.ValidityInSeconds);
		userSessionHash[key] = new SnowflakeSessionInfo
		{
			Id = data.SessionId,
			Token = data.Token,
			Expiration = expiration
		};
	}

	private static string GetConnectionKey(SnowflakeConnectionStringBuilder builder)
	{
		return builder.Build();
	}
}
