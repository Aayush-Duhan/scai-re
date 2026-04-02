namespace Snowflake.Chatbot.constants;

public static class ResponseStatus
{
	public const string QuestionNotAnsweredSchemaDatabaseSet = "Question was not answered because the database and schema for the snowflake account could not be set.";

	public const string QuestionAnsweredSuccessfully = "Question answered successfully.";

	public const string InitialSetupConfigFileNotCreated = "Chatbot initial setup failed. Config file was not created!";

	public const string ChatbotConfigFileParsedNull = "Chatbot config file was parsed incorrectly.";

	public const string ChatbotSetupAlreadyCompleted = "Chatbot setup successfully.";

	public const string ChatbotInfrastructureNotInitialized = "Chatbot could not be initialized because the infrastructure could not be created.";

	public const string ChatbotAlreadyInitialized = "Chatbot already initialized.";

	public const string AssessmentFilesAlreadyUploaded = "Assessment files already uploaded.";

	public const string AssessmentFilesUploaded = "Assessment files uploaded successfully.";

	public const string AssessmentFilesNotUploadedYet = "AssessmentFilesNotUploadedYet";

	public const string FileNotFound = "File not found: {0}";

	public const string FailedInsertDocument = "Failed to insert document {0}: {1}";

	public const string DocxUploadedSuccessfully = "Docx files uploaded successfully.";

	public const string CsvUploadedSuccessfully = "Csv files uploaded successfully.";

	public const string NotAbleUploadFile = "Not able to upload file: {0} to stage ({1}). {2}";

	public const string NotCopyFileToTable = "Not able to copy file: {0} to table: {1} ({2}). {3}";

	public const string SupportedModelsFetchedSuccessfully = "Supported IA models fetched successfully.";

	public const string InvalidUploadInformationProvided = "Invalid upload information provided.";

	public const string InvalidConnectionIdProvided = "Invalid connection ID.";

	public const string InitializationSuccessful = "Initialization successful.";
}
