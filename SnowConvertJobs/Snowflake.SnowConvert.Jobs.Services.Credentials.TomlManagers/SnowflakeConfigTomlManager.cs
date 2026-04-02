using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Infrastructure;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;
using Snowflake.SnowConvert.Results;
using Tomlyn.Model;

namespace Snowflake.SnowConvert.Jobs.Services.Credentials.TomlManagers;

public class SnowflakeConfigTomlManager : SnowflakeTomlFileManagerBase<ConfigTomlModel>
{
	protected override string FileName => "config.toml";

	public SnowflakeConfigTomlManager(IHomeDirectoryProvider homeDirectoryProvider, TomlReaderService reader, TomlWriterService writer, ILogger<SnowflakeConfigTomlManager> logger)
		: base(homeDirectoryProvider, reader, writer, (ILogger)logger)
	{
	}

	public Result<string?> GetDefaultConnectionName()
	{
		string filePath = GetFilePath(DbType.Snowflake);
		using (TomlConnectionsManagerBase<ConfigTomlModel>.FileLock.EnterScope())
		{
			if (filePath == null || !Reader.Exists(filePath))
			{
				return Result<string>.Success(null);
			}
			Result<ConfigTomlModel> result = Reader.Read<ConfigTomlModel>(filePath);
			if (!result.Ok)
			{
				return Result<string>.Failure(result.Error);
			}
			return Result<string>.Success(result.Data?.DefaultConnectionName);
		}
	}

	public Result<TomlTable?> GetDefaultConnection()
	{
		Result<string> defaultConnectionName = GetDefaultConnectionName();
		if (!defaultConnectionName.Ok)
		{
			return Result<TomlTable>.Failure(defaultConnectionName.Error);
		}
		string data = defaultConnectionName.Data;
		if (string.IsNullOrEmpty(data))
		{
			return Result<TomlTable>.Success(null);
		}
		Result<TomlTable> result = ReadConnections();
		if (!result.Ok)
		{
			return Result<TomlTable>.Failure(result.Error);
		}
		if (result.Data.TryGetValue(data, out object value) && value is TomlTable value2)
		{
			return Result<TomlTable>.Success(value2);
		}
		return Result<TomlTable>.Success(null);
	}

	public Result SetDefaultConnectionName(string connectionName)
	{
		string filePath = GetFilePath(DbType.Snowflake);
		using (TomlConnectionsManagerBase<ConfigTomlModel>.FileLock.EnterScope())
		{
			if (filePath == null)
			{
				return Result.Failure("TML0004");
			}
			ConfigTomlModel configTomlModel = new ConfigTomlModel();
			if (Reader.Exists(filePath))
			{
				Result<ConfigTomlModel> result = Reader.Read<ConfigTomlModel>(filePath);
				if (!result.Ok)
				{
					return Result.Failure(result.Error);
				}
				if (result.Data != null)
				{
					configTomlModel = result.Data;
				}
			}
			configTomlModel.DefaultConnectionName = connectionName;
			return Writer.Write(configTomlModel, filePath);
		}
	}
}
