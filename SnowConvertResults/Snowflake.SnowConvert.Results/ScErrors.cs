namespace Snowflake.SnowConvert.Results;

public static class ScErrors
{
	public static class DataValidation
	{
		private const string Prefix = "DVL";

		internal const ErrorCategory Category = ErrorCategory.DataValidation;

		public const string NoTablesFound = "DVL0001";

		public const string ConfigFileNotFound = "DVL0002";

		public const string ConfigFileInvalidFormat = "DVL0003";

		public const string ConfigFileMissingOutputPath = "DVL0004";

		public const string ConfigFileParseError = "DVL0005";
	}

	public static class Extraction
	{
		private const string Prefix = "EXT";

		internal const ErrorCategory Category = ErrorCategory.Extraction;

		public const string SourceLanguageNotSet = "EXT0001";

		public const string InvalidObjectType = "EXT0002";

		public const string UnsupportedSourceLanguage = "EXT0003";

		public const string UnsupportedObjectTypeForPlatform = "EXT0004";
	}

	public static class Add
	{
		private const string Prefix = "ADD";

		internal const ErrorCategory Category = ErrorCategory.Add;

		public const string InputPathRequired = "ADD0001";

		public const string InputPathNotFound = "ADD0002";

		public const string InputPathInvalid = "ADD0003";

		public const string AccessDenied = "ADD0004";

		public const string CopyFailed = "ADD0005";

		public const string DestinationNotWritable = "ADD0006";
	}

	public static class AiVerification
	{
		private const string Prefix = "AIV";

		internal const ErrorCategory Category = ErrorCategory.AiVerification;

		public const string CredentialsNotFound = "AIV0001";

		public const string FetchStateFailed = "AIV0002";

		public const string CancelFailed = "AIV0003";

		public const string JobStartFailed = "AIV0004";

		public const string UnsupportedDialect = "AIV0005";

		public const string UnavailableComputePool = "AIV0006";

		public const string UnavailableStage = "AIV0007";

		public const string UnavailableDatabase = "AIV0008";

		public const string UnavailableSchema = "AIV0009";

		public const string UnavailableImage = "AIV0010";

		public const string ConnectionFailed = "AIV0011";

		public const string EnvironmentCheckFailed = "AIV0012";

		public const string CodeStagingFailed = "AIV0013";

		public const string ResultDownloadFailed = "AIV0014";

		public const string GetCapabilitiesFailed = "AIV0015";

		public const string CapabilitiesNotEnabled = "AIV0016";

		public const string CapabilitiesParseError = "AIV0017";

		public const string ReportNotFoundCode = "AIV0018";

		public const string NoObjectsToVerifyCode = "AIV0019";

		public const string DisclaimersNotAcceptedCode = "AIV0020";

		public const string AiConversionNotAvailableCode = "AIV0021";

		public const string LocalResultsNotAvailable = "AIV0022";

		public const string InteractiveModeNotSupported = "AIV0023";

		public const string Unexpected = "AIV9999";
	}

	public static class CodeDeployment
	{
		private const string Prefix = "DEP";

		internal const ErrorCategory Category = ErrorCategory.Deployment;

		public const string NoDeployableObjects = "DEP0001";

		public const string CredentialsNotFound = "DEP0002";

		public const string ConnectionFailed = "DEP0003";

		public const string DeploymentFailed = "DEP0004";

		public const string ObjectDeploymentFailed = "DEP0005";

		public const string FileNotFound = "DEP0006";

		public const string InvalidConnectionName = "DEP0007";
	}

	public static class Connection
	{
		private const string Prefix = "CNX";

		internal const ErrorCategory Category = ErrorCategory.Connection;

		public const string ConnectionNameRequired = "CNX0001";

		public const string ConnectionAlreadyExists = "CNX0002";

		public const string AuthMethodRequired = "CNX0003";

		public const string InvalidAuthMethod = "CNX0004";

		public const string MissingRequiredParameters = "CNX0005";

		public const string SaveFailed = "CNX0006";

		public const string UnsupportedSourceDialect = "CNX0007";

		public const string FailedToCollectConnection = "CNX0008";

		public const string UnsupportedParametersForAuthMethod = "CNX0009";

		public const string SnowflakeConnectionNameNotFound = "CNX0010";

		public const string SnowflakeConnectionIdNotFound = "CNX0011";

		public const string SourceConnectionNameNotFound = "CNX0012";

		public const string SourceConnectionIdNotFound = "CNX0013";

		public const string FailedToGetDefaultCredentials = "CNX0014";

		public const string SnowflakeConnectionNameAlreadyExists = "CNX0015";

		public const string FailedToRenameConnection = "CNX0016";

		public const string FailedToSetDefaultConnection = "CNX0017";

		public const string EmptySourceLanguage = "CNX0018";

		public const string InvalidSourceLanguage = "CNX0019";

		public const string UnexpectedConnectionError = "CNX0020";

		public const string TestCredentialsFailed = "CNX0021";
	}

	public static class Conversion
	{
		private const string Prefix = "CVT";

		internal const ErrorCategory Category = ErrorCategory.Conversion;

		public const string InputPathNotFound = "CVT0001";

		public const string InputPathInvalid = "CVT0002";

		public const string OutputPathInvalid = "CVT0003";

		public const string OutputPathNotWritable = "CVT0004";

		public const string NoCodeProcessorAvailable = "CVT0005";

		public const string CodeProcessorActivationFailed = "CVT0006";

		public const string ValidationFailed = "CVT0007";

		public const string ExecutionFailed = "CVT0008";

		public const string NoLicenseActivated = "CVT0009";

