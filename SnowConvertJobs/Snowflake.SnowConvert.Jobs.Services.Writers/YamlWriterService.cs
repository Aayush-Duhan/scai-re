using System;
using System.IO;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common;
using Snowflake.SnowConvert.Results;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace Snowflake.SnowConvert.Jobs.Services.Writers;

public class YamlWriterService : WriterServiceBase<object>
{
	public YamlWriterService(ILogger logger)
		: base(logger)
	{
	}

	public override Result Write(object model, string fileFullPath)
	{
		try
		{
			string contents = new SerializerBuilder().WithNamingConvention(UnderscoredNamingConvention.Instance).ConfigureDefaultValuesHandling(DefaultValuesHandling.OmitNull).Build()
				.Serialize(model);
			File.WriteAllText(fileFullPath, contents);
			Logger.LogDebug("YAML file was written: {FileFullPath} with model {ModelType}", fileFullPath, typeof(object));
			return Result.Success();
		}
		catch (Exception ex)
		{
			Logger.LogError(ex, "Failed to write YAML file: {FileFullPath}", fileFullPath);
			return Result.Failure("YWT0001", ("Path", fileFullPath), ("Exception", ex.Message));
		}
	}
}
