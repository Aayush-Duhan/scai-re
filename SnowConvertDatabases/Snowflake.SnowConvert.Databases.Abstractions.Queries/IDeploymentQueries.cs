namespace Snowflake.SnowConvert.Databases.Abstractions.Queries;

public interface IDeploymentQueries
{
	string GetUseDatabaseQuery(string databaseName);
}