		public const string UnsupportedSourceLanguage = "CVT0010";

		public const string ControllerNotInitialized = "CVT0011";

		public const string NoFilesProcessed = "CVT0012";

		public const string InvalidArgument = "CVT0013";

		public const string SchemaNotFound = "CVT0014";

		public const string AssessmentReportNotFound = "CVT0015";

		public const string AssessmentReportReadFailed = "CVT0016";
	}

	public static class DataMigration
	{
		private const string Prefix = "DMG";

		internal const ErrorCategory Category = ErrorCategory.DataMigration;

		public const string ConfigPathRequired = "DMG0001";

		public const string ConfigFileNotFound = "DMG0002";

		public const string ConfigFileInvalidFormat = "DMG0003";

		public const string ComputePoolRequired = "DMG0004";

		public const string WorkflowNotFound = "DMG0005";

		public const string ConfigFileInvalidSchema = "DMG0006";
	}

	public static class EtlVerification
	{
		private const string Prefix = "ETL";

		internal const ErrorCategory Category = ErrorCategory.EtlVerification;

		public const string JobTypeMismatch = "ETL0001";

		public const string OptionsIncomplete = "ETL0002";

		public const string SourcePathRequired = "ETL0003";

		public const string SourcePathNotFound = "ETL0004";

		public const string OutputNotFound = "ETL0005";

		public const string UnknownSource = "ETL0006";

		public const string InvalidTarget = "ETL0007";

		public const string NotEnabled = "ETL0008";

		public const string GetCapabilitiesFailed = "ETL0009";
	}

	public static class File
	{
		private const string Prefix = "FDS";

		internal const ErrorCategory Category = ErrorCategory.FileSystem;

		public const string SourceNotFound = "FDS0001";

		public const string DestinationExists = "FDS0002";

		public const string AccessDenied = "FDS0003";

		public const string IoError = "FDS0004";

		public const string CopyFailed = "FDS0005";

		public const string InvalidParameters = "FDS0006";
	}

	public static class Git
	{
		private const string Prefix = "GIT";

		internal const ErrorCategory Category = ErrorCategory.Git;

		public const string WorkspaceNotClean = "GIT0001";

		public const string NotARepository = "GIT0002";

		public const string BranchCheckoutFailed = "GIT0003";

		public const string CommitFailed = "GIT0004";

		public const string MergeFailed = "GIT0005";

		public const string BranchCreationFailed = "GIT0006";

		public const string GitNotInstalled = "GIT0007";

		public const string EnableFailed = "GIT0008";

		public const string DiffToolFailed = "GIT0009";

		public const string DiffToolNotConfigured = "GIT0010";

		public const string BaselineBranchRequiresGitFlow = "GIT0011";
	}

	public static class Internal
	{
		private const string Prefix = "INT";

		internal const ErrorCategory Category = ErrorCategory.Internal;

		public const string FeatureNotImplemented = "INT0001";

		public const string UnexpectedError = "INT0002";

		public const string UnknownOptions = "INT0003";

		public const string NoInternetConnection = "INT0004";
	}

	public static class Jobs
	{
		private const string Prefix = "JOB";

		internal const ErrorCategory Category = ErrorCategory.Job;

		public const string FetchStatusFailedCode = "JOB0001";

		public const string JobNotFoundCode = "JOB0002";

		public const string SnowflakeCredentialsRequiredCode = "JOB0003";

		public const string UnsupportedAuthMethodCode = "JOB0004";

		public const string MissingRequiredFieldCode = "JOB0005";

		public static Error FetchStatusFailed(string details)
		{
			return new Error("JOB0001", ErrorCategory.Job, "Failed to fetch job status: " + details, "Check your credentials and that the job exists");
		}

		public static Error JobNotFound(string jobId)
		{
			return new Error("JOB0002", ErrorCategory.Job, "Job not found: " + jobId, "Verify the job ID is correct");
		}

		public static Error UnsupportedAuthMethod(string jobType, string authMethod, string supportedMethods)
		{
			return new Error("JOB0004", ErrorCategory.Job, "Authentication method '" + authMethod + "' is not supported for " + jobType, "Supported authentication methods: " + supportedMethods + ".");
		}

		public static Error MissingRequiredField(string jobType, string field)
		{
			return new Error("JOB0005", ErrorCategory.Job, "Required field '" + field + "' is missing for " + jobType, "Please update your Snowflake connection to include " + field + ".");
		}
	}

	public static class Licensing
	{
		private const string Prefix = "LGN";

		internal const ErrorCategory Category = ErrorCategory.Licensing;

		public const string NoActiveLicense = "LGN0001";

		public const string ActivateOfflineLicenseFailed = "LGN0002";

		public const string LicenseFileNotFound = "LGN0003";

		public const string InvalidLicenseFileExtension = "LGN0004";

		public const string LicensePathIsRequired = "LGN0005";
	}

	public static class LocalDataMigration
	{
		private const string Prefix = "LDM";

		internal const ErrorCategory Category = ErrorCategory.DataMigration;

		public const string UnsupportedSourceLanguage = "LDM0001";

		public const string BucketUrlRequired = "LDM0002";

		public const string StageRequired = "LDM0003";

		public const string NoTablesFound = "LDM0004";

		public const string SelectorFileNotFound = "LDM0005";

		public const string InvalidStageFormat = "LDM0006";

		public const string IamRoleRequired = "LDM0007";
	}

	public static class ObjectSelector
	{
		private const string Prefix = "OBJ";

		internal const ErrorCategory Category = ErrorCategory.ObjectSelector;

		public const string NoObjectsMatchedFilters = "OBJ0001";
	}

