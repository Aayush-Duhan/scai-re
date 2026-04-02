using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Databases.Abstractions.Operations;
using Snowflake.SnowConvert.Databases.Factory;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Checkers;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;
using Snowflake.SnowConvert.Results;
using Snowflake.SnowConvertDesktop.Common.Utils;
using Tomlyn.Model;

namespace Snowflake.SnowConvert.Jobs.Services.Credentials;

public class TomlCredentialsManager : ITomlCredentialsManager, ICredentialsManager
{
	private readonly IDatabaseOperationsFactory _dbOperationsFactory;

	private readonly IAiVerificationAvailabilityChecker _aiVerificationAvailabilityChecker;

	private readonly SnowflakeConnectionsProvider _snowflakeSource;

	private readonly SourceConnectionsProvider _sourceProvider;

	private readonly InMemoryCredentialsManager _inMemoryManager;

	private readonly ILogger<TomlCredentialsManager> _logger;

	public TomlCredentialsManager(IDatabaseOperationsFactory dbOperationsFactory, IAiVerificationAvailabilityChecker aiVerificationAvailabilityChecker, SnowflakeConnectionsProvider snowflakeSource, ILogger<TomlCredentialsManager> logger, SourceConnectionsProvider sourceCredentialsProvider, InMemoryCredentialsManager inMemoryManager)
	{
		_dbOperationsFactory = dbOperationsFactory;
		_aiVerificationAvailabilityChecker = aiVerificationAvailabilityChecker;
		_snowflakeSource = snowflakeSource;
		_sourceProvider = sourceCredentialsProvider;
		_inMemoryManager = inMemoryManager;
		_logger = logger;
	}

	public async Task<MaybeError<string>> CreateOrEditCredentials(DbCredentialsToSave credentials, string? existingId = null)
	{
		if (!string.IsNullOrEmpty(existingId) && existingId != credentials.Id)
		{
			await HandleRenameAsync(existingId, credentials);
		}
		return await SaveCredentialsAsync(credentials);
	}

	public virtual string? GetConfigPathForDbType(DbType dbType)
	{
		if (dbType != DbType.Snowflake)
		{
			return _sourceProvider.GetFilePath(dbType);
		}
		return _snowflakeSource.GetCredentialsFilePath();
	}

	public Task<MaybeError<string>> SaveCredentialsAsync(DbCredentialsToSave credentials)
	{
		if (string.IsNullOrEmpty(credentials.Id))
		{
			return Task.FromResult(MaybeError<string>.Failure("Invalid credentials or ID"));
		}
		if (credentials.Credentials.DbType != DbType.Snowflake)
		{
			return SaveNonSnowflakeCredentialsAsync(credentials);
		}
		return SaveSnowflakeCredentialsAsync(credentials);
	}

	public async Task<DbCredentials?> LoadCredentialsAsync(QualifiedCredentialsId qualifiedId)
	{
		if (string.IsNullOrEmpty(qualifiedId.Id))
		{
			return null;
		}
		return (qualifiedId.DbType != DbType.Snowflake) ? (await LoadNonSnowflakeCredentialsAsync(qualifiedId)) : (await LoadSnowflakeCredentialsAsync(qualifiedId));
	}

	public Task<DbCredentials?> GetDefaultCredentials(DbType dbType)
	{
		if (dbType != DbType.Snowflake)
		{
			return GetDefaultSourceCredentialsAsync(dbType);
		}
		return GetDefaultSnowflakeCredentialsAsync();
	}

	public async Task<string?> LoadConnectionStringAsync(QualifiedCredentialsId qualifiedId)
	{
		DbCredentials dbCredentials = await LoadCredentialsAsync(qualifiedId);
		if (dbCredentials == null)
		{
			return null;
		}
		return await dbCredentials.ToConnectionString();
	}

	public async Task<Dictionary<string, DbCredentials>> ListCredentialsAsync(DbType dbType)
	{
		return (dbType != DbType.Snowflake) ? (await ListNonSnowflakeCredentialsAsync(dbType)) : (await ListSnowflakeCredentialsAsync());
	}

	public async Task<MaybeError<string>> TestCredentialsByIdAsync(QualifiedCredentialsId qualifiedId)
	{
		DbCredentials dbCredentials = await LoadCredentialsAsync(qualifiedId);
		if (dbCredentials == null)
		{
			return MaybeError<string>.Failure("Credentials not found");
		}
		return await TestCredentialsAsync(dbCredentials);
	}

