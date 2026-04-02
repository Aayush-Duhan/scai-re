using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Cli.Commands;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Jobs.Services.Credentials;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;
using Snowflake.SnowConvert.Jobs.Services.Project.Models;
using Snowflake.SnowConvert.Results;
using Snowflake.SnowConvertDesktop.Common.Utils;

namespace Snowflake.SnowConvert.Cli.Services.Connection;

public class ConnectionResolver : IConnectionResolver
{
	private readonly ITomlCredentialsManager credentialsManager;

	private readonly SnowflakeConnectionsProvider snowflakeConnectionsProvider;

	private readonly ILogger<ConnectionResolver> logger;

	public ConnectionResolver(ITomlCredentialsManager credentialsManager, SnowflakeConnectionsProvider snowflakeConnectionsProvider, ILogger<ConnectionResolver> logger)
	{
		this.credentialsManager = credentialsManager;
		this.snowflakeConnectionsProvider = snowflakeConnectionsProvider;
		this.logger = logger;
	}

	public async Task<Result<string>> ResolveConnectionIdAsync(string? connectionName, DbType dbType)
	{
		Result<DbCredentials> result = await LoadCredentialsAsync(connectionName, dbType);
		if (!result.Ok)
		{
			return Result<string>.Failure(result.Error);
		}
		return Result<string>.Success(result.Data.Id);
	}

	private async Task<Result<DbCredentials>> LoadCredentialsAsync(string? connectionName, DbType dbType)
	{
		bool isSnowflake = dbType == DbType.Snowflake;
		string nameNotFoundError = (isSnowflake ? "CNX0010" : "CNX0012");
		string idNotFoundError = (isSnowflake ? "CNX0011" : "CNX0013");
		if (!string.IsNullOrEmpty(connectionName))
		{
			DbCredentials dbCredentials = await credentialsManager.LoadCredentialsAsync(new QualifiedCredentialsId
			{
				DbType = dbType,
				Id = connectionName
			});
			if (dbCredentials == null || dbCredentials.Id == null)
			{
				return Result<DbCredentials>.Failure((dbCredentials == null) ? nameNotFoundError : idNotFoundError, ("connectionName", connectionName), ("DatabaseType", dbType));
			}
			logger.LogDebug("Using {DbType} connection: {Name}", dbType, connectionName);
			return Result<DbCredentials>.Success(dbCredentials);
		}
		DbCredentials dbCredentials2 = await credentialsManager.GetDefaultCredentials(dbType);
		if (dbCredentials2 == null || dbCredentials2.Id == null)
		{
			if (isSnowflake && snowflakeConnectionsProvider.AnyConnectionFileExists())
			{
				return Result<DbCredentials>.Failure("SFA0003");
			}
			return Result<DbCredentials>.Failure((dbCredentials2 == null) ? nameNotFoundError : idNotFoundError, ("connectionName", "default"), ("DatabaseType", dbType));
		}
		logger.LogDebug("Using default {DbType} connection", dbType);
		return Result<DbCredentials>.Success(dbCredentials2);
	}

	public Task<Result<string>> ResolveSnowflakeConnectionAsync(string? connectionName)
	{
		return ResolveConnectionIdAsync(connectionName, DbType.Snowflake);
	}

	public async Task<Result<(string CredentialsId, DbType DbType)>> ResolveSourceConnectionAsync(string? connectionName, SourceDialect? sourceDialect)
	{
		DbType? dbType = sourceDialect?.ToDbType();
		if (!dbType.HasValue)
		{
			return Result<(string, DbType)>.Failure("PRJ0009");
		}
		Result<string> result = await ResolveConnectionIdAsync(connectionName, dbType.Value);
		if (!result.Ok)
		{
			return Result<(string, DbType)>.Failure(result.Error);
		}
		return Result<(string, DbType)>.Success((result.Data, dbType.Value));
	}

	public async Task<Result> TestConnectionAsync(string credentialsId, DbType dbType)
	{
		QualifiedCredentialsId qualifiedId = new QualifiedCredentialsId
		{
			DbType = dbType,
			Id = credentialsId
		};
		MaybeError<string> maybeError = await credentialsManager.TestCredentialsByIdAsync(qualifiedId);
		if (!maybeError.Ok)
		{
			return Result.Failure("CNX0021", ("Error Message", maybeError.Error ?? "Connection test failed"), ("DatabaseType", dbType));
		}
		logger.LogDebug("Connection test passed for {DbType} connection: {Id}", dbType, credentialsId);
		return Result.Success();
	}

	public async Task<Result<string>> ResolveAndTestConnectionAsync(string? connectionName, DbType dbType)
	{
		Result<string> connectionResult = await ResolveConnectionIdAsync(connectionName, dbType);
		if (!connectionResult.Ok)
		{
			return connectionResult;
		}
		Result result = await TestConnectionAsync(connectionResult.Data, dbType);
		if (!result.Ok)
		{
			return Result<string>.Failure(result.Error);
		}
		return connectionResult;
	}

	public async Task<Result<SnowflakeConnectionInfo>> ResolveAndTestSnowflakeConnectionAsync(string? connectionName)
	{
		Result<DbCredentials> result = await LoadCredentialsAsync(connectionName, DbType.Snowflake);
		if (!result.Ok)
		{
			return Result<SnowflakeConnectionInfo>.Failure(result.Error);
		}
		DbCredentials credentials = result.Data;
		Result result2 = await TestConnectionAsync(credentials.Id, DbType.Snowflake);
		if (!result2.Ok)
		{
			return Result<SnowflakeConnectionInfo>.Failure(result2.Error);
		}
		string text;
		string text2;
		if (!(credentials is BaseSnowflakeCredentials baseSnowflakeCredentials))
		{
			text = null;
			text2 = null;
		}
		else
		{
			string account = baseSnowflakeCredentials.Account;
			string username = baseSnowflakeCredentials.Username;
			text2 = username;
			text = account;
		}
		logger.LogDebug("Resolved Snowflake connection: {Id}, account: {AccountId}, user: {Username}", credentials.Id, text ?? "unknown", text2 ?? "unknown");
		return Result<SnowflakeConnectionInfo>.Success(new SnowflakeConnectionInfo(credentials.Id, text, text2));
	}

	public async Task<Result<SnowflakeConnectionInfo>> ResolveAndTestSnowflakeConnectionAsync<TSettings>(TSettings settings, ProjectMetadata? projectMetadata)
	{
		_ = string.Empty;
		string text;
		if (settings is ISnowflakeConnectionSettings snowflakeConnectionSettings && !string.IsNullOrEmpty(snowflakeConnectionSettings.Connection))
		{
			text = snowflakeConnectionSettings.Connection;
		}
		else if (!string.IsNullOrEmpty(projectMetadata?.SnowflakeConnection))
		{
			text = projectMetadata.SnowflakeConnection;
		}
		else
		{
			Result<DbCredentials> defaultConnection = snowflakeConnectionsProvider.GetDefaultConnection();
			if (!defaultConnection.Ok)
			{
				return Result<SnowflakeConnectionInfo>.Failure(defaultConnection.Error);
			}
			text = defaultConnection.Data?.Id;
		}
		if (string.IsNullOrEmpty(text))
		{
			return Result<SnowflakeConnectionInfo>.Failure("CNX0010");
		}
		return await ResolveAndTestSnowflakeConnectionAsync(text);
	}
}
