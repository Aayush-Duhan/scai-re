namespace Snowflake.DataMigrator.Core.Infrastructure.Configuration;

public interface IMigrationConfigurationProvider
{
	string GetApplicationFolderPath();

	string GetLoggerPath();
}
