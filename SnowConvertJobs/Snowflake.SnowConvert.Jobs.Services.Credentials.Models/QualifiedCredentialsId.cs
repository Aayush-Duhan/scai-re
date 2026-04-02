using Snowflake.SnowConvert.Databases.Abstractions;

namespace Snowflake.SnowConvert.Jobs.Services.Credentials.Models;

public class QualifiedCredentialsId
{
	public DbType DbType { get; set; }

	public string Id { get; set; }

	public QualifiedCredentialsId()
	{
	}

	public QualifiedCredentialsId(DbType dbType, string id)
	{
		DbType = dbType;
		Id = id;
	}
}