	public async Task<MaybeError<string>> TestCredentialsAsync(DbCredentials credentials)
	{
		CancellationToken token = CancellationToken.None;
		try
		{
			IDatabaseOperations databaseOperations;
			if (credentials.DbType == DbType.Snowflake)
			{
				IDatabaseOperationsFactory dbOperationsFactory = _dbOperationsFactory;
				databaseOperations = dbOperationsFactory.CreateTargetOperations(await credentials.ToConnectionString(), token);
			}
			else
			{
				IDatabaseOperationsFactory dbOperationsFactory = _dbOperationsFactory;
				DbType dbType = credentials.DbType;
				databaseOperations = dbOperationsFactory.CreateSourceOperations(dbType, await credentials.ToConnectionString(), token);
			}
			return await databaseOperations.TestConnectionAsync(token);
		}
		catch (Exception ex)
		{
			return MaybeError<string>.Failure(ex.Message);
		}
	}

	public Task<MaybeError<string>> CheckAIVerificationAvailabilityAsync(DbCredentials credentials)
	{
		return _aiVerificationAvailabilityChecker.CheckAiVerificationAvailabilityAsync(credentials);
	}

	private Task<MaybeError<string>> SaveSnowflakeCredentialsAsync(DbCredentialsToSave credentials)
	{
		TomlTable connectionData = credentials.Credentials.ToToml();
		Result result = _snowflakeSource.SaveConnection(credentials.Id, connectionData);
		if (!result.Ok)
		{
			return Task.FromResult(MaybeError<string>.Failure(result.Error.Message));
		}
		_inMemoryManager.CreateOrEditCredentials(credentials);
		return Task.FromResult(MaybeError<string>.NoError());
	}

	public DbCredentials? FromToml(TomlTable table, DbType dbType)
	{
		try
		{
			return dbType switch
			{
				DbType.Snowflake => BaseSnowflakeCredentials.FromToml(table), 
				DbType.SqlServer => BaseSqlServerCredentials.FromToml(table), 
				DbType.Redshift => BaseRedshiftCredentials.FromToml(table), 
				_ => throw new NotSupportedException($"Unsupported DbType: {dbType}"), 
			};
		}
		catch (Exception ex)
		{
			_logger.LogError("Failed to create credentials from TOML: {Error}", ex.Message);
			return null;
		}
	}

	private Task<DbCredentials?> LoadSnowflakeCredentialsAsync(QualifiedCredentialsId qualifiedId)
	{
		Result<DbCredentials> connectionById = _snowflakeSource.GetConnectionById(qualifiedId.Id);
		if (!connectionById.Ok || connectionById.Data == null)
		{
			return Task.FromResult<DbCredentials>(null);
		}
		return Task.FromResult(connectionById.Data);
	}

	private Task<Dictionary<string, DbCredentials>> ListSnowflakeCredentialsAsync()
	{
		Result<TomlTable> result = _snowflakeSource.ReadConnections();
		if (!result.Ok)
		{
			return Task.FromResult(new Dictionary<string, DbCredentials>());
		}
		Dictionary<string, DbCredentials> dictionary = new Dictionary<string, DbCredentials>();
		foreach (KeyValuePair<string, object> datum in result.Data)
		{
			if (datum.Value is TomlTable table)
			{
				DbCredentials dbCredentials = FromToml(table, DbType.Snowflake);
				if (dbCredentials != null)
				{
					dbCredentials.Id = datum.Key;
					dictionary[datum.Key] = dbCredentials;
				}
			}
		}
		return Task.FromResult(dictionary);
	}

	private Task HandleRenameAsync(string existingId, DbCredentialsToSave credentials)
	{
		Result result = ((credentials.Credentials.DbType == DbType.Snowflake) ? _snowflakeSource.RenameConnection(existingId, credentials) : _sourceProvider.RenameConnection(credentials.Credentials.DbType, existingId, credentials));
		if (!result.Ok)
		{
			_logger.LogWarning("Failed to rename credential {ExistingId} for {DbType}: {Error}", existingId, credentials.Credentials.DbType, result.Error?.Message);
		}
		return Task.CompletedTask;
	}

	private Task<MaybeError<string>> SaveNonSnowflakeCredentialsAsync(DbCredentialsToSave credentials)
	{
		try
		{
			TomlTable connectionData = credentials.Credentials.ToToml();
			Result result = _sourceProvider.SaveConnection(credentials.Credentials.DbType, credentials.Id, connectionData);
			if (!result.Ok)
			{
				return Task.FromResult(MaybeError<string>.Failure(result.Error.Message));
			}
			_inMemoryManager.CreateOrEditCredentials(credentials);
			return Task.FromResult(MaybeError<string>.NoError());
		}
		catch (Exception ex)
		{
			return Task.FromResult(MaybeError<string>.Failure("Error saving credentials: " + ex.Message));
		}
	}