	public static class Project
	{
		private const string Prefix = "PRJ";

		internal const ErrorCategory Category = ErrorCategory.Project;

		public const string DirectoryNotEmpty = "PRJ0001";

		public const string CreationFailed = "PRJ0002";

		public const string ProjectFileNotFound = "PRJ0003";

		public const string InvalidStructure = "PRJ0004";

		public const string ConfigInvalid = "PRJ0005";

		public const string EmptyProjectName = "PRJ0006";

		public const string InvalidProjectName = "PRJ0007";

		public const string EmptySourceLanguage = "PRJ0008";

		public const string InvalidSourceLanguage = "PRJ0009";

		public const string DirectoryDoesNotExist = "PRJ0010";

		public const string LoadFailed = "PRJ0011";

		public const string SaveFailed = "PRJ0012";

		public const string ProjectRootNotFound = "PRJ0013";

		public const string PathNotUnderProjectRoot = "PRJ0014";

		public const string PathIsNotADirectory = "PRJ0015";

		public const string SpecificationFileNotFound = "PRJ0016";

		public const string SpecificationFileInvalid = "PRJ0017";
	}

	public static class Reports
	{
		private const string Prefix = "RPT";

		internal const ErrorCategory Category = ErrorCategory.Reports;

		public const string ConvertedDirectoryNotFound = "RPT0001";

		public const string ReportNotFound = "RPT0002";

		public const string ReportReadFailed = "RPT0003";
	}

	public static class SnowflakeAuthentication
	{
		private const string Prefix = "SFA";

		internal const ErrorCategory Category = ErrorCategory.SnowflakeAuthentication;

		public const string NoCredentialsFound = "SFA0001";

		public const string TestCredentialsFailed = "SFA0002";

		public const string NoDefaultConnectionSelected = "SFA0003";
	}

	public static class StateManagement
	{
		private const string Prefix = "STM";

		internal const ErrorCategory Category = ErrorCategory.StateManagement;

		public const string CallableObjectMissingSignature = "STM0001";

		public const string ExceptionWhenSavingStateFile = "STM0002";

		public const string InvalidStateFile = "STM0003";

		public const string StateDirectoryNotFound = "STM0004";
	}

	public static class Terms
	{
		private const string Prefix = "TRM";

		internal const ErrorCategory Category = ErrorCategory.Configuration;

		public const string NotAccepted = "TRM0001";

		public const string Declined = "TRM0002";

		public const string RecordingFailedCode = "TRM0003";

		public static Error RecordingFailed(string details)
		{
			return new Error("TRM0003", ErrorCategory.Configuration, "Failed to save terms and conditions acceptance: " + details, "Check that you have write permissions to your home directory. Alternatively, set the SCAI_ACCEPT_TERMS environment variable to 'true'.");
		}
	}

	public static class TomlService
	{
		private const string Prefix = "TML";

		internal const ErrorCategory Category = ErrorCategory.Configuration;

		public const string FileNotFound = "TML0001";

		public const string ReadError = "TML0002";

		public const string WriteError = "TML0003";

		public const string InvalidPath = "TML0004";

		public const string ParseError = "TML0005";

		public const string InvalidModelType = "TML0006";
	}

	public static class YamlReader
	{
		private const string Prefix = "YRD";

		internal const ErrorCategory Category = ErrorCategory.YamlReader;

		public const string ReadFailed = "YRD0001";
	}

	public static class YamlWriter
	{
		private const string Prefix = "YWT";

		internal const ErrorCategory Category = ErrorCategory.YamlWriter;

		public const string WriteFailed = "YWT0001";
	}

	private static readonly bool _initialized;

	private static void RegisterDataValidationErrors()
	{
		Register("DVL0001", ErrorCategory.DataValidation, "No tables found for validation", "Ensure that the selector file or TopLevelCodeUnits report contains table objects. Use 'scai object-selector create --type table' to create a selector file with tables.", "");
		Register("DVL0002", ErrorCategory.DataValidation, "Config file not found", "Ensure the config file exists at the specified path.", "");
		Register("DVL0003", ErrorCategory.DataValidation, "Config file must be a YAML file (.yaml or .yml)", "Provide a valid YAML config file with .yaml or .yml extension.", "");
		Register("DVL0004", ErrorCategory.DataValidation, "Config file is missing required 'output_directory_path' property", "Ensure the config file contains a valid 'output_directory_path' property.", "");
		Register("DVL0005", ErrorCategory.DataValidation, "Failed to parse config file", "Ensure the config file contains valid YAML syntax.", "");
	}

	private static void RegisterExtractionErrors()
	{
		Register("EXT0001", ErrorCategory.Extraction, "Source language not set in project metadata", "Code extraction requires a source language that supports direct database connections. Run 'scai connection --help' to see supported languages.", "");
		Register("EXT0002", ErrorCategory.Extraction, "Invalid object type(s) specified for extraction", "Provide one or more valid object types as comma-separated values (e.g., TABLE,VIEW,PROCEDURE). Run 'scai code extract -h' to see all supported object types.", "");
		Register("EXT0003", ErrorCategory.Extraction, "Code extraction is not supported for this source language", "Code extraction requires a source language that supports direct database connections. Run 'scai connection --help' to see supported languages.", "");
		Register("EXT0004", ErrorCategory.Extraction, "Object type not supported for this platform", "Run 'scai code extract -h' to see supported object types per platform.", "");
	}

