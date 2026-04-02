using System;
using System.Threading;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Infrastructure;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;
using Snowflake.SnowConvert.Results;
using Tomlyn.Model;

namespace Snowflake.SnowConvert.Jobs.Services.Credentials.TomlManagers;

public abstract class TomlConnectionsManagerBase<TModel> where TModel : IConnectionsTomlBaseModel, new()
{
	protected readonly IHomeDirectoryProvider HomeDirectoryProvider;

	protected readonly TomlReaderService Reader;

	protected readonly TomlWriterService Writer;

	protected readonly ILogger Logger;

	protected static readonly Lock FileLock = new Lock();

	protected TomlConnectionsManagerBase(IHomeDirectoryProvider homeDirectoryProvider, TomlReaderService reader, TomlWriterService writer, ILogger logger)
	{
		HomeDirectoryProvider = homeDirectoryProvider;
		Reader = reader;
		Writer = writer;
		Logger = logger;
	}

	public abstract string? GetFilePath(DbType dbType);

	public Result<TomlTable> ReadConnections(DbType dbType)
	{
		string filePath = GetFilePath(dbType);
		using (FileLock.EnterScope())
		{
			if (filePath == null || !Reader.Exists(filePath))
			{
				return Result<TomlTable>.Success(new TomlTable());
			}
			Result<TModel> result = Reader.Read<TModel>(filePath);
			if (!result.Ok)
			{
				return Result<TomlTable>.Failure(result.Error);
			}
			TModel data = result.Data;
			return Result<TomlTable>.Success(((data != null) ? data.Connections : null) ?? new TomlTable());
		}
	}

	public Result SaveConnection(DbType dbType, string connectionId, TomlTable connectionData)
	{
		string filePath = GetFilePath(dbType);
		using (FileLock.EnterScope())
		{
			if (filePath == null)
			{
				return Result.Failure("TML0004");
			}
			TModel val = new TModel();
			if (Reader.Exists(filePath))
			{
				Result<TModel> result = Reader.Read<TModel>(filePath);
				if (!result.Ok || result.Data == null)
				{
					return Result.Failure(result.Error);
				}
				val = result.Data;
			}
			val.Connections[connectionId] = connectionData;
			return Writer.Write(val, filePath);
		}
	}

	public Result RenameConnection(DbType dbType, string existingConnectionId, DbCredentialsToSave newCredentials)
	{
		string filePath = GetFilePath(dbType);
		using (FileLock.EnterScope())
		{
			if (filePath == null)
			{
				return Result.Failure("TML0004");
			}
			if (!Reader.Exists(filePath))
			{
				return Result.Failure("CNX0011", ("connectionId", existingConnectionId));
			}
			Result<TModel> result = Reader.Read<TModel>(filePath);
			if (!result.Ok)
			{
				return Result.Failure(result.Error);
			}
			if (!result.Data.Connections.ContainsKey(existingConnectionId))
			{
				return Result.Failure("CNX0011", ("connectionId", existingConnectionId));
			}
			if (result.Data.Connections.ContainsKey(newCredentials.Id))
			{
				return Result.Failure("CNX0015", ("connectionId", newCredentials.Credentials.Id));
			}
			try
			{
				result.Data.Connections.Remove(existingConnectionId);
				return Writer.Write(result.Data, filePath);
			}
			catch (Exception exception)
			{
				Logger.LogError(exception, "Error renaming connection {ExistingConnectionId} to {NewConnectionId}", existingConnectionId, newCredentials.Credentials.Id);
				return Result.Failure("CNX0016", ("existingConnectionId", existingConnectionId), ("newConnectionId", newCredentials.Credentials.Id));
			}
		}
	}
}
