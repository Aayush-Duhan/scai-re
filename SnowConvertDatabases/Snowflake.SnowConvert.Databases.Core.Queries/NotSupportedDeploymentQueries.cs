using System;
using Snowflake.SnowConvert.Databases.Abstractions.Queries;

namespace Snowflake.SnowConvert.Databases.Core.Queries;

public class NotSupportedDeploymentQueries : IDeploymentQueries
{
	public string GetUseDatabaseQuery(string databaseName)
	{
		throw new NotImplementedException();
	}
}
