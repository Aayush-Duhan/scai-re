namespace Snowflake.SnowConvert.Jobs.Controller;

public static class IsolatedCodeProcessorTypeExtensions
{
	public static string ToFriendlyName(this IsolatedCodeProcessorType type)
	{
		return type switch
		{
			IsolatedCodeProcessorType.Oracle => "SnowConvert Oracle", 
			IsolatedCodeProcessorType.Teradata => "SnowConvert Teradata", 
			IsolatedCodeProcessorType.SqlServer => "SnowConvert SQL Server", 
			IsolatedCodeProcessorType.Redshift => "SnowConvert Amazon Redshift", 
			IsolatedCodeProcessorType.BigQuery => "SnowConvert Google BigQuery", 
			IsolatedCodeProcessorType.AzureSynapse => "SnowConvert Azure Synapse", 
			IsolatedCodeProcessorType.Sybase => "SnowConvert Sybase", 
			IsolatedCodeProcessorType.Greenplum => "SnowConvert Greenplum", 
			IsolatedCodeProcessorType.Databricks => "SnowConvert Databricks", 
			IsolatedCodeProcessorType.Spark => "SnowConvert Spark SQL", 
			IsolatedCodeProcessorType.Postgresql => "SnowConvert Postgresql", 
			IsolatedCodeProcessorType.Netezza => "SnowConvert Netezza", 
			IsolatedCodeProcessorType.Vertica => "SnowConvert Vertica", 
			IsolatedCodeProcessorType.Hive => "SnowConvert Hive", 
			IsolatedCodeProcessorType.Db2 => "SnowConvert IBM DB2", 
			IsolatedCodeProcessorType.Python => "Snowpark Migration Accelerator", 
			_ => type.ToString(), 
		};
	}
}