	private static void RegisterAddErrors()
	{
		Register("ADD0001", ErrorCategory.Add, "Input path is required", "Specify the path to the source code to add");
		Register("ADD0002", ErrorCategory.Add, "Input path does not exist: {InputPath}", "Verify the path exists and is accessible");
		Register("ADD0003", ErrorCategory.Add, "Invalid input path: {InputPath}", "Provide a valid file or directory path");
		Register("ADD0004", ErrorCategory.Add, "Access denied to path: {SourcePath}", "Check that you have read permissions for the source files");
		Register("ADD0005", ErrorCategory.Add, "Failed to copy files from {SourcePath} to {DestinationPath}: {Error}", "Check disk space and write permissions");
		Register("ADD0006", ErrorCategory.Add, "Cannot write to destination: {DestinationPath}", "Check that you have write permissions for the project's source folder");
	}

	private static void RegisterAiVerificationErrors()
	{
		Register("AIV0001", ErrorCategory.AiVerification, "Credentials not found", "Ensure the credentials ID exists and is valid");
		Register("AIV0002", ErrorCategory.AiVerification, "Failed to fetch job state", "Check your network connection and Snowflake account status");
		Register("AIV0003", ErrorCategory.AiVerification, "Failed to cancel AI code conversion job", "The job may have already completed or been cancelled");
		Register("AIV0004", ErrorCategory.AiVerification, "Failed to start AI code conversion job", "Check your Snowflake connection and permissions");
		Register("AIV0005", ErrorCategory.AiVerification, "Unsupported source dialect", "Check the documentation for the list of supported languages for AI code conversion");
		Register("AIV0006", ErrorCategory.AiVerification, "Compute pool unavailable", "Ensure the compute pool exists and you have proper permissions");
		Register("AIV0007", ErrorCategory.AiVerification, "Stage unavailable", "Ensure the required stages exist and you have proper permissions");
		Register("AIV0008", ErrorCategory.AiVerification, "SNOWCONVERT_AI database unavailable", "Ensure the SNOWCONVERT_AI database exists and you have USAGE permission");
		Register("AIV0009", ErrorCategory.AiVerification, "Schema unavailable", "Ensure the schema exists and you have proper permissions");
		Register("AIV0010", ErrorCategory.AiVerification, "AI code conversion service temporarily unavailable", "This is a temporary issue. Please try again later");
		Register("AIV0011", ErrorCategory.AiVerification, "Snowflake connection failed", "Verify your credentials and network connectivity");
		Register("AIV0012", ErrorCategory.AiVerification, "Environment check failed", "Ensure all required Snowflake objects are available");
		Register("AIV0013", ErrorCategory.AiVerification, "Failed to stage code to Snowflake", "Ensure you have write permissions to the input stage");
		Register("AIV0014", ErrorCategory.AiVerification, "Failed to download results from Snowflake", "Ensure you have read permissions to the output stage");
		Register("AIV0015", ErrorCategory.AiVerification, "Failed to get AI code conversion capabilities", "Check your Snowflake connection and account permissions");
		Register("AIV0016", ErrorCategory.AiVerification, "AI code conversion is not enabled for this account", "Contact your Snowflake administrator to enable AI code conversion capabilities");
		Register("AIV0017", ErrorCategory.AiVerification, "Failed to parse AI code conversion capabilities response", "This may indicate an API version mismatch. Check for SnowConvert updates");
		Register("AIV9999", ErrorCategory.AiVerification, "An unexpected error occurred during AI code conversion", "Check the logs for more details");
		Register("AIV0018", ErrorCategory.AiVerification, "TopLevelCodeUnits report not found", "Run code conversion first to generate the TopLevelCodeUnits report");
		Register("AIV0019", ErrorCategory.AiVerification, "No objects to verify", "Ensure code conversion completed successfully and generated code units");
		Register("AIV0020", ErrorCategory.AiVerification, "AI code conversion disclaimers were not accepted", "Review and accept all AI code conversion disclaimers before proceeding");
		Register("AIV0021", ErrorCategory.AiVerification, "AI code conversion not available", "Cortex and the Claude model are not available in your account. To enable Snowflake Cortex, please contact your Snowflake account representative. Claude models are only available in the AWS region 'us-west-2'. To enable Claude models if you are using a different region please run:\n\nUSE ROLE ACCOUNTADMIN;\nALTER ACCOUNT SET CORTEX_ENABLED_CROSS_REGION = 'AWS_US';");
		Register("AIV0022", ErrorCategory.AiVerification, "No local results available for this job", "Run 'scai ai-convert status' to fetch results from Snowflake first");
		Register("AIV0023", ErrorCategory.AiVerification, "Interactive mode requires a terminal that supports user input", "Use --all or --summary instead");
	}

	private static void RegisterCodeDeploymentErrors()
	{
		Register("DEP0001", ErrorCategory.Deployment, "No deployable objects found in the conversion report", "Ensure code conversion completed successfully with at least one successfully converted object", "");
		Register("DEP0002", ErrorCategory.Deployment, "Snowflake credentials not found", "Configure Snowflake connection using 'snowflake' CLI or add credentials to ~/.snowflake/connections.toml", "");
		Register("DEP0003", ErrorCategory.Deployment, "Failed to connect to Snowflake: {error}", "Verify your Snowflake credentials, account identifier, and network connectivity", "");
		Register("DEP0004", ErrorCategory.Deployment, "Code deployment failed: {error}", "Review the error details and check your Snowflake permissions", "");
		Register("DEP0005", ErrorCategory.Deployment, "Failed to deploy object '{objectName}': {error}", "Review the SQL syntax and ensure the object doesn't already exist or has conflicting dependencies", "");
		Register("DEP0006", ErrorCategory.Deployment, "Converted file not found: '{filePath}'", "Ensure the converted file exists and has not been moved or deleted", "");
		Register("DEP0007", ErrorCategory.Deployment, "Connection '{connectionName}' not found in Snowflake configuration", "List available connections or add a new one to ~/.snowflake/connections.toml", "");
	}

