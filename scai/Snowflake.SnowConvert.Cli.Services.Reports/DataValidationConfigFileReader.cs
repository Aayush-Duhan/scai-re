using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Jobs.Orchestrators.DataValidation.Config;
using Snowflake.SnowConvert.Results;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace Snowflake.SnowConvert.Cli.Services.Reports;

public class DataValidationConfigFileReader : IDataValidationConfigFileReader
{
	private readonly ILogger<DataValidationConfigFileReader>? _logger;

	private readonly IDeserializer _yamlDeserializer;

	public DataValidationConfigFileReader(ILogger<DataValidationConfigFileReader>? logger = null)
	{
		_logger = logger;
		_yamlDeserializer = new DeserializerBuilder().WithNamingConvention(UnderscoredNamingConvention.Instance).IgnoreUnmatchedProperties().Build();
	}

	public Result<DataValidationConfigData> ReadConfig(string configFilePath)
	{
		if (!File.Exists(configFilePath))
		{
			_logger?.LogWarning("Config file not found: {ConfigFilePath}", configFilePath);
			return Result<DataValidationConfigData>.Failure("DVL0002", ("path", configFilePath));
		}
		string text = Path.GetExtension(configFilePath).ToLowerInvariant();
		if (text != ".yaml" && text != ".yml")
		{
			_logger?.LogWarning("Config file has invalid extension: {ConfigFilePath}", configFilePath);
			return Result<DataValidationConfigData>.Failure("DVL0003", ("path", configFilePath));
		}
		try
		{
			_logger?.LogDebug("Reading data validation config file: {ConfigFilePath}", configFilePath);
			string input = File.ReadAllText(configFilePath);
			DataValidationConfig dataValidationConfig = _yamlDeserializer.Deserialize<DataValidationConfig>(input);
			if (string.IsNullOrWhiteSpace(dataValidationConfig.OutputDirectoryPath))
			{
				_logger?.LogWarning("Config file is missing output_directory_path: {ConfigFilePath}", configFilePath);
				return Result<DataValidationConfigData>.Failure("DVL0004", ("path", configFilePath));
			}
			DataValidationConfigData obj = new DataValidationConfigData
			{
				OutputDirectoryPath = dataValidationConfig.OutputDirectoryPath,
				SourcePlatform = dataValidationConfig.SourcePlatform,
				TargetPlatform = dataValidationConfig.TargetPlatform,
				MaxThreads = dataValidationConfig.MaxThreads,
				DatabaseMappings = (dataValidationConfig.DatabaseMappings ?? new Dictionary<string, string>()),
				SchemaMappings = (dataValidationConfig.SchemaMappings ?? new Dictionary<string, string>())
			};
			TableConfigItem[] tables = dataValidationConfig.Tables;
			obj.TableCount = ((tables != null) ? tables.Length : 0);
			DataValidationConfigData dataValidationConfigData = obj;
			_logger?.LogDebug("Successfully parsed config file. OutputPath: {OutputPath}, Tables: {TableCount}", dataValidationConfigData.OutputDirectoryPath, dataValidationConfigData.TableCount);
			return Result<DataValidationConfigData>.Success(dataValidationConfigData);
		}
		catch (Exception ex)
		{
			_logger?.LogError(ex, "Failed to parse config file: {ConfigFilePath}", configFilePath);
			return Result<DataValidationConfigData>.Failure("DVL0005", ("path", configFilePath), ("error", ex.Message));
		}
	}
}
