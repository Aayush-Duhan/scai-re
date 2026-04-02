using System;

namespace Snowflake.SnowConvert.Cli.Infrastructure;

public static class FeatureProtection
{
	public enum Feature
	{
		CloudDataMigration,
		EtlVerification
	}

	private const string DefaultValueForIndicatingDisabledFlag = "0";

	private const string CloudDataMigrationEnvironmentVariable = "ENABLE_CLOUD_DATA_MIGRATION";

	private const string EtlVerificationEnvironmentVariable = "ETL_AI_CODE_CONVERSION";

	public static bool IsEnabled(Feature feature)
	{
		string text = Environment.GetEnvironmentVariable(GetEnvironmentVariableForFeature(feature))?.Trim();
		if (!string.IsNullOrWhiteSpace(text))
		{
			return text != "0";
		}
		return false;
	}

	private static string GetEnvironmentVariableForFeature(Feature feature)
	{
		return feature switch
		{
			Feature.CloudDataMigration => "ENABLE_CLOUD_DATA_MIGRATION", 
			Feature.EtlVerification => "ETL_AI_CODE_CONVERSION", 
			_ => throw new ArgumentOutOfRangeException("feature"), 
		};
	}
}