	private static void RegisterConnectionErrors()
	{
		Register("CNX0001", ErrorCategory.Connection, "Connection name is required", "Provide a connection name");
		Register("CNX0002", ErrorCategory.Connection, "Connection name already exists", "Please choose a different connection name or rename the existing connection");
		Register("CNX0003", ErrorCategory.Connection, "Authentication method is required", "Please provide an authentication method for your source database");
		Register("CNX0004", ErrorCategory.Connection, "Invalid authentication method", "Please provide a valid authentication method for your source database");
		Register("CNX0005", ErrorCategory.Connection, "Missing required parameters", "Please provide all required information for your source database");
		Register("CNX0006", ErrorCategory.Connection, "Failed to save connection", "Please check your file permissions and try again");
		Register("CNX0007", ErrorCategory.Connection, "Source connection management is not supported for the specified source language", "Please use one of the supported source languages: SQL Server or Redshift");
		Register("CNX0008", ErrorCategory.Connection, "Failed to collect connection information", "Something went wrong while collecting connection information");
		Register("CNX0009", ErrorCategory.Connection, "One or more parameters are not supported for the selected authentication method", "Remove unsupported parameters or choose an authentication method that supports them");
		Register("CNX0014", ErrorCategory.Connection, "Unexpected error occurred while getting default credentials", "Please check the jobs.log to see more details");
		Register("CNX0010", ErrorCategory.Connection, "Connection name not found", "Please check the connection name is correct and that it is configured correctly");
		Register("CNX0011", ErrorCategory.Connection, "Connection ID not found", "Please check that the connection configuration contains a valid ID");
		Register("CNX0012", ErrorCategory.Connection, "Source connection name not found", "Please check the source connection name is correct and that it is configured correctly");
		Register("CNX0013", ErrorCategory.Connection, "Source connection ID not found", "Please check that the source connection configuration contains a valid ID");
		Register("CNX0015", ErrorCategory.Connection, "Snowflake connection name already exists", "Please choose a different connection name or rename the existing connection");
		Register("CNX0016", ErrorCategory.Connection, "Failed to rename connection", "Please check the jobs.log to see more details");
		Register("CNX0017", ErrorCategory.Connection, "Unexpected error occurred while setting default connection", "Please check the jobs.log to see more details");
		Register("CNX0018", ErrorCategory.Connection, "Source language cannot be empty", "Please provide a valid source language. To view the supported languages, run `scai connection list --help`.");
		Register("CNX0019", ErrorCategory.Connection, "Invalid source language", "Please provide a valid source language. To view the supported languages, run `scai connection list --help`.");
		Register("CNX0020", ErrorCategory.Connection, "Unexpected connection error occurred", "Please review the logs for more details about the error and try again. If the issue persists, contact snowconvert-support@snowflake.com");
		Register("CNX0021", ErrorCategory.Connection, "Failed to test credentials", "Please ensure the credentials are correct, firewall rules are configured correctly and network connectivity is established");
	}

	private static void RegisterConversionErrors()
	{
		Register("CVT0001", ErrorCategory.Conversion, "Input path does not exist", "Verify the input path and ensure it points to a valid file or directory", "");
		Register("CVT0002", ErrorCategory.Conversion, "Input path is invalid", "Ensure the input path is a valid file or directory path", "");
		Register("CVT0003", ErrorCategory.Conversion, "Output path is invalid", "Ensure the output path is a valid directory path", "");
		Register("CVT0004", ErrorCategory.Conversion, "Output path is not writable", "Check directory permissions and ensure you have write access", "");
		Register("CVT0005", ErrorCategory.Conversion, "No code processor is available for the specified source language", "Verify that the source language is supported and a license is activated", "");
		Register("CVT0006", ErrorCategory.Conversion, "Failed to initialize the code conversion engine", "Check the logs for detailed error information", "");
		Register("CVT0007", ErrorCategory.Conversion, "Validation of execution parameters failed", "Review input/output paths and ensure source language is correctly specified", "");
		Register("CVT0008", ErrorCategory.Conversion, "Code conversion execution failed", "Review the error details and check input files for syntax errors", "");
		Register("CVT0009", ErrorCategory.Conversion, "No license is activated", "Activate a valid license using 'snowct install-access-code' command", "");
		Register("CVT0010", ErrorCategory.Conversion, "Source language is not supported", "Check supported languages: Oracle, Teradata, SQL Server, and others", "");
		Register("CVT0011", ErrorCategory.Conversion, "Controller is not properly initialized", "Ensure the application is configured correctly and restart if needed", "");
		Register("CVT0012", ErrorCategory.Conversion, "No files were processed during conversion", "Verify that the input directory contains valid source code files", "");
		Register("CVT0013", ErrorCategory.Conversion, "Conversion setting validation failed", "Ensure that the provided arguments are correct and try again. Run \"scai code convert --help\" ", "");
		Register("CVT0014", ErrorCategory.Conversion, "Settings schema not found for dialect: {dialect}", "Ensure the specified dialect is supported and the schema files are properly installed", "");
		Register("CVT0015", ErrorCategory.Conversion, "Assessment report not found in output directory", "Ensure conversion completed successfully and the Reports directory exists", "");
		Register("CVT0016", ErrorCategory.Conversion, "Failed to read assessment report: {details}", "Check that the assessment report file is not corrupted or in use by another process", "");
	}

