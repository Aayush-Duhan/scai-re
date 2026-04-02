namespace Snowflake.SnowConvert.Jobs.Controller.Configuration;

public class LicensingConfiguration
{
	public string LicensingApiUrl { get; set; } = string.Empty;

	public string AssessmentApiUrl { get; set; } = string.Empty;

	public string TelemetryApiUrl { get; set; } = string.Empty;

	public string OracleLicensingName { get; set; } = string.Empty;

	public string SqlServerLicensingName { get; set; } = string.Empty;

	public string TeradataLicensingName { get; set; } = string.Empty;

	public string RedshiftLicensingName { get; set; } = string.Empty;

	public string BigQueryLicensingName { get; set; } = string.Empty;

	public string SynapseLicensingName { get; set; } = string.Empty;

	public string SybaseLicensingName { get; set; } = string.Empty;

	public string GreenplumLicensingName { get; set; } = string.Empty;

	public string DatabricksLicensingName { get; set; } = string.Empty;

	public string SparkLicensingName { get; set; } = string.Empty;

	public string PostgresqlLicensingName { get; set; } = string.Empty;

	public string PythonLicensingName { get; set; } = string.Empty;

	public string NetezzaLicensingName { get; set; } = string.Empty;

	public string VerticaLicensingName { get; set; } = string.Empty;

	public string HiveLicensingName { get; set; } = string.Empty;

	public string Db2LicensingName { get; set; } = string.Empty;

	public bool IsOnlineValidation { get; set; }

	public string Environment { get; set; } = string.Empty;

	public string SerializedRsaPublicKey { get; set; } = string.Empty;

	public string Base64AesKey { get; set; } = string.Empty;

	public string PipeName { get; set; } = "scd";

	public string RequestAssessmentLicense { get; set; } = "false";
}
