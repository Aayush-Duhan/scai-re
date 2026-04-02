using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.Data.LocalDataMigration;

[ExcludeFromCodeCoverage]
public class LocalDataMigrationSettings : CommandSettings, ITargetConnectionSettings
{
	[CommandOption("-c|--source-connection <SOURCE_CONNECTION>", false)]
	[Description("Name of the source connection to extract data from. If not provided, the default connection will be used.")]
	public string? SourceConnection { get; set; }

	[CommandOption("-t|--target-connection <TARGET_CONNECTION>", false)]
	[Description("Name of the target connection to migrate data to. If not provided, the default connection will be used.")]
	public string? TargetConnection { get; set; }

	[CommandOption("-o|--selector <SELECTOR>", false)]
	[Description("Name of the selector file to use for migration. If not provided, all tables from the TopLevelCodeUnits report will be migrated.")]
	public string? Selector { get; set; }

	[CommandOption("-b|--bucket-uri <BUCKET_URI>", false)]
	[Description("(Redshift only) The S3 bucket URI where data will be staged (e.g., s3://my-bucket/path).")]
	public string? BucketUri { get; set; }

	[CommandOption("--stage <STAGE_NAME>", false)]
	[Description("(Redshift only) The fully qualified name of the Snowflake stage used to load parquet files from the S3 bucket. (e.g., database.schema.stage_name).")]
	public string? StageFullyQualifiedName { get; set; }

	[CommandOption("-i|--iam-role-arn <IAM_ROLE_ARN>", false)]
	[Description("(Redshift only) The IAM role ARN to unload parquet files to the S3 bucket.")]
	public string? IamRole { get; set; }
}
