namespace Snowflake.DataMigrator.Core.Infrastructure;

public class RedshiftMigrationSettings : MigrationSettings
{
	public string IamRole { get; init; }

	public string Url { get; init; }
}
