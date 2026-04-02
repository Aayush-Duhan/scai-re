using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure.Utils;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Infrastructure;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;
using Snowflake.SnowConvert.Jobs.Services.Credentials.TomlManagers;
using Snowflake.SnowConvert.Results;
using Tomlyn.Model;

namespace Snowflake.SnowConvert.Jobs.Services.Credentials;

public class SourceConnectionsProvider(IHomeDirectoryProvider homeDirectoryProvider, TomlReaderService reader, TomlWriterService writer, ILogger<SourceConnectionsProvider> logger) : TomlConnectionsManagerBase<SourceConnectionsTomlModel>(homeDirectoryProvider, reader, writer, (ILogger)logger)
{
	private readonly IHomeDirectoryProvider _homeDirectoryProvider = homeDirectoryProvider;

	private readonly TomlReaderService _reader = reader;

	private readonly TomlWriterService _writer = writer;

	private readonly ILogger<SourceConnectionsProvider> _logger = logger;

	private const string SnowctFolder = "snowct";

	public override string? GetFilePath(DbType dbType)
	{
		string snowflakeConfigDirectory = EnvironmentUtils.GetSnowflakeConfigDirectory(homeDirectoryProvider.ResolveHomeDirectory());
		if (snowflakeConfigDirectory == null)
		{
			return null;
		}
		string path = Path.Combine(snowflakeConfigDirectory, "snowct");
		string path2 = dbType.ToString().ToLowerInvariant() + ".toml";
		return Path.Combine(path, path2);
	}

	public Result<IEnumerable<string>> ListConnectionIds(DbType dbType)
	{
		Result<TomlTable> result = ReadConnections(dbType);
		if (!result.Ok)
		{
			return Result<IEnumerable<string>>.Failure(result.Error);
		}
		return Result<IEnumerable<string>>.Success(result.Data.Keys);
	}

	public Result<string?> GetDefaultConnectionName(DbType dbType)
	{
		string filePath = GetFilePath(dbType);
		using (TomlConnectionsManagerBase<SourceConnectionsTomlModel>.FileLock.EnterScope())
		{
			if (filePath == null || !reader.Exists(filePath))
			{
				return Result<string>.Success(null);
			}
			Result<SourceConnectionsTomlModel> result = reader.Read<SourceConnectionsTomlModel>(filePath);
			if (!result.Ok)
			{
				return Result<string>.Failure(result.Error);
			}
			return Result<string>.Success(result.Data?.DefaultConnectionName);
		}
	}

	public Result SetDefaultConnectionName(DbType dbType, string connectionName)
	{
		string filePath = GetFilePath(dbType);
		using (TomlConnectionsManagerBase<SourceConnectionsTomlModel>.FileLock.EnterScope())
		{
			if (filePath == null)
			{
				return Result.Failure("TML0004");
			}
			SourceConnectionsTomlModel sourceConnectionsTomlModel = new SourceConnectionsTomlModel();
			if (reader.Exists(filePath))
			{
				Result<SourceConnectionsTomlModel> result = reader.Read<SourceConnectionsTomlModel>(filePath);
				if (!result.Ok)
				{
					return Result.Failure(result.Error);
				}
				if (result.Data != null)
				{
					sourceConnectionsTomlModel = result.Data;
				}
			}
			logger.LogDebug("Setting default_connection_name for {DbType} to {ConnectionName}", dbType, connectionName);
			sourceConnectionsTomlModel.DefaultConnectionName = connectionName;
			return writer.Write(sourceConnectionsTomlModel, filePath);
		}
	}

	private static DbCredentials? FromToml(TomlTable table, DbType dbType)
	{
		return dbType switch
		{
			DbType.SqlServer => BaseSqlServerCredentials.FromToml(table), 
			DbType.Redshift => BaseRedshiftCredentials.FromToml(table), 
			_ => throw new NotSupportedException($"Unsupported DbType for source connections: {dbType}"), 
		};
	}
}
