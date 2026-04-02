using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Databases.Abstractions.Operations;
using Snowflake.SnowConvert.Databases.Factory;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Checkers;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;
using Snowflake.SnowConvertDesktop.Common.Utils;

namespace Snowflake.SnowConvert.Jobs.Services.Credentials;

public class InMemoryCredentialsManager(IDatabaseOperationsFactory dbOperationsFactory, IAiVerificationAvailabilityChecker aiVerificationAvailabilityChecker) : ICredentialsManager
{
	private readonly ConcurrentDictionary<DbType, ConcurrentDictionary<string, DbCredentials>> credentialsMaps = new ConcurrentDictionary<DbType, ConcurrentDictionary<string, DbCredentials>>
	{
		[DbType.Snowflake] = new ConcurrentDictionary<string, DbCredentials>(),
		[DbType.SqlServer] = new ConcurrentDictionary<string, DbCredentials>(),
		[DbType.Redshift] = new ConcurrentDictionary<string, DbCredentials>()
	};

	public string? GetConfigPathForDbType(DbType dbType)
	{
		throw new NotImplementedException();
	}

	public Task<MaybeError<string>> CreateOrEditCredentials(DbCredentialsToSave credentials, string? existingId = null)
	{
		if (string.IsNullOrEmpty(credentials.Id))
		{
			return Task.FromResult(MaybeError<string>.Failure("Invalid credentials or ID"));
		}
		DbType dbType = credentials.Credentials.DbType;
		credentialsMaps[dbType][credentials.Id] = credentials.Credentials;
		if (existingId != null && existingId != credentials.Id)
		{
			credentialsMaps[dbType].TryRemove(existingId, out DbCredentials _);
		}
		return Task.FromResult(MaybeError<string>.NoError());
	}

	public Task<DbCredentials?> LoadCredentialsAsync(QualifiedCredentialsId qualifiedId)
	{
		if (string.IsNullOrEmpty(qualifiedId.Id))
		{
			return Task.FromResult<DbCredentials>(null);
		}
		credentialsMaps[qualifiedId.DbType].TryGetValue(qualifiedId.Id, out DbCredentials value);
		return Task.FromResult(value);
	}

	public async Task<string?> LoadConnectionStringAsync(QualifiedCredentialsId qualifiedId)
	{
		if (string.IsNullOrEmpty(qualifiedId.Id))
		{
			return null;
		}
		credentialsMaps[qualifiedId.DbType].TryGetValue(qualifiedId.Id, out DbCredentials value);
		if (value == null)
		{
			return null;
		}
		return await value.ToConnectionString();
	}

	public Task<Dictionary<string, DbCredentials>> ListCredentialsAsync(DbType dbType)
	{
		Dictionary<string, DbCredentials> dictionary = new Dictionary<string, DbCredentials>();
		foreach (KeyValuePair<string, DbCredentials> item in credentialsMaps[dbType])
		{
			dictionary[item.Key] = item.Value;
		}
		return Task.FromResult(dictionary);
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
				IDatabaseOperationsFactory databaseOperationsFactory = dbOperationsFactory;
				databaseOperations = databaseOperationsFactory.CreateTargetOperations(await credentials.ToConnectionString(), token);
			}
			else
			{
				IDatabaseOperationsFactory databaseOperationsFactory = dbOperationsFactory;
				DbType dbType = credentials.DbType;
				databaseOperations = databaseOperationsFactory.CreateSourceOperations(dbType, await credentials.ToConnectionString(), token);
			}
			return await databaseOperations.TestConnectionAsync(token);
		}
		catch (Exception ex)
		{
			return MaybeError<string>.Failure(ex.Message);
		}
	}

	public async Task<MaybeError<string>> CheckAIVerificationAvailabilityAsync(DbCredentials credentials)
	{
		return await aiVerificationAvailabilityChecker.CheckAiVerificationAvailabilityAsync(credentials);
	}
}