	private async Task<DbCredentials?> LoadNonSnowflakeCredentialsAsync(QualifiedCredentialsId qualifiedId)
	{
		try
		{
			Result<TomlTable> result = _sourceProvider.ReadConnections(qualifiedId.DbType);
			if (!result.Ok)
			{
				return null;
			}
			if (!result.Data.TryGetValue(qualifiedId.Id, out object value) || !(value is TomlTable table))
			{
				return null;
			}
			DbCredentials dbCredentials = FromToml(table, qualifiedId.DbType);
			if (dbCredentials == null)
			{
				return null;
			}
			dbCredentials.Id = qualifiedId.Id;
			return dbCredentials;
		}
		catch (Exception ex)
		{
			_logger.LogError("Error loading credentials for {DbType} with ID {Id}: {Error}", qualifiedId.DbType, qualifiedId.Id, ex.Message);
			return null;
		}
	}

	private Task<Dictionary<string, DbCredentials>> ListNonSnowflakeCredentialsAsync(DbType dbType)
	{
		try
		{
			Result<TomlTable> result = _sourceProvider.ReadConnections(dbType);
			if (!result.Ok)
			{
				return Task.FromResult(new Dictionary<string, DbCredentials>());
			}
			Dictionary<string, DbCredentials> dictionary = new Dictionary<string, DbCredentials>();
			foreach (KeyValuePair<string, object> datum in result.Data)
			{
				if (datum.Value is TomlTable table)
				{
					DbCredentials dbCredentials = FromToml(table, dbType);
					if (dbCredentials != null)
					{
						dbCredentials.Id = datum.Key;
						dictionary[datum.Key] = dbCredentials;
					}
				}
			}
			return Task.FromResult(dictionary);
		}
		catch (Exception ex)
		{
			_logger.LogError("Error listing credentials for {DbType}: {Error}", dbType, ex.Message);
			return Task.FromResult(new Dictionary<string, DbCredentials>());
		}
	}

	public virtual async Task<Result> SetDefaultCredentials(DbType dbType, string connectionId)
	{
		if (string.IsNullOrEmpty(connectionId))
		{
			return Result.Failure("CNX0001");
		}
		if (await LoadCredentialsAsync(new QualifiedCredentialsId
		{
			Id = connectionId,
			DbType = dbType
		}) == null)
		{
			return Result.Failure((dbType == DbType.Snowflake) ? "CNX0011" : "CNX0013", ("connectionId", connectionId), ("dbType", dbType));
		}
		if (dbType == DbType.Snowflake)
		{
			Result result = _snowflakeSource.SetDefaultConnectionName(connectionId);
			return result.Ok ? Result.Success() : Result.Failure("CNX0017", ("connectionId", connectionId), ("dbType", dbType), ("error", result.Error));
		}
		Result result2 = _sourceProvider.SetDefaultConnectionName(dbType, connectionId);
		return result2.Ok ? Result.Success() : Result.Failure("CNX0017", ("connectionId", connectionId), ("dbType", dbType), ("error", result2.Error));
	}

	private Task<DbCredentials?> GetDefaultSnowflakeCredentialsAsync()
	{
		Result<DbCredentials> defaultConnection = _snowflakeSource.GetDefaultConnection();
		if (!defaultConnection.Ok || defaultConnection.Data == null)
		{
			return Task.FromResult<DbCredentials>(null);
		}
		return Task.FromResult(defaultConnection.Data);
	}

	private Task<DbCredentials?> GetDefaultSourceCredentialsAsync(DbType dbType)
	{
		Result<string> defaultConnectionName = _sourceProvider.GetDefaultConnectionName(dbType);
		if (!defaultConnectionName.Ok)
		{
			return Task.FromResult<DbCredentials>(null);
		}
		string data = defaultConnectionName.Data;
		Result<TomlTable> result = _sourceProvider.ReadConnections(dbType);
		if (!result.Ok)
		{
			return Task.FromResult<DbCredentials>(null);
		}
		TomlTable tomlTable = result.Data ?? new TomlTable();
		if (string.IsNullOrEmpty(data))
		{
			return Task.FromResult<DbCredentials>(null);
		}
		if (!tomlTable.TryGetValue(data, out object value) || !(value is TomlTable table))
		{
			return Task.FromResult<DbCredentials>(null);
		}
		DbCredentials dbCredentials = FromToml(table, dbType);
		if (dbCredentials == null)
		{
			return Task.FromResult<DbCredentials>(null);
		}
		dbCredentials.Id = data;
		return Task.FromResult(dbCredentials);
	}
}
