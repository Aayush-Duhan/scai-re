namespace Snowflake.DataMigrator.Core.Infrastructure.Extensions;

public static class RedshiftMigrationSettingsExtensions
{
	public static string GetTableStagePath(this RedshiftMigrationSettings migrationSettings, TableMetadata tableMetadata)
	{
		return $"{migrationSettings.Url}{tableMetadata.TargetSchema}/{tableMetadata.TargetName}/";
	}
}
