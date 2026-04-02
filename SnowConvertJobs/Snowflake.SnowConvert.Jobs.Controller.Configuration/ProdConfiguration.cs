using System.Diagnostics.CodeAnalysis;

namespace Snowflake.SnowConvert.Jobs.Controller.Configuration;

[ExcludeFromCodeCoverage]
public class ProdConfiguration : LicensingConfiguration
{
	public ProdConfiguration()
	{
		base.LicensingApiUrl = "https://snowconvert.snowflake.com/licensing";
		base.AssessmentApiUrl = "https://snowconvert.snowflake.com/assessment";
		base.TelemetryApiUrl = "https://snowconvert-dev.snowflake.com/telemetry";
		base.OracleLicensingName = "SnowConvert-Oracle";
		base.SqlServerLicensingName = "SnowConvert-SQLServer";
		base.TeradataLicensingName = "SnowConvert";
		base.RedshiftLicensingName = "SnowConvert-AmazonRedshift";
		base.BigQueryLicensingName = "SnowConvert-GoogleBigQuery";
		base.SynapseLicensingName = "SnowConvert-AzureSynapse";
		base.SybaseLicensingName = "SnowConvert-Sybase";
		base.GreenplumLicensingName = "SnowConvert-Greenplum";
		base.DatabricksLicensingName = "SnowConvert-Databricks";
		base.SparkLicensingName = "SnowConvert-SparkSQL";
		base.PostgresqlLicensingName = "SnowConvert-Postgresql";
		base.PythonLicensingName = "SnowConvert-Python";
		base.NetezzaLicensingName = "SnowConvert-Netezza";
		base.VerticaLicensingName = "SnowConvert-Vertica";
		base.HiveLicensingName = "SnowConvert-Hive";
		base.Db2LicensingName = "SnowConvert-Db2";
		base.IsOnlineValidation = false;
		base.Environment = "prod";
		base.SerializedRsaPublicKey = "{\"D\":null,\"DP\":null,\"DQ\":null,\"Exponent\":\"AQAB\",\"InverseQ\":null,\"Modulus\":\"1k5z7JKm3z41UAMZhsJsmlzuC7WCbH7rHREZVp3EPcT8tf84QMmpS+ecElXAosRNya5em0KIZQ8vI5repMytdGfYayGP8zJN0n9ULawxtMwvsDbAmHAktRbL1YteC2DneNhFqr93xUnhQCTa8tQtQvKmho51+2ytXPG76ISS5BEaU5JuhKFtp0JXAreIILNG3YqnKUWecia+3TMbo/4Ki42NpnQekfKxLI5vYy1gP7VJ8XiL+PPH73xnPT7nru5KK5S874QQAGbtzbjPH5kGF5eDInfkxV8oUlN/rODSVyMlGntmKML7ZbOt7gWO7Or7YzzlPKY0mVAGh/xd9MV62Q==\",\"P\":null,\"Q\":null}";
		base.Base64AesKey = "1ds5/+mtCIKElhwViURdMwWOBL3PpIKSLPDlavvwGgs=";
		base.PipeName = "scd";
		base.RequestAssessmentLicense = "false";
	}
}
