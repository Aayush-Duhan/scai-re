using System;
using System.IO;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common;
using Snowflake.SnowConvert.Results;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace Snowflake.SnowConvert.Jobs.Services.YamlReader;

public class YamlReaderService : ReaderServiceBase
{
	public YamlReaderService(ILogger logger)
		: base(logger)
	{
	}

	public override Result<TModel> Read<TModel>(string fileFullPath)
	{
		try
		{
			IDeserializer deserializer = new DeserializerBuilder().WithNamingConvention(UnderscoredNamingConvention.Instance).IgnoreUnmatchedProperties().Build();
			string input = File.ReadAllText(fileFullPath);
			return Result<TModel>.Success(deserializer.Deserialize<TModel>(input));
		}
		catch (Exception ex)
		{
			Logger.LogError(ex, "Failed to read YAML file: {FileFullPath}", fileFullPath);
			return Result<TModel>.Failure("YRD0001", ("Path", fileFullPath), ("Exception", ex.Message));
		}
	}
}
