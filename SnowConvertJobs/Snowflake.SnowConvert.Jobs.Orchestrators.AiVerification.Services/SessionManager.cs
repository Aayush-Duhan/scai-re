using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.DataMigrator.Core.Connectors.ConnectionStringBuilders;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.ApiModels;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.ApiModels.LoginResponse;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Services;

public sealed class SessionManager
{
	private readonly ILogger? logger;

	private static SessionManager? _instance;

	private static readonly object InstanceLock = new object();

	private readonly ConcurrentDictionary<string, SnowflakeSessionInfo> userSessionHash = new ConcurrentDictionary<string, SnowflakeSessionInfo>();

	private SessionManager(ILogger? logger)
	{
		this.logger = logger;
	}

	public static SessionManager GetInstance(ILogger? logger)
	{
		if (_instance != null)
		{
			return _instance;
		}
		lock (InstanceLock)
		{
			if (_instance == null)
			{
				_instance = new SessionManager(logger);
			}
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
			userSessionHash.TryRemove(key, out SnowflakeSessionInfo _);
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