	private static void RegisterDataMigrationErrors()
	{
		Register("DMG0001", ErrorCategory.DataMigration, "Configuration file path is required", "Provide a path to a configuration file for Data Migration", "");
		Register("DMG0002", ErrorCategory.DataMigration, "Configuration file not found: {path}", "Verify the path to the configuration file exists", "");
		Register("DMG0003", ErrorCategory.DataMigration, "Configuration file must be a YAML file: {path}", "Provide a .yaml or .yml file as configuration (instead of other type of file)", "");
		Register("DMG0004", ErrorCategory.DataMigration, "Compute pool name is required", "Provide a compute pool name", "");
		Register("DMG0005", ErrorCategory.DataMigration, "Workflow not found: {workflowName}", "Verify the workflow name exists in the SNOWCONVERT_AI.DATA_MIGRATION.WORKFLOW table", "");
		Register("DMG0006", ErrorCategory.DataMigration, "Configuration file has invalid schema", "Fix the configuration file to match the expected schema. Check for missing required fields and correct data types.", "");
	}

	private static void RegisterEtlVerificationErrors()
	{
		Register("ETL0001", ErrorCategory.EtlVerification, "Job type is inconsistent with provided ETL options", "Ensure ETL options are only provided for ETL verification jobs, and DDL jobs do not have ETL options.");
		Register("ETL0002", ErrorCategory.EtlVerification, "ETL verification job is missing required ETL options", "Ensure both ETL source and target dialects are provided for ETL verification jobs.");
		Register("ETL0003", ErrorCategory.EtlVerification, "ETL source path is required but not provided", "Run 'scai code convert' with the -e flag first to specify and save the ETL source path.");
		Register("ETL0004", ErrorCategory.EtlVerification, "ETL source path does not exist", "Verify the provided ETL source path is correct and accessible.");
		Register("ETL0005", ErrorCategory.EtlVerification, "ETL output directory not found", "Ensure the ETL conversion process has run successfully and generated output files.");
		Register("ETL0006", ErrorCategory.EtlVerification, "Could not determine ETL source dialect from file extensions", "Ensure the ETL source path contains recognized SSIS or Informatica files, or explicitly specify the source dialect.");
		Register("ETL0007", ErrorCategory.EtlVerification, "Invalid ETL target dialect specified", "Supported ETL target dialects are: dbt, snowflake.");
		Register("ETL0008", ErrorCategory.EtlVerification, "ETL verification is not enabled for this Snowflake account", "Please contact your Snowflake account representative to enable ETL verification capabilities.");
		Register("ETL0009", ErrorCategory.EtlVerification, "Failed to check ETL verification capabilities", "Verify your Snowflake connection and try again. Contact support if the issue persists.");
	}

	private static void RegisterFileOperationsErrors()
	{
		Register("FDS0001", ErrorCategory.FileSystem, "Source directory not found", "Verify the source directory path exists", "");
		Register("FDS0002", ErrorCategory.FileSystem, "Destination directory already exists", "Choose a different destination path or remove the existing directory", "");
		Register("FDS0003", ErrorCategory.FileSystem, "Access denied to file or directory", "Check file permissions and ensure the path is accessible", "");
		Register("FDS0004", ErrorCategory.FileSystem, "I/O error occurred during file operation", "Check disk space, file locks, and network connectivity if applicable", "");
		Register("FDS0005", ErrorCategory.FileSystem, "Failed to copy directory", "Check source and destination paths, permissions, and available disk space", "");
		Register("FDS0006", ErrorCategory.FileSystem, "Invalid parameters provided", "Ensure source and destination paths are provided and valid", "");
	}

	private static void RegisterGitErrors()
	{
		Register("GIT0001", ErrorCategory.Git, "Working directory has uncommitted changes", "Please commit, stash, or discard changes before running this command.\n  To stash:   git stash\n  To discard: git restore .", "");
		Register("GIT0002", ErrorCategory.Git, "Current directory is not a git repository", "Run 'snowct git enable' to initialize git workflow, or 'git init' to create a repository", "");
		Register("GIT0003", ErrorCategory.Git, "Failed to checkout branch '{branch}'", "Ensure the branch exists and you have no conflicting changes", "");
		Register("GIT0004", ErrorCategory.Git, "Failed to commit changes", "Check git status and ensure there are changes to commit", "");
		Register("GIT0005", ErrorCategory.Git, "Failed to merge branch '{branch}'", "Resolve merge conflicts manually using 'git status' and 'git merge --continue'", "");
		Register("GIT0006", ErrorCategory.Git, "Failed to create branch '{branch}'", "Ensure the branch name is valid and doesn't already exist", "");
		Register("GIT0007", ErrorCategory.Git, "Git is not installed or not found in PATH", "Install git and ensure it's available in your system PATH", "");
		Register("GIT0008", ErrorCategory.Git, "Failed to enable git workflow", "Ensure you have write permissions and the project configuration is valid", "");
		Register("GIT0009", ErrorCategory.Git, "Failed to open diff tool", "Ensure a git difftool is configured and available. You can configure one by setting 'diff.tool' in git config.", "");
		Register("GIT0010", ErrorCategory.Git, "Git difftool is not configured", "Configure a git difftool by setting 'diff.tool' in git config (e.g., 'git config --global diff.tool <tool>').", "");
		Register("GIT0011", ErrorCategory.Git, "The --baseline-branch option requires --git-flow to be specified", "Add the --git-flow flag to your project initialization command", "");
	}

