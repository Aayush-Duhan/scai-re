namespace Snowflake.Chatbot.constants;

public static class Chatbot
{
	public const string GetChatResponseSPCall = "CALL {0}.{1}.GET_CHATBOT_RESPONSE(?, ?, ?)";

	public const string UserString = "user";

	public const string ChatbotString = "chatbot";

	public const string GetChatResponseString = "GET_CHATBOT_RESPONSE";

	public const string TargetConfigDirectory = ".smachatbot";

	public const string TargetConfigFile = "config.json";

	public const string TableCreation = "table_creation";

	public const string RequestTypeInitialSetup = "initialSetup";

	public const string RequestTypeAssessmentFilesUploaded = "assessmentFilesUploaded";

	public const string RequestTypeUploadAssessmentFilesToSnowflake = "uploadAssessmentFilesToSnowflake";

	public const string RequestTypeGetExecutionIdFromAssessmentZip = "getExecutionIdFromAssessmentZip";

	public const string RequestTypeGetAccountSupportedModels = "getAccountSupportedModels";

	public static readonly string QuerySelectExecutionId = "select execution_id from {0}.{1}." + "DetailedReports".ToUpper() + " where execution_id = ?";

	public static readonly string CreateReplaceDatabase = "CREATE OR REPLACE DATABASE {0}";

	public static readonly string CreateReplaceSchema = "CREATE OR REPLACE SCHEMA {0}";

	public const string TempStageName = "temp_upload_stage";

	public const string AllFilesPattern = "*.*";

	public const string AllJsonFilesPattern = "*.json";

	public const string AssessmentOutputZipFilePattern = "AssessmentFiles_*-*-*-*-*.zip";

	public const string DocxExtension = ".docx";

	public const string CsvExtension = ".csv";

	public const string JsonExtension = ".json";

	public const string ZipExtension = ".zip";

	public const string TransactionString = "transaction";

	public const string InsertQueryDetailedReports = "INSERT INTO DETAILEDREPORTS (EXECUTION_ID, REPORT_TEXT) VALUES (?, ?)";

	public const string CreateTempStageStatement = "CREATE TEMP STAGE IF NOT EXISTS {0}";

	public static readonly string PutFileInTempStageQuery = "PUT 'file://{0}' @{1} AUTO_COMPRESS=FALSE";

	public const string CopyFileIntoTableQuery = "COPY INTO {0} FROM @temp_upload_stage/{1} FILE_FORMAT = (TYPE = CSV FIELD_DELIMITER = ',' SKIP_HEADER = 1 FIELD_OPTIONALLY_ENCLOSED_BY = '\"')";

	public const string CopyJsonFileIntoTableQuery = "COPY INTO {0} FROM @temp_upload_stage/{1} FILE_FORMAT = (TYPE = JSON)";

	public const string DirectoryPathString = "directoryPath";

	public const string ExecutionIdString = "executionId";

	public const string ConnectionIdString = "connectionId";

	public static readonly string CopyFileIntoTableExecutionIdQuery = "COPY INTO {0}\nFROM (\n  SELECT\n    {1}\n  FROM @temp_upload_stage/{2}\n)\nFILE_FORMAT = (TYPE = CSV FIELD_DELIMITER = ',' SKIP_HEADER = 1 FIELD_OPTIONALLY_ENCLOSED_BY = '\"')";

	public static readonly string CopyJsonFileIntoTableExecutionIdQuery = "COPY INTO {0}\nFROM (\n    SELECT\n    {1}\n    FROM  @{3}/{2}\n    (FILE_FORMAT => json_format)\n)\nFORCE = TRUE;";
}
