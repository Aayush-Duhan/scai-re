using System.Diagnostics.CodeAnalysis;

namespace Snowflake.SnowConvert.Jobs.Controller.Configuration;

[ExcludeFromCodeCoverage]
public class DevConfiguration : LicensingConfiguration
{
	public DevConfiguration()
	{
		base.LicensingApiUrl = "{sf_base_uri_licensing}";
		base.AssessmentApiUrl = "{sf_base_uri_assessment}";
		base.TelemetryApiUrl = "{sf_base_uri_telemetry}";
		base.OracleLicensingName = "SnowConvert-Oracle";
		base.SqlServerLicensingName = "SnowConvert-SQLServer";
		base.TeradataLicensingName = "SnowConvert";
		base.RedshiftLicensingName = "SnowConvert-AmazonRedshift";
		base.BigQueryLicensingName = "SnowConvert-GoogleBigQuery";
		base.GreenplumLicensingName = "SnowConvert-Greenplum";
		base.DatabricksLicensingName = "SnowConvert-Databricks";
		base.SparkLicensingName = "SnowConvert-SparkSQL";
		base.PostgresqlLicensingName = "SnowConvert-Postgresql";
		base.PythonLicensingName = "SnowConvert-Python";
		base.NetezzaLicensingName = "SnowConvert-Netezza";
		base.SynapseLicensingName = "SnowConvert-AzureSynapse";
		base.SybaseLicensingName = "SnowConvert-Sybase";
		base.VerticaLicensingName = "SnowConvert-Vertica";
		base.HiveLicensingName = "SnowConvert-Hive";
		base.Db2LicensingName = "SnowConvert-Db2";
		base.IsOnlineValidation = false;
		base.Environment = "dev";
		base.SerializedRsaPublicKey = "{serialized_rsa_public_key}";
		base.Base64AesKey = "{base_64_aes_key}";
		base.PipeName = "{pipe_name}";
		base.RequestAssessmentLicense = "{request_license}";
	}
}
