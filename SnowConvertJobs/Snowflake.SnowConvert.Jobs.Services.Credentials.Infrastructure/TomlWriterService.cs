using System;
using System.IO;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common;
using Snowflake.SnowConvert.Jobs.Infrastructure.Utils;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;
using Snowflake.SnowConvert.Results;
using Tomlyn;
using Tomlyn.Model;

namespace Snowflake.SnowConvert.Jobs.Services.Credentials.Infrastructure;

public class TomlWriterService : WriterServiceBase<ITomlModel>
{
	public TomlWriterService(ILogger<TomlWriterService> logger)
		: base((ILogger)logger)
	{
	}

	public override Result Write(ITomlModel model, string fileFullPath)
	{
		TomlTable table = model.ToTomlTable();
		return WriteTomlTable(table, fileFullPath);
	}

	private Result WriteTomlTable(TomlTable table, string fileFullPath)
	{
		try
		{
			EnvironmentUtils.EnsureDirectoryExists(fileFullPath);
			string text = Toml.FromModel(table);
			File.WriteAllText(fileFullPath, text + Environment.NewLine);
			return Result.Success();
		}
		catch (Exception ex)
		{
			Logger.LogError(ex, "Failed to write TOML file: {FilePath}", fileFullPath);
			return Result.Failure("TML0003", ("path", fileFullPath), ("error", ex.Message));
		}
	}
}
