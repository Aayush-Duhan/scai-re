using System.IO;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure.Utils;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Infrastructure;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;
using Snowflake.SnowConvert.Results;
using Tomlyn.Model;

namespace Snowflake.SnowConvert.Jobs.Services.Credentials.TomlManagers;

public abstract class SnowflakeTomlFileManagerBase<TModel> : TomlConnectionsManagerBase<TModel> where TModel : IConnectionsTomlBaseModel, new()
{
	protected abstract string FileName { get; }

	protected SnowflakeTomlFileManagerBase(IHomeDirectoryProvider homeDirectoryProvider, TomlReaderService reader, TomlWriterService writer, ILogger logger)
		: base(homeDirectoryProvider, reader, writer, logger)
	{
	}

	public bool Exists()
	{
		string filePath = GetFilePath(DbType.Snowflake);
		if (filePath != null)
		{
			return Reader.Exists(filePath);
		}
		return false;
	}

	public override string? GetFilePath(DbType dbType = DbType.Snowflake)
	{
		string snowflakeConfigDirectory = EnvironmentUtils.GetSnowflakeConfigDirectory(HomeDirectoryProvider.ResolveHomeDirectory());
		if (snowflakeConfigDirectory == null)
		{
			return null;
		}
		return Path.Combine(snowflakeConfigDirectory, FileName);
	}

	public Result<TomlTable> ReadConnections()
	{
		return ReadConnections(DbType.Snowflake);
	}

	public Result SaveConnection(string connectionId, TomlTable connectionData)
	{
		return SaveConnection(DbType.Snowflake, connectionId, connectionData);
	}

	public Result RenameConnection(string existingConnectionId, DbCredentialsToSave newCredentials)
	{
		return RenameConnection(DbType.Snowflake, existingConnectionId, newCredentials);
	}
}
