using System.Collections.Generic;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.DataValidation.Models;

public class DataValidationOptions
{
	public QualifiedCredentialsId SourceCredentialsId { get; set; }

	public QualifiedCredentialsId TargetCredentialsId { get; set; }

	public string OutputPath { get; set; }

	public Dictionary<string, string> DbMappings { get; set; }

	public Dictionary<string, string> SchemaMappings { get; set; }

	public DataValidationTableSelector[] Selectors { get; set; }

	public string? TargetDatabase { get; set; }

	public string? ConfigFilePath { get; set; }

	public int TableCount
	{
		get
		{
			int? configFileTableCount = ConfigFileTableCount;
			if (!configFileTableCount.HasValue)
			{
				DataValidationTableSelector[] selectors = Selectors;
				if (selectors == null)
				{
					return 0;
				}
				return selectors.Length;
			}
			return configFileTableCount.GetValueOrDefault();
		}
	}

	public int? ConfigFileTableCount { get; set; }
}
