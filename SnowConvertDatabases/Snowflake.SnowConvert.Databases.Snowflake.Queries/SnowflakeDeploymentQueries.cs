using Snowflake.SnowConvert.Databases.Abstractions.Queries;

namespace Snowflake.SnowConvert.Databases.Snowflake.Queries;

public class SnowflakeDeploymentQueries : IDeploymentQueries
{
	public string GetUseDatabaseQuery(string databaseName)
	{
		return "USE DATABASE " + databaseName;
	}
}
