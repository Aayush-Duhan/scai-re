using System;
using System.IO;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;
using Snowflake.SnowConvert.Results;
using Tomlyn;
using Tomlyn.Model;

namespace Snowflake.SnowConvert.Jobs.Services.Credentials.Infrastructure;

public class TomlReaderService : ReaderServiceBase
{
	public TomlReaderService(ILogger<TomlReaderService> logger)
		: base(logger)
	{
	}

	public override Result<TModel> Read<TModel>(string fileFullPath)
	{
		try
		{
			if (!Exists(fileFullPath))
			{
				return Result<TModel>.Failure("TML0001", ("path", fileFullPath));
			}
			TomlTable root = Toml.ToModel(File.ReadAllText(fileFullPath));
			TModel val = Activator.CreateInstance<TModel>();
			if (val is ITomlModel tomlModel)
			{
				tomlModel.FromTomlTable(root);
				return Result<TModel>.Success(val);
			}
			return Result<TModel>.Success(val);
		}
		catch (Exception ex)
		{
			Logger.LogError(ex, "Failed to read TOML file: {FilePath}", fileFullPath);
			return Result<TModel>.Failure("TML0002", ("path", fileFullPath), ("error", ex.Message));
		}
	}

	public bool Exists(string filePath)
	{
		return File.Exists(filePath);
	}

	public Result<TomlTable> ReadRaw(string fileFullPath)
	{
		try
		{
			if (!Exists(fileFullPath))
			{
				return Result<TomlTable>.Failure("TML0001", ("path", fileFullPath));
			}
			return Result<TomlTable>.Success(Toml.ToModel(File.ReadAllText(fileFullPath)));
		}
		catch (Exception ex)
		{
			Logger.LogError(ex, "Failed to read TOML file: {FilePath}", fileFullPath);
			return Result<TomlTable>.Failure("TML0002", ("path", fileFullPath), ("error", ex.Message));
		}
	}
}