	private static void RegisterInternalErrors()
	{
		Register("INT0001", ErrorCategory.Internal, "Feature not implemented", "This feature is not implemented yet", "");
		Register("INT0002", ErrorCategory.Internal, "Unexpected internal error", "An unexpected error occurred. Please review the logs for more details. If the issue persists, contact snowconvert-support@snowflake.com", "");
		Register("INT0003", ErrorCategory.Internal, "Unknown options provided", "Use '--help' to see available options for this command");
		Register("INT0004", ErrorCategory.Internal, "No internet connection", "Please check your internet connection and try again");
	}

	private static void RegisterJobErrors()
	{
		Register("JOB0001", ErrorCategory.Job, "Failed to fetch job status", "Check your credentials and that the job exists");
		Register("JOB0002", ErrorCategory.Job, "Job not found", "Verify the job ID is correct");
		Register("JOB0003", ErrorCategory.Job, "Snowflake credentials are required for {JobType}", "Please configure a Snowflake connection before running this job.");
		Register("JOB0004", ErrorCategory.Job, "Unsupported authentication method", "Supported authentication methods: {SupportedMethods}.");
		Register("JOB0005", ErrorCategory.Job, "Required field is missing", "Please update your Snowflake connection to include {Field}.");
	}

	private static void RegisterLicensingErrors()
	{
		Register("LGN0001", ErrorCategory.Licensing, "No active license found", "Please install a license file first");
		Register("LGN0002", ErrorCategory.Licensing, "Failed to activate offline license", "An unexpected error occurred while activating the license");
		Register("LGN0003", ErrorCategory.Licensing, "License file not found", "Could not find the license file at the specified path. Verify the license path is correct and that you have the necessary permissions to read from it");
		Register("LGN0004", ErrorCategory.Licensing, "Invalid license file extension", "The license file must have the .lic extension");
		Register("LGN0005", ErrorCategory.Licensing, "License file path cannot be empty", "Please provide a valid license file path");
	}

	private static void RegisterLocalDataMigrationErrors()
	{
		Register("LDM0001", ErrorCategory.DataMigration, "Unsupported language for data migration", "Ensure the project is configured with a supported source language", "");
		Register("LDM0002", ErrorCategory.DataMigration, "S3 bucket URL is required for Redshift migrations", "Provide the S3 bucket URL where data will be staged", "");
		Register("LDM0003", ErrorCategory.DataMigration, "Snowflake stage fully qualified name is required for Redshift migrations", "Provide the fully qualified name of the Snowflake stage (e.g., database.schema.stage_name)", "");
		Register("LDM0004", ErrorCategory.DataMigration, "No tables found for data migration", "Ensure the selector file contains tables or the codeunits report has table entries", "");
		Register("LDM0005", ErrorCategory.DataMigration, "Selector file not found", "Verify the selector file path is correct and the file exists in the selectors directory", "");
		Register("LDM0006", ErrorCategory.DataMigration, "Invalid Snowflake stage format. Expected: database.schema.stage_name", "Provide the stage in fully qualified format (e.g., MY_DB.MY_SCHEMA.MY_STAGE)", "");
		Register("LDM0007", ErrorCategory.DataMigration, "IAM role is required for Redshift migrations", "Provide the IAM role ARN that has permissions to access the S3 bucket", "");
	}

	private static void RegisterObjectSelectorErrors()
	{
		Register("OBJ0001", ErrorCategory.ObjectSelector, "No objects matched the specified filters", "Please try different filters or run 'scai object-selector --help' to see available settings", "");
	}

	private static void RegisterProjectErrors()
	{
		Register("PRJ0001", ErrorCategory.Project, "Project directory is not empty", "Use an empty directory to create the project", "");
		Register("PRJ0002", ErrorCategory.Project, "Failed to create project", "Check directory permissions and available disk space", "");
		Register("PRJ0003", ErrorCategory.Project, "Project file not found", "Ensure the directory contains a valid SnowConvert project (project.yml)", "");
		Register("PRJ0004", ErrorCategory.Project, "Project structure is invalid", "Ensure project was created with 'snowct project create'", "");
		Register("PRJ0005", ErrorCategory.Project, "Project configuration is invalid", "Check project.yml syntax and required fields", "");
		Register("PRJ0006", ErrorCategory.Project, "Project name is empty", "Provide a non-empty project name", "");
		Register("PRJ0007", ErrorCategory.Project, "Project name is invalid", "Provide a valid project name", "");
		Register("PRJ0008", ErrorCategory.Project, "Source language is empty", "Provide a non-empty source language", "");
		Register("PRJ0009", ErrorCategory.Project, "Source language is invalid", "Provide a valid source language", "");
		Register("PRJ0010", ErrorCategory.Project, "Directory does not exist", "Verify the directory path exists on the filesystem", "");
		Register("PRJ0011", ErrorCategory.Project, "Failed to load project metadata", "Check that the project.yml file exists and is valid", "");
		Register("PRJ0012", ErrorCategory.Project, "Failed to save project metadata", "Check directory permissions and available disk space", "");
		Register("PRJ0013", ErrorCategory.Project, "Project root not found", "Ensure you are running from within a SnowConvert project directory", "");
		Register("PRJ0014", ErrorCategory.Project, "Path is not under project root", "Ensure the file path is within the project directory", "");
		Register("PRJ0015", ErrorCategory.Project, "The specified path is a file, not a directory", "Provide a directory path instead of a file path", "");
		Register("PRJ0016", ErrorCategory.Project, "Specification file not found", "Verify the spec file path exists and is accessible", "");
		Register("PRJ0017", ErrorCategory.Project, "Specification file is invalid", "Check the YAML syntax and ensure all required fields are present", "");
	}

