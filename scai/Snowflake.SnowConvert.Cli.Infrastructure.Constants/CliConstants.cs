namespace Snowflake.SnowConvert.Cli.Infrastructure.Constants;

public static class CliConstants
{
	public static class ConnectionCommands
	{
		public const string Connection = "-c|--connection <CONNECTION>";

		public const string SourceConnection = "-s|--source-connection <SOURCE_CONNECTION>";

		public const string TargetConnection = "-t|--target-connection <TARGET_CONNECTION>";

		public const string User = "--user <USER>";

		public const string Host = "--host <HOST>";

		public const string Auth = "--auth <AUTH>";

		public const string Database = "--database <DATABASE>";

		public const string ConnectionTimeout = "--connection-timeout <CONNECTION_TIMEOUT>";

		public const string Port = "--port <PORT>";

		public const string Password = "--password <PASSWORD>";

		public const string Workgroup = "--workgroup <WORKGROUP>";

		public const string ClusterId = "--cluster-id <CLUSTER_ID>";

		public const string Region = "--region <REGION>";

		public const string AccessKeyId = "--access-key-id <ACCESS_KEY_ID>";

		public const string SecretAccessKey = "--secret-access-key <SECRET_ACCESS_KEY>";

		public const string ServerUrl = "--server-url <SERVER_URL>";

		public const string TrustServerCertificate = "--trust-server-certificate <TRUST_SERVER_CERTIFICATE>";

		public const string Encrypt = "--encrypt <ENCRYPT>";
	}

	public const string BranchCode = "code";

	public const string BranchData = "data";

	public const string BranchProject = "project";

	public const string BranchGit = "git";

	public const string BranchConnection = "connection";

	public const string BranchState = "state";

	public const string BranchAiConvert = "ai-convert";

	public const string BranchLicense = "license";

	public const string BranchObjectSelector = "object-selector";

	public const string BranchEtlAiConvert = "etl-ai-convert";

	public const string CommandInit = "init";

	public const string CommandInfo = "info";

	public const string CommandProjectSetDefaultConnection = "set-default-connection";

	public const string CommandConvert = "convert";

	public const string CommandCodeExtract = "extract";

	public const string CommandAdd = "add";

	public const string CommandDeploy = "deploy";

	public const string CommandCloudDataMigrate = "cloud-migrate";

	public const string CommandCloudDataMigrateStatus = "cloud-migrate-status";

	public const string CommandDataMigrate = "migrate";

	public const string CommandDataValidate = "validate";

	public const string CommandAiConvertStart = "start";

	public const string CommandAiConvertStatus = "status";

	public const string CommandAiConvertCancel = "cancel";

	public const string CommandAiConvertList = "list";

	public const string CommandAiConvertAccept = "accept";

	public const string CommandEtlAiConvertStart = "start";

	public const string CommandEtlAiConvertList = "list";

	public const string CommandEtlAiConvertStatus = "status";

	public const string DefaultAiConvertObjects = "all";

	public const string DefaultEtlTarget = "dbt";

	public const int DefaultMaxRetriesNode = 20;

	public const int DefaultMaxRetriesProject = 500;

	public const string CommandGitEnable = "enable";

	public const string DefaultBaselineBranch = "baseline";

	public const string CommandAddRedshiftConnection = "add-redshift";

	public const string CommandAddSqlServerConnection = "add-sql-server";

	public const string CommandSetDefaultConnection = "set-default";

	public const string CommandListConnection = "list";

	public const string CommandTestConnection = "test";

	public const string CommandStateEnable = "enable";

	public const string CommandStateDisable = "disable";

	public const string CommandStateStatus = "status";

	public const string CommandLicenseInstall = "install";

	public const string BranchTerms = "terms";

	public const string CommandTermsAccept = "accept";

	public const string CommandCreateObjectSelector = "create";

	public const string SourceLanguageParameter = "SourceLanguage";

	public const string EtlReplatformSourcesPathParameter = "EtlReplatformSourcesPath";

	public const string InputRepointingParameter = "InputRepointing";

	public const string ProjectContextPathParameter = "ProjectContextPath";

	public const string UserProvidedSymbolsPathParameter = "UserProvidedSymbolsPath";

	public const string AiSkillsPathParameter = "AiSkillsPath";

	public const string OutputAISkillsParameter = "OutputAISkills";
}
