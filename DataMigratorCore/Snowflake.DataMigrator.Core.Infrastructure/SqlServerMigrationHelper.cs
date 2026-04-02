using System;
using System.Text.RegularExpressions;

namespace Snowflake.DataMigrator.Core.Infrastructure;

public static class SqlServerMigrationHelper
{
	public static string GenerateStageFolderName(TableMetadata tableMetadata)
	{
		Regex regex = new Regex("[^a-zA-Z0-9_]");
		string value = regex.Replace(tableMetadata.Schema, "_");
		string value2 = regex.Replace(tableMetadata.Name, "_");
		string value3 = DateTime.UtcNow.ToString("yyyy-MM-dd_HH-mm-ss");
		return $"{"SnowflakeDataMigrator"}/{value}_{value2}/{value3}";
	}
}