	private static void RegisterReportsErrors()
	{
		Register("RPT0001", ErrorCategory.Reports, "Converted directory not found", "Please run code conversion first to generate the output code converted directory", "");
		Register("RPT0002", ErrorCategory.Reports, "TopLevelCodeUnits report not found", "Please run code conversion first to generate the TopLevelCodeUnits report", "");
		Register("RPT0003", ErrorCategory.Reports, "Failed to read conversion report", "Ensure the report file is not corrupted and re-run code conversion if needed", "");
	}

	private static void RegisterSnowflakeAuthenticationErrors()
	{
		Register("SFA0001", ErrorCategory.SnowflakeAuthentication, "No Snowflake credentials found", "Ensure your connections file has a default connection for Snowflake and the directory where your .toml file is located has the correct privileges.", "https://docs.snowflake.com/en/developer-guide/snowflake-cli/connecting/configure-connections");
		Register("SFA0002", ErrorCategory.SnowflakeAuthentication, "Failed to test Snowflake credentials", "Ensure the credentials are valid and the account is accessible.", "");
		Register("SFA0003", ErrorCategory.SnowflakeAuthentication, "Snowflake connection file exists but no default connection is selected", "Set a default connection or specify a connection name.", "https://docs.snowflake.com/en/developer-guide/snowflake-cli/connecting/configure-connections");
	}

	private static void RegisterStateManagementErrors()
	{
		Register("STM0001", ErrorCategory.StateManagement, "The provided callable object is missing its signature", "Ensure the callable object has a signature in the form '(type1, type2, ...)' or '()'");
		Register("STM0002", ErrorCategory.StateManagement, "An exception occurred while saving the state file", "Check the exception message for details");
		Register("STM0003", ErrorCategory.StateManagement, "The state file could not be loaded or parsed", "Check that the file exists and contains valid JSON matching the state schema");
		Register("STM0004", ErrorCategory.StateManagement, "The state directory does not exist", "State directory is created when state management is enabled and objects are extracted");
	}

	private static void RegisterTermsErrors()
	{
		Register("TRM0001", ErrorCategory.Configuration, "Terms and conditions have not been accepted", "Run 'scai terms accept' to accept the terms and conditions. Alternatively, set the SCAI_ACCEPT_TERMS environment variable to 'true'.");
		Register("TRM0002", ErrorCategory.Configuration, "Terms and conditions were declined", "You must accept the terms and conditions to use this tool. Run 'scai terms accept' to review and accept them.");
		Register("TRM0003", ErrorCategory.Configuration, "Failed to save terms and conditions acceptance", "Check that you have write permissions to your home directory. Alternatively, set the SCAI_ACCEPT_TERMS environment variable to 'true'.");
	}

	private static void RegisterTomlServiceErrors()
	{
		Register("TML0001", ErrorCategory.Configuration, "TOML file not found", "Verify the TOML file path exists", "");
		Register("TML0002", ErrorCategory.Configuration, "Failed to read TOML file", "Check that the file is valid TOML format and we have read permissions", "");
		Register("TML0003", ErrorCategory.Configuration, "Failed to write TOML file", "Check file permissions and available disk space", "");
		Register("TML0004", ErrorCategory.Configuration, "Invalid TOML file path", "Could not determine the configuration directory for this platform", "");
		Register("TML0005", ErrorCategory.Configuration, "Failed to parse TOML file", "Check that the file contains valid TOML syntax", "");
		Register("TML0006", ErrorCategory.Configuration, "Invalid model type", "Check that the model implements ITomlModel", "");
	}

	private static void RegisterYamlReaderErrors()
	{
		Register("YRD0001", ErrorCategory.YamlReader, "Failed to read YAML file", "Check that the file path is valid and we have read permissions. Also check that the file is not malformed.", "");
	}

	private static void RegisterYamlWriterErrors()
	{
		Register("YWT0001", ErrorCategory.YamlWriter, "Failed to write YAML file", "Check that the file path is valid and we have write permissions.", "");
	}

	static ScErrors()
	{
		RegisterAll();
		_initialized = true;
	}

	internal static void EnsureInitialized()
	{
		_ = _initialized;
	}

	private static void RegisterAll()
	{
		RegisterProjectErrors();
		RegisterConversionErrors();
		RegisterExtractionErrors();
		RegisterAddErrors();
		RegisterCodeDeploymentErrors();
		RegisterYamlWriterErrors();
		RegisterYamlReaderErrors();
		RegisterGitErrors();
		RegisterFileOperationsErrors();
		RegisterSnowflakeAuthenticationErrors();
		RegisterConnectionErrors();
		RegisterTomlServiceErrors();
		RegisterInternalErrors();
		RegisterAiVerificationErrors();
		RegisterEtlVerificationErrors();
		RegisterStateManagementErrors();
		RegisterDataMigrationErrors();
		RegisterDataValidationErrors();
		RegisterJobErrors();
		RegisterLicensingErrors();
		RegisterReportsErrors();
		RegisterObjectSelectorErrors();
		RegisterLocalDataMigrationErrors();
		RegisterTermsErrors();
	}

	private static void Register(string code, ErrorCategory category, string messageTemplate, string? suggestion = null, string? docsUrl = null)
	{
		string value = category.ToString();
		string messageKey = $"Errors.{value}.{code}.Message";
		string suggestionKey = ((suggestion != null) ? $"Errors.{value}.{code}.Suggestion" : null);
		string cliSuggestionKey = $"Errors.{value}.{code}.CliSuggestion";
		string uiSuggestionKey = $"Errors.{value}.{code}.UiSuggestion";
		ErrorRegistry.Register(new ErrorDefinition(code, category, messageTemplate, messageKey, suggestion, suggestionKey, cliSuggestionKey, uiSuggestionKey, docsUrl));
	}
}
