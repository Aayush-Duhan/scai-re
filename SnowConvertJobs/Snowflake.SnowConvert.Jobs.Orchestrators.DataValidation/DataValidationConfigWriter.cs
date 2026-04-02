using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Jobs.Orchestrators.DataValidation.Config;
using Snowflake.SnowConvert.Jobs.Orchestrators.DataValidation.Models;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.DataValidation;

public class DataValidationConfigWriter
{
	private const string DataValidationConfigFileName = "data_validation_config.yaml";

	private readonly ISerializer yamlSerializer = new SerializerBuilder().WithNamingConvention(UnderscoredNamingConvention.Instance).Build();

	public virtual async Task<string?> WriteConfigFile(DataValidationOptions options)
	{
		string configFilePath = GenerateConfigFilePath(options.OutputPath);
		try
		{
			string contents = yamlSerializer.Serialize(MapOptionsToYaml(options));
			await File.WriteAllTextAsync(configFilePath, contents);
			return configFilePath;
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static DataValidationConfig MapOptionsToYaml(DataValidationOptions options)
	{
		return new DataValidationConfig
		{
			SourcePlatform = MapSourcePlatform(options.SourceCredentialsId.DbType),
			OutputDirectoryPath = options.OutputPath,
			DatabaseMappings = options.DbMappings,
			SchemaMappings = options.SchemaMappings,
			Tables = options.Selectors.Select((DataValidationTableSelector selector) => new TableConfigItem
			{
				FullyQualifiedName = selector.FullyQualifiedName,
				TargetName = selector.ShortTargetName
			}).ToArray()
		};
	}

	private static string GenerateConfigFilePath(string dataValidationOutputPath)
	{
		return Path.Combine(dataValidationOutputPath, "..", "data_validation_config.yaml");
	}

	private static string MapSourcePlatform(DbType dbType)
	{
		return dbType switch
		{
			DbType.SqlServer => "SqlServer", 
			DbType.Redshift => "Redshift", 
			DbType.Snowflake => "Snowflake", 
			_ => throw new ArgumentOutOfRangeException("dbType", dbType, "[Data Validation] Cannot map given DB type to a source platform string"), 
		};
	}
}
