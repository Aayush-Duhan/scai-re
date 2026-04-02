using System;
using System.Collections.Generic;
using System.Linq;
using Snowflake.SnowConvert.Cli.Commands;
using Snowflake.SnowConvert.Cli.Commands.AiVerification;
using Snowflake.SnowConvert.Cli.Commands.Code;
using Snowflake.SnowConvert.Cli.Commands.Connection;
using Snowflake.SnowConvert.Cli.Commands.Connection.List;
using Snowflake.SnowConvert.Cli.Commands.Connection.SetDefault;
using Snowflake.SnowConvert.Cli.Commands.Connection.Test;
using Snowflake.SnowConvert.Cli.Commands.Data;
using Snowflake.SnowConvert.Cli.Commands.Data.CloudDataMigration;
using Snowflake.SnowConvert.Cli.Commands.Data.LocalDataMigration;
using Snowflake.SnowConvert.Cli.Commands.EtlVerification;
using Snowflake.SnowConvert.Cli.Commands.Git;
using Snowflake.SnowConvert.Cli.Commands.License;
using Snowflake.SnowConvert.Cli.Commands.Project;
using Snowflake.SnowConvert.Cli.Commands.Selector;
using Snowflake.SnowConvert.Cli.Commands.Terms;
using Snowflake.SnowConvert.Cli.Console.Formatting;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Databases.Abstractions.Models;

namespace Snowflake.SnowConvert.Cli.Infrastructure.Help;

public static class CommandHelpDefinitions
{
	public static void RegisterAllCommandHelp()
	{
		RegisterGlobalHelp();
		RegisterBranchHelp();
		RegisterCommandHelp();
	}

	private static void RegisterGlobalHelp()
	{
		HelpRegistry.RegisterGlobalEntry("init", "Create a new migration project");
		HelpRegistry.RegisterGlobalEntry("project", "View and manage project configuration");
		HelpRegistry.RegisterGlobalEntry("connection", "Manage source database connections");
		HelpRegistry.RegisterGlobalEntry("code", "Manage code migration operations (conversion)");
		HelpRegistry.RegisterGlobalEntry("data", "Manage data migration/validation operations");
		HelpRegistry.RegisterGlobalEntry("git", "Manage Git workflow for iterative conversions");
		HelpRegistry.RegisterGlobalEntry("state", "Manage the state of the code units in the project");
		HelpRegistry.RegisterGlobalEntry("ai-convert", "AI-powered conversion improvement of converted code");
		if (FeatureProtection.IsEnabled(FeatureProtection.Feature.EtlVerification))
		{
			HelpRegistry.RegisterGlobalEntry("etl-ai-convert", "AI-powered verification and fixing of converted ETL (DBT)");
		}
		HelpRegistry.RegisterGlobalEntry("license", "Manage license operations");
		HelpRegistry.RegisterGlobalEntry("object-selector", "Manage object selector operations");
		HelpRegistry.RegisterGlobalEntry("terms", "View and accept terms and conditions");
	}

	private static void RegisterBranchHelp()
	{
		HelpRegistry.RegisterBranch("code", new HelpRegistry.BranchHelpInfo("Manage code migration operations. Convert your source database code (stored procedures, functions, views, and SQL scripts) to Snowflake SQL.", new string[4] { "extract", "convert", "add", "deploy" }));
		HelpRegistry.RegisterBranch("data", new HelpRegistry.BranchHelpInfo("Manage data migration operations. Migrate your data from another system into your Snowflake account.", new string[4] { "migrate", "validate", "cloud-migrate", "cloud-migrate-status" }));
		HelpRegistry.RegisterBranch("project", new HelpRegistry.BranchHelpInfo("View and manage project configuration. Inspect project settings, check status, and manage your migration workspace.", new string[2] { "info", "set-default-connection" }));
		HelpRegistry.RegisterBranch("connection", new HelpRegistry.BranchHelpInfo("Manage source database connections. Add and configure connections to your source databases with support for multiple authentication methods.\n\n[bold]Languages that support source connections:[/]\n" + string.Join("\n", from s in DatabaseCapabilities.SourceDatabaseTypesDisplayString.Split(',')
			select "  • " + s.Trim()), new string[5] { "add-redshift", "add-sql-server", "set-default", "list", "test" }));
		HelpRegistry.RegisterBranch("git", new HelpRegistry.BranchHelpInfo("Manage Git workflow for iterative conversions.", new string[1] { "enable" }));
		HelpRegistry.RegisterBranch("state", new HelpRegistry.BranchHelpInfo("Track database objects through extraction, conversion, and AI code conversion stages. State management records file locations, checksums for change detection, and processing status for each code unit. Enable state management when you need per-object progress tracking or plan to use iterative reconversion workflows.", new string[2] { "enable", "disable" }));
		HelpRegistry.RegisterBranch("ai-convert", new HelpRegistry.BranchHelpInfo("AI-powered code conversion improvement. Analyze converted Snowflake code for functional equivalence, generate regression tests, and fix detected issues.", new string[5] { "start", "status", "cancel", "list", "accept" }));
		if (FeatureProtection.IsEnabled(FeatureProtection.Feature.EtlVerification))
		{
			HelpRegistry.RegisterBranch("etl-ai-convert", new HelpRegistry.BranchHelpInfo("AI-powered verification and fixing of converted ETL packages. Verifies and fixes DBT models that were converted from SSIS or Informatica.", new string[3] { "start", "list", "status" }));
		}
		HelpRegistry.RegisterBranch("license", new HelpRegistry.BranchHelpInfo("Manage license operations for SnowConvert AI. Install offline licenses so the CLI can run conversions without online activation.", new string[1] { "install" }));
		HelpRegistry.RegisterBranch("object-selector", new HelpRegistry.BranchHelpInfo("Manage object selector operations. Generate a selector file from the TopLevelCodeUnits report to filter objects for different operations. The selector can be used by other commands like 'scai data migrate' and 'scai data validate' to only migrate or validate the selected objects.", new string[1] { "create" }));
		HelpRegistry.RegisterBranch("terms", new HelpRegistry.BranchHelpInfo("View and accept terms and conditions. You must accept the terms and conditions before using most CLI commands.\n\nRunning 'scai terms' displays the terms and conditions text.\nRunning 'scai terms accept' displays them and prompts for acceptance.\n\nFor CI/CD or build environments, you can also set the environment variable SCAI_ACCEPT_TERMS=true to automatically accept the terms without running this command.", new string[1] { "accept" }));
	}

	private static void RegisterCommandHelp()
	{
		RegisterCommand(HelpRegistry.BuildCommandPath("code", "extract"), typeof(CodeExtractionSettings), "Extract code from source database", "Extract code from the source database.\n\n" + ConsoleFormatters.Bold("Prerequisites:") + "\n  • A migration project initialized with 'scai init'\n  • Source database connection configured (use 'scai connection add-redshift' or 'scai connection add-sql-server')\n  • Network access to the source database\n\n" + ConsoleFormatters.Bold("Supported languages:") + " " + DatabaseCapabilities.SourceDatabaseTypesDisplayString + "\n\n" + ConsoleFormatters.Bold("Supported object types (by platform):") + "\n" + BuildSupportedObjectTypesHelp() + ConsoleFormatters.Bold("Behavior:") + "\n  • Connects to the configured source database connection\n  • Extracts DDL and writes to " + ConsoleFormatters.Highlight("source/") + " folder\n\n" + ConsoleFormatters.Bold("Output:") + "\n  source/                  Extracted SQL files organized by schema\n    └── <schema>/          One folder per database schema\n        └── <type>/        One folder per object type\n            └── *.sql      DDL files for each object", "code extract [[OPTIONS]]", new(string, string)[3]
		{
			("Extract tables from a schema:", "scai code extract --schema public --object-type TABLE"),
			("Extract tables and views:", "scai code extract --object-type TABLE,VIEW"),
			("Extract from all schemas:", "scai code extract")
		});
		RegisterCommand(HelpRegistry.BuildCommandPath("code", "convert"), typeof(CodeConversionCommandSettings), "Transform source database code to Snowflake SQL", "Transform source database code to Snowflake SQL.\n\n" + ConsoleFormatters.Bold("Prerequisites:") + "\n  • A migration project initialized with 'scai init'\n  • Source code in the 'source/' folder (from 'scai code extract', 'scai code add', or manual copy)\n\n" + ConsoleFormatters.Bold("Behavior:") + "\n  • Reads SQL files from source/ folder\n  • Transforms code to Snowflake-compatible SQL\n  • Writes converted code and reports to converted/ folder\n\n" + ConsoleFormatters.Bold("AI Skills for EWI Resolution [EXPERIMENTAL]:") + "\n  Use --enable-ewi-skills to enable dynamic AI skill generation that resolves EWIs based on migration context.\n  • Provide a path to a folder containing markdown files\n  • Each markdown file should be named after an EWI code (e.g., MSCEWI1234.md)\n  • A dynamic orchestration skill is generated based on the provided EWI skills and migration context under the Output_AI/Skills folder\n" + ConsoleFormatters.Bold("Output:") + "\n  converted/\n    ├── Output/                     Converted Snowflake SQL files\n    │   └── <schema>/               Organized by schema\n    │       └── *.sql               Converted DDL files\n    ├── Reports/\n    │   ├── TopLevelCodeUnits.csv   List of all converted objects\n    │   ├── Issues.csv              Conversion issues/warnings\n    │   └── Summary.html            HTML conversion summary\n    └── Logs/                       Conversion log files", "code convert [[OPTIONS]]", new(string, string)[4]
		{
			("Convert using project defaults:", "scai code convert"),
			("Convert with custom context path:", "scai code convert --context-path /path/to/context"),
			("Convert with AI skills for EWI resolution:", "scai code convert --enable-ewi-skills /path/to/skills"),
			("Show conversion settings:", "scai code convert --help")
		});
		RegisterCommand(HelpRegistry.BuildCommandPath("code", "add"), typeof(AddSettings), "Add source code to project's Source folder", "Add source code from an input path to the project's Source folder.\n\n" + ConsoleFormatters.Bold("Prerequisites:") + "\n  • A migration project initialized with 'scai init'\n  • " + ConsoleFormatters.Highlight("source/") + " folder must be empty\n  • Input path must contain valid SQL source files\n\n" + ConsoleFormatters.Bold("Behavior:") + "\n  • Copies all files and directories from input path to source/\n  • Preserves directory structure from the input\n\n" + ConsoleFormatters.Bold("Output:") + "\n  source/                  Source files copied from input path", "code add -i <INPUT_PATH>", new(string, string)[2]
		{
			("Add source code to project:", "scai code add -i /path/to/source/code"),
			("Add code using full option name:", "scai code add --input-path ./my-sql-scripts")
		});
		RegisterCommand(HelpRegistry.BuildCommandPath("code", "deploy"), typeof(CodeDeployCommandSettings), "Deploy converted code to Snowflake", "Deploy converted SQL code to Snowflake.\n\n" + ConsoleFormatters.Bold("Prerequisites:") + "\n  • Converted code in 'converted/Output/' (from 'scai code convert')\n  • Snowflake connection configured (set with 'scai init -c' or project settings)\n  • Appropriate Snowflake privileges (CREATE TABLE, CREATE VIEW, etc.)\n\n" + ConsoleFormatters.Bold("Behavior:") + "\n  • Executes successfully converted objects (tables, views, procedures, functions)\n  • Uses Snowflake connection from connections.toml, config.toml, or project default\n\n" + ConsoleFormatters.Bold("Output:") + "\n  Console output shows deployment progress and results for each object\n  Objects are created in the target Snowflake database/schema", "code deploy [[OPTIONS]]", new(string, string)[3]
		{
			("Deploy using default connection:", "scai code deploy"),
			("Deploy all objects:", "scai code deploy --all"),
			("Deploy with specific connection:", "scai code deploy --connection my-snowflake")
		});
		RegisterCommand(HelpRegistry.BuildCommandPath("data", "migrate"), typeof(LocalDataMigrationSettings), "Migrate data to your Snowflake account", "Migrate data from the source system into a Snowflake account.\n\n" + ConsoleFormatters.Bold("Prerequisites:") + "\n  • Code converted with 'scai code convert' (generates TopLevelCodeUnits report)\n  • Code deployed with 'scai code deploy' (creates target tables in Snowflake)\n  • Source database connection configured\n  • Snowflake connection configured with INSERT privileges\n  • If using --selector: A selector file (create with 'scai object-selector create')\n  • In case of Redshift, you will need to set up a S3 Bucket, a Snowflake Storage Integration \n    and a Snowflake External Stage to use as the staging area for the data migration.\n    You can find more information about how to set up these resources here:\n    " + ConsoleFormatters.Hyperlink("https://docs.snowflake.com/en/migrations/snowconvert-docs/general/user-guide/data-migration", "https://docs.snowflake.com/en/migrations/snowconvert-docs/general/user-guide/data-migration") + " \n\n" + ConsoleFormatters.Bold("Behavior:") + "\n  • Reads data from source database tables\n  • Writes data to corresponding Snowflake tables\n  • Uses TopLevelCodeUnits report to identify tables to migrate\n\n" + ConsoleFormatters.Bold("Output:") + "\n  Console output shows migration progress per table\n  Data is inserted into target Snowflake tables", "data migrate [[--source-connection <SOURCE_CONNECTION>]] [[--target-connection <TARGET_CONNECTION>]] [[--selector <SELECTOR>]]", new(string, string)[2]
		{
			("Migrate all tables:", "scai data migrate --source-connection my-redshift --target-connection my-snowflake"),
			("Migrate selected tables:", "scai data migrate --source-connection my-redshift --target-connection my-snowflake --selector my-selector.yml")
		});
		RegisterCommand(HelpRegistry.BuildCommandPath("data", "cloud-migrate"), typeof(CloudDataMigrateCommandSettings), "Migrate data to your Snowflake account (Cloud)", "Migrate data from the source system into a Snowflake account using cloud infrastructure.\n\n" + ConsoleFormatters.Bold("Prerequisites:") + "\n  • Data migration configuration file (JSON format)\n  • Snowflake compute pool created and accessible\n  • Snowflake connection with appropriate privileges\n\n" + ConsoleFormatters.Bold("Behavior:") + "\n  • Creates a cloud data migration workflow in Snowflake\n  • By default, returns immediately after creating the workflow\n  • Use --watch to wait for the workflow to complete\n\n" + ConsoleFormatters.Bold("Output:") + "\n  Returns a WORKFLOW_ID for tracking progress\n", "data cloud-migrate --config <DATA_MIGRATION_CONFIG_PATH> --compute-pool <COMPUTE_POOL> --connection <SNOWFLAKE_CONNECTION> [[OPTIONS]]", new(string, string)[2]
		{
			("Start migration (returns immediately):", "scai data cloud-migrate --config my-data-migration-config.json --compute-pool MY_COMPUTE_POOL --connection my-snowflake"),
			("Start and wait for completion:", "scai data cloud-migrate --config my-data-migration-config.json --compute-pool MY_COMPUTE_POOL --connection my-snowflake --watch")
		}, FeatureProtection.Feature.CloudDataMigration);
		RegisterCommand(HelpRegistry.BuildCommandPath("data", "cloud-migrate-status"), typeof(CloudDataMigrationStatusSettings), "Check status of a data migration workflow (Cloud)", "Check the status of a Cloud Data Migration workflow.\n\n" + ConsoleFormatters.Bold("Prerequisites:") + "\n  • A workflow started with 'scai data cloud-migrate'\n  • Snowflake connection with access to the workflow\n\n" + ConsoleFormatters.Bold("Progress Tracking:") + "\n  • Tables Preprocessed: Shows how many tables have had partitions generated\n  • Partitions Processed: Shows how many partitions have been migrated via COPY INTO\n  • Note: Total partitions may increase as more tables are preprocessed\n\n" + ConsoleFormatters.Bold("Output:") + "\n  Progress bars for table preprocessing and partition processing\n  Error details if workflow failed", "data cloud-migrate-status [[WORKFLOW_ID]] [[OPTIONS]]", new(string, string)[3]
		{
			("Check workflow status:", "scai data cloud-migrate-status DATA_MIGRATION_WORKFLOW_xxx"),
			("Watch workflow progress:", "scai data cloud-migrate-status DATA_MIGRATION_WORKFLOW_xxx --watch"),
			("Watch with custom interval:", "scai data cloud-migrate-status --watch --poll-interval 10")
		}, FeatureProtection.Feature.CloudDataMigration);
		RegisterCommand(HelpRegistry.BuildCommandPath("data", "validate"), typeof(LocalDataValidationCommandSettings), "Compare migrated data against source tables", "Compare data between source and Snowflake to verify data integrity.\n\n" + ConsoleFormatters.Bold("Prerequisites:") + "\n  • Source database connection configured\n  • Snowflake connection configured\n  • Tables must exist in both source and target databases\n\n" + ConsoleFormatters.Bold("Behavior:") + "\n  • Compares row counts between source and target\n  • Validates schema compatibility\n  • Generates detailed validation reports\n\n" + ConsoleFormatters.Bold("Output:") + "\n  results/data-validation/run-YYYY-MM-DD-HH-mm-ss/\n    ├── *_data_validation_report.csv   Main validation results\n    ├── *_data_validation_report.html  HTML report for review\n    └── logs/                          Detailed execution logs\n\n" + ConsoleFormatters.Bold("Table selection:") + "\n  • If --selector is provided, validates tables from the selector file\n  • If --selector is not provided, validates all tables from TopLevelCodeUnits report\n  • Tables should exist in both source and target databases\n\n" + ConsoleFormatters.Bold("Name mappings:") + "\n  Use --db-mapping and --schema-mapping when names differ between source and target", "data validate [[OPTIONS]]", new(string, string)[5]
		{
			("Validate all tables from report:", "scai data validate"),
			("Validate with selector file:", "scai data validate --selector my-tables.yml"),
			("With target database:", "scai data validate --target-database PROD_DB"),
			("With name mappings:", "scai data validate --db-mapping \"sourcedb:TARGETDB\" --schema-mapping \"dbo:PUBLIC\""),
			("With explicit connections:", "scai data validate --source-connection my-sqlserver --target-connection my-snowflake")
		});
		RegisterCommand(HelpRegistry.BuildCommandPath("ai-convert", "start"), typeof(AiVerificationStartSettings), "Start AI-powered code conversion on converted code", "Start AI-powered code conversion on converted code.\n\n" + ConsoleFormatters.Bold("Prerequisites:") + "\n  • Code converted with 'scai code convert' (generates TopLevelCodeUnits report)\n  • Snowflake connection configured with 'snow connection add'\n  • CREATE MIGRATION privilege granted on the Snowflake account\n  • A warehouse configured in the Snowflake connection\n  • Must accept AI disclaimers (interactive prompt or -y flag)\n\n" + ConsoleFormatters.Bold("Behavior:") + "\n  • Uploads converted code to Snowflake for AI analysis\n  • Analyzes code for functional equivalence issues\n  • Generates regression tests and improved code\n  • By default, returns immediately after job starts (use -w to wait)\n\n" + ConsoleFormatters.Bold("Testing Modes:") + "\n  • Default: Tests converted code on Snowflake only\n  • Source system verification: Also runs tests against source database (requires instructions file)\n\n" + ConsoleFormatters.Bold("Output:") + "\n  ai-converted/\n    └── JOB_<timestamp>_<id>/\n        ├── fixed/           AI-improved SQL files by object type/schema\n        └── tests_sql/       Generated regression tests by database/schema", "ai-convert start [[OPTIONS]]", new(string, string)[5]
		{
			("Start AI code conversion:", "scai ai-convert start"),
			("Start and wait for completion:", "scai ai-convert start -w"),
			("Convert specific objects:", "scai ai-convert start -o PROC1,PROC2"),
			("Non-interactive (CI/CD):", "scai ai-convert start -y -w"),
			("Source system verification:", "scai ai-convert start -i config/instructions.yml")
		});
		RegisterCommand(HelpRegistry.BuildCommandPath("ai-convert", "status"), typeof(AiVerificationStatusSettings), "Check status of an AI code conversion job", "Check the status of an AI code conversion job.\n\n" + ConsoleFormatters.Bold("Prerequisites:") + "\n  • A job started with 'scai ai-convert start'\n  • Snowflake connection (uses job's connection if --connection not specified)\n\n" + ConsoleFormatters.Bold("Behavior:") + "\n  • Fetches current status from Snowflake\n  • If no job ID is provided, checks the last started job\n  • Downloads results when job completes\n  • Use -w to wait for job completion and download results\n\n" + ConsoleFormatters.Bold("Output:") + "\n  ai-converted/\n    └── JOB_<timestamp>_<id>/\n        ├── fixed/           AI-improved SQL files by object type/schema\n        └── tests_sql/       Generated regression tests by database/schema", "ai-convert status [[JOB_ID]] [[OPTIONS]]", new(string, string)[4]
		{
			("Check last job status:", "scai ai-convert status"),
			("Check specific job:", "scai ai-convert status JOB_20260112041123_XYZ"),
			("Wait and download results:", "scai ai-convert status -w"),
			("Use different connection:", "scai ai-convert status -c other-snowflake")
		});
		RegisterCommand(HelpRegistry.BuildCommandPath("ai-convert", "cancel"), typeof(AiVerificationCancelSettings), "Cancel a running AI code conversion job", "Cancel a running AI code conversion job.\n\n" + ConsoleFormatters.Bold("Prerequisites:") + "\n  • A running job started with 'scai ai-convert start'\n  • Snowflake connection (uses job's connection if --connection not specified)\n\n" + ConsoleFormatters.Bold("Behavior:") + "\n  • Sends a cancellation request to Snowflake\n  • If no job ID is provided, cancels the last started job\n  • Cancellation may take a few moments to complete on the server\n\n" + ConsoleFormatters.Bold("Output:") + "\n  Confirmation message with the cancelled job ID", "ai-convert cancel [[JOB_ID]] [[OPTIONS]]", new(string, string)[3]
		{
			("Cancel last job:", "scai ai-convert cancel"),
			("Cancel specific job:", "scai ai-convert cancel JOB_20260112041123_XYZ"),
			("Use different connection:", "scai ai-convert cancel -c other-snowflake")
		});
		RegisterCommand(HelpRegistry.BuildCommandPath("ai-convert", "list"), typeof(AiVerificationListSettings), "List AI code conversion jobs for this project", "List AI code conversion jobs for the current project.\n\n" + ConsoleFormatters.Bold("Prerequisites:") + "\n  • A migration project initialized with 'scai init'\n  • Snowflake connection for refreshing job status\n\n" + ConsoleFormatters.Bold("Behavior:") + "\n  • Displays a table of all AI code conversion jobs started in this project\n  • Automatically refreshes the status of the latest job from Snowflake\n\n" + ConsoleFormatters.Bold("Output:") + "\n  Table with columns:\n    Job ID        Unique identifier\n    Status        PENDING | IN_PROGRESS | FINISHED | FAILED | CANCELLED\n    Start Time    When the job was started\n    Duration      How long the job ran\n    Objects       Number of code units processed", "ai-convert list [[OPTIONS]]", new(string, string)[3]
		{
			("List recent jobs:", "scai ai-convert list"),
			("Show all jobs:", "scai ai-convert list --all"),
			("Refresh with different connection:", "scai ai-convert list -c other-snowflake")
		});
		RegisterCommand(HelpRegistry.BuildCommandPath("ai-convert", "accept"), typeof(AiVerificationAcceptSettings), "Review and accept AI-suggested fixes", "Review, compare, and accept AI-suggested fixes from a completed verification job.\n\n" + ConsoleFormatters.Bold("Prerequisites:") + "\n  • A completed AI code conversion job. Run " + ConsoleFormatters.Highlight("scai ai-convert start") + " first.\n  • If using --selector: A selector file with objects to process.\n\n" + ConsoleFormatters.Bold("Modes:") + "\n  • --summary: Preview affected code units without making changes (default)\n  • --interactive (-i): Review each code unit with accept/verify/diff options\n  • --all: Accept all AI-suggested fixes without prompting\n\n" + ConsoleFormatters.Bold("Options:") + "\n  • --json: Output results in JSON format (works with --summary)\n  • --selector (-o): Filter objects using a selector file\n\n" + ConsoleFormatters.Bold("Behavior:") + "\n  • Fetches job results from Snowflake (or uses cached local results)\n  • Filters for code units with status SUGGESTED_FIXES_WITH_AI\n  • Accept: Overwrites the converted file with AI-fixed code\n  • Verify: Marks as verified (when you applied changes manually)\n  • Diff: Opens a diff tool to compare original and AI-fixed code\n\n" + ConsoleFormatters.Bold("Interactive actions:") + "\n" + InteractiveChoiceExtensions.GetHelpText(), "ai-convert accept [[JOB_ID]] [[OPTIONS]]", new(string, string)[5]
		{
			("Interactive review:", "scai ai-convert accept -i"),
			("Accept all fixes:", "scai ai-convert accept --all"),
			("Accept from selector:", "scai ai-convert accept --all -o selector.yml"),
			("Preview changes:", "scai ai-convert accept --summary"),
			("JSON for automation:", "scai ai-convert accept --summary --json")
		});
		RegisterCommand(HelpRegistry.BuildCommandPath("etl-ai-convert", "start"), typeof(EtlVerificationStartSettings), "Start AI verification and fixing for converted ETL packages (DBT)", "Start AI-powered verification and fixing of converted ETL packages (DBT models). Verifies and fixes DBT models that were converted from SSIS or Informatica.\n\n" + ConsoleFormatters.Bold("Prerequisites:") + "\n  • Run code conversion with --etl-replatform-sources-path flag first\n  • Ensure converted ETL code exists in converted/Output/SnowConvert/ETL/\n  • Provide Snowflake connection with -c flag\n\n" + ConsoleFormatters.Bold("Supported transformations:") + "\n  • SSIS to DBT\n  • Informatica to DBT", "etl-ai-convert start --target dbt -c <CONNECTION> [[OPTIONS]]", new(string, string)[5]
		{
			("Start DBT verification:", "scai etl-ai-convert start --target dbt -c my_connection"),
			("Start and watch progress:", "scai etl-ai-convert start --target dbt -c my_connection -w"),
			("Accept disclaimers non-interactively:", "scai etl-ai-convert start --target dbt -c my_connection -y"),
			("Override ETL source path:", "scai etl-ai-convert start --target dbt -c my_connection -e /path/to/SSIS"),
			("Custom retry configuration:", "scai etl-ai-convert start --target dbt -c my_connection --max-retries-node 30 --max-retries-project 1000")
		});
		RegisterCommand(HelpRegistry.BuildCommandPath("etl-ai-convert", "list"), typeof(EtlVerificationListSettings), "List ETL verification jobs for this project", "List ETL verification jobs for the current project. Shows recent ETL verification jobs with their status, start time, and duration.\n\n" + ConsoleFormatters.Bold("Job filtering:") + "\n  • By default, displays the 10 most recent jobs\n  • Use --limit to control number of jobs shown\n  • Use --all to show all jobs without limit\n\n" + ConsoleFormatters.Bold("Status synchronization:") + "\n  • Automatically checks Snowflake for updates to the last job if it's still running", "etl-ai-convert list [[OPTIONS]]", new(string, string)[3]
		{
			("List recent jobs:", "scai etl-ai-convert list"),
			("Show all jobs:", "scai etl-ai-convert list --all"),
			("Limit to 5 jobs:", "scai etl-ai-convert list --limit 5")
		});
		RegisterCommand(HelpRegistry.BuildCommandPath("etl-ai-convert", "status"), typeof(EtlVerificationStatusSettings), "Check status of an ETL verification job", "Check the status of an ETL verification job. Downloads results from Snowflake stage when job is complete.\n\n" + ConsoleFormatters.Bold("Behavior:") + "\n  • If JOB_ID is omitted, checks status of the last started job\n  • Downloads all output files (stats.json, result.json, SQL files, diff reports)\n  • Use --watch to monitor job progress until completion", "etl-ai-convert status [[JOB_ID]] [[OPTIONS]]", new(string, string)[3]
		{
			("Check last job:", "scai etl-ai-convert status -c my_connection"),
			("Check specific job:", "scai etl-ai-convert status JOB_20260120212124_PP6MHZH3 -c my_connection"),
			("Watch until complete:", "scai etl-ai-convert status -c my_connection --watch")
		});
		RegisterCommand("init", typeof(ProjectInitSettings), "Create a new migration project", "Create a new migration project in the specified directory (or current directory if PATH is omitted). A project is required to perform all other SnowConvert AI operations.\n\n" + ConsoleFormatters.Bold("Prerequisites:") + "\n  • Target directory must not contain an existing project\n  • Valid source language must be specified\n\n" + ConsoleFormatters.Bold("Output - Folder structure created:") + "\n" + ConsoleFormatters.Highlight("├── .scai/") + "           " + ConsoleFormatters.Dim("Project configuration") + "\n" + ConsoleFormatters.Highlight("│   └── config/") + "      " + ConsoleFormatters.Dim("project.yml and local settings") + "\n" + ConsoleFormatters.Highlight("├── source/") + "          " + ConsoleFormatters.Dim("Place your source code here") + "\n" + ConsoleFormatters.Highlight("└── converted/") + "       " + ConsoleFormatters.Dim("Converted code, reports, and logs") + "\n\n" + ConsoleFormatters.Bold("Supported languages:") + "\n  E2E experience (extract + convert + deploy): " + DatabaseCapabilities.SourceDatabaseTypesDisplayString + "\n  Conversion + deploy only: Oracle, Teradata, BigQuery, Databricks, Greenplum, Sybase, Postgresql, Netezza, Spark, Vertica, Hive, Db2", "init [[PATH]] -l <LANGUAGE> [[-n <NAME>]] [[-i <INPUT_PATH>]] [[-c <CONNECTION>]]", new(string, string)[4]
		{
			("Create a project in a new folder (recommended):", "scai init my-project -l Teradata"),
			("Create a project in the current directory:", "scai init -l Teradata"),
			("Create project with source code:", "scai init my-project -l Oracle -i /path/to/code"),
			("Create project with a specific connection:", "scai init my-project -l Oracle -c my-snowflake-conn")
		});
		RegisterCommand(HelpRegistry.BuildCommandPath("project", "info"), typeof(ProjectInfoSettings), "Display project details", "Display project details including name, source language, and status.\n\n" + ConsoleFormatters.Bold("Prerequisites:") + "\n  • Must be run from within a migration project directory\n\n" + ConsoleFormatters.Bold("Output:") + "\n  Project Name:        Name of the migration project\n  Project ID:          Unique identifier (GUID)\n  Source Language:     Source database dialect (e.g., Teradata, Oracle)\n  Snowflake Connection: Default connection name (if configured)\n  Project Root:        Absolute path to project directory\n  State Management:    Enabled/Disabled", "project info", new(string, string)[1] { ("Show current project details:", "scai project info") });
		RegisterCommand(HelpRegistry.BuildCommandPath("connection", "add-redshift"), typeof(AddRedshiftConnectionSettings), "Add a new Redshift source database connection", "Add a new Redshift source database connection.\n\n" + ConsoleFormatters.Bold("Prerequisites:") + "\n  • Network access to the Redshift cluster/serverless endpoint\n  • For IAM auth: AWS credentials configured (AWS CLI or environment variables)\n  • For standard auth: Username and password\n\n" + ConsoleFormatters.Bold("Authentication methods:") + "\n  • " + ConsoleFormatters.Highlight("IAM Serverless") + ": AWS IAM with Redshift Serverless\n  • " + ConsoleFormatters.Highlight("IAM Provisioned") + ": AWS IAM with Provisioned Cluster\n  • " + ConsoleFormatters.Highlight("Standard") + ": Username/password authentication\n\n" + ConsoleFormatters.Bold("Operation modes:") + "\n  • " + ConsoleFormatters.Highlight("Interactive") + ": Prompts for all required information (recommended)\n  • " + ConsoleFormatters.Highlight("Inline") + ": Use command-line options for automation/CI\n\n" + ConsoleFormatters.Bold("Output:") + "\n  Connection saved to ~/.snowflake/connections.toml (or project-local)", "connection add-redshift [[OPTIONS]]", new(string, string)[2]
		{
			("Add connection interactively (recommended):", "scai connection add-redshift"),
			("IAM Serverless (inline):", "scai connection add-redshift --connection my-redshift --auth iam-serverless --workgroup my-workgroup --database mydb --region us-east-1")
		});
		RegisterCommand(HelpRegistry.BuildCommandPath("connection", "add-sql-server"), typeof(AddSqlServerConnectionSettings), "Add a new SQL Server source database connection", "Add a new SQL Server source database connection.\n\n" + ConsoleFormatters.Bold("Prerequisites:") + "\n  • Network access to the SQL Server instance\n  • For Windows auth: Valid domain credentials\n  • For standard auth: SQL Server username and password\n\n" + ConsoleFormatters.Bold("Authentication methods:") + "\n  • " + ConsoleFormatters.Highlight("Windows") + ": Windows Authentication (Integrated Security)\n  • " + ConsoleFormatters.Highlight("Standard") + ": SQL Server Authentication (username/password)\n\n" + ConsoleFormatters.Bold("Operation modes:") + "\n  • " + ConsoleFormatters.Highlight("Interactive") + ": Prompts for all required information (recommended)\n  • " + ConsoleFormatters.Highlight("Inline") + ": Use command-line options for automation/CI\n\n" + ConsoleFormatters.Bold("Output:") + "\n  Connection saved to ~/.snowflake/connections.toml (or project-local)", "connection add-sql-server [[OPTIONS]]", new(string, string)[3]
		{
			("Add connection interactively (recommended):", "scai connection add-sql-server"),
			("Windows Authentication:", "scai connection add-sql-server --connection my-sqlserver --auth windows --server-url localhost --database mydb"),
			("Standard Authentication:", "scai connection add-sql-server --connection my-sqlserver --auth standard --server-url localhost --database mydb --username sa")
		});
		RegisterCommand(HelpRegistry.BuildCommandPath("connection", "set-default"), typeof(SetDefaultConnectionSettings), "Set default connection for source database", "Set the default source connection for a database type.\n\n" + ConsoleFormatters.Bold("Prerequisites:") + "\n  • Connection already added with 'scai connection add-redshift' or 'scai connection add-sql-server'\n\n" + ConsoleFormatters.Bold("Behavior:") + "\n  • Marks a configured connection as the default for extraction and validation\n  • Default connection is used when no --connection option is specified\n\n" + ConsoleFormatters.Bold("Supported database types:") + "\n  • SqlServer, Redshift", "connection set-default -l <LANGUAGE> --connection <CONNECTION>", new(string, string)[2]
		{
			("Set default Redshift connection:", "scai connection set-default -l redshift --connection prod"),
			("Set default SQL Server connection:", "scai connection set-default -l sqlserver --connection dev")
		});
		RegisterCommand(HelpRegistry.BuildCommandPath("project", "set-default-connection"), typeof(ProjectSetDefaultConnectionSettings), "Set default Snowflake connection for project", "Set the default Snowflake connection for the current project.\n\n" + ConsoleFormatters.Bold("Prerequisites:") + "\n  • A migration project initialized with 'scai init'\n  • Snowflake connection available in connections.toml or config.toml\n\n" + ConsoleFormatters.Bold("Behavior:") + "\n  • Validates the connection exists and works before saving\n  • Saves the connection name in project.yml\n  • All project commands will use this connection by default\n\n" + ConsoleFormatters.Bold("Connection precedence (highest to lowest):") + "\n  1. -c/--connection option (per-command override)\n  2. Project connection (set by this command)\n  3. Default TOML connection", "project set-default-connection -c <CONNECTION>", new(string, string)[2]
		{
			("Set project default connection:", "scai project set-default-connection -c my-snowflake"),
			("Change to production connection:", "scai project set-default-connection -c prod-snowflake")
		});
		RegisterCommand(HelpRegistry.BuildCommandPath("connection", "list"), typeof(ListConnectionSettings), "List connections for a given source database", "List connections for a given source database.\n\n" + ConsoleFormatters.Bold("Supported languages:") + "\n" + string.Join("\n", from s in DatabaseCapabilities.SourceDatabaseTypesDisplayString.Split(',')
			select "  • " + s.Trim()) + "\n\n" + ConsoleFormatters.Bold("Output:") + "\n  Table with columns:\n    Name        Connection name\n    Default     Whether this is the default connection\n    Host        Server hostname/endpoint\n    Database    Database name", "connection list -l <LANGUAGE>", new(string, string)[2]
		{
			("List Redshift connections:", "scai connection list -l redshift"),
			("List SQL Server connections:", "scai connection list -l sqlserver")
		});
		RegisterCommand(HelpRegistry.BuildCommandPath("connection", "test"), typeof(TestConnectionSettings), "Test a source connection", "Test a source database connection.\n\n" + ConsoleFormatters.Bold("Prerequisites:") + "\n  • Connection already configured\n  • Network access to the database\n\n" + ConsoleFormatters.Bold("Behavior:") + "\n  • Attempts to connect to the database\n  • Verifies credentials and network connectivity\n  • Reports connection success or failure details\n\n" + ConsoleFormatters.Bold("Supported languages:") + "\n" + string.Join("\n", from s in DatabaseCapabilities.SourceDatabaseTypesDisplayString.Split(',')
			select "  • " + s.Trim()) + "\n\n" + ConsoleFormatters.Bold("Output:") + "\n  Success: 'Connection successful' with connection details\n  Failure: Error message with troubleshooting hints", "connection test -l <LANGUAGE> -c <CONNECTION>", new(string, string)[2]
		{
			("Test SQL Server connection:", "scai connection test -l sqlserver -c my-sqlserver"),
			("Test Redshift connection:", "scai connection test -l redshift -c my-redshift")
		});
		RegisterCommand(HelpRegistry.BuildCommandPath("git", "enable"), typeof(GitEnableSettings), "Enable Git workflow for iterative conversions", "Enable Git workflow for iterative conversions.\n\n" + ConsoleFormatters.Bold("Prerequisites:") + "\n  • A migration project initialized with 'scai init'\n  • Git installed on the system\n\n" + ConsoleFormatters.Bold("Behavior:") + "\n  • Initializes Git repository in project root (if not exists)\n  • Creates .gitignore for migration projects\n  • Commits the current project state\n  • Creates baseline branch for tracking vendor changes\n\n" + ConsoleFormatters.Bold("Use case:") + "\n  Git workflow enables iterative conversions where you can:\n  • Track changes between conversion runs\n  • Merge vendor updates with your customizations\n  • Maintain a clean history of migration progress", "git enable", new(string, string)[2]
		{
			("Enable git workflow:", "scai git enable"),
			("Enable with custom baseline branch:", "scai git enable --baseline-branch vendor")
		});
		RegisterCommand(HelpRegistry.BuildCommandPath("state", "enable"), typeof(EmptySettings), "[EXPERIMENTAL] Enable state management for the project", "Enable state management for the project.\n\n" + ConsoleFormatters.Bold("Prerequisites:") + "\n  • A migration project initialized with 'scai init'\n\n" + ConsoleFormatters.Bold("Behavior:") + "\n  • Enables per-object state tracking in the project\n  • Records file locations, checksums, and processing status\n  • Enables incremental/selective reconversion workflows\n\n" + ConsoleFormatters.Bold("Use case:") + "\n  State management is useful for:\n  • Large projects where you want to track progress per object\n  • Iterative workflows where you reconvert changed files only\n  • Change detection between extraction/conversion runs", "state enable", new(string, string)[1] { ("Enable state management:", "scai state enable") });
		RegisterCommand(HelpRegistry.BuildCommandPath("state", "disable"), typeof(EmptySettings), "[EXPERIMENTAL] Disable state management for the project", "Disable state management for the project.\n\n" + ConsoleFormatters.Bold("Prerequisites:") + "\n  • A migration project with state management enabled\n\n" + ConsoleFormatters.Bold("Behavior:") + "\n  • Disables state tracking for the project\n  • Existing state data is preserved but not updated", "state disable", new(string, string)[1] { ("Disable state management:", "scai state disable") });
		RegisterCommand(HelpRegistry.BuildCommandPath("license", "install"), typeof(InstallLicenseSettings), "Install an offline license through a path", "Install an offline license for running conversions without online activation.\n\n" + ConsoleFormatters.Bold("Prerequisites:") + "\n  • A valid offline license file (.lic) from Snowflake\n\n" + ConsoleFormatters.Bold("Use case:") + "\n  Offline licenses are needed when:\n  • Running in air-gapped environments without internet\n  • CI/CD pipelines that can't use online activation\n  • Environments with restricted network access\n\n" + ConsoleFormatters.Bold("Behavior:") + "\n  • Validates the license file\n  • Installs it for use by conversion commands", "license install --path <LICENSE_PATH>", new(string, string)[1] { ("Install license:", "scai license install --path /path/to/license.lic") });
		RegisterCommand(HelpRegistry.BuildCommandPath("object-selector", "create"), typeof(ObjectSelectorSettings), "Create a selector file from the TopLevelCodeUnits report", "Create a selector file to filter objects for data migration.\n\n" + ConsoleFormatters.Bold("Prerequisites:") + "\n  • Code converted with 'scai code convert' (generates TopLevelCodeUnits report)\n\n" + ConsoleFormatters.Bold("Behavior:") + "\n  • Reads the TopLevelCodeUnits report from conversion\n  • Creates a YAML selector file for filtering objects\n  • Allows filtering by database, schema, and object type\n\n" + ConsoleFormatters.Bold("Output:") + "\n  selector.yml file with structure:\n    objects:\n      - code_unit_id: <database>.<schema>.<name>\n        type: TABLE | VIEW | PROCEDURE | ...\n        source: { database, schema, name }\n        target: { database, schema, name }", "object-selector create [[OPTIONS]]", new(string, string)[2]
		{
			("Create selector file:", "scai object-selector create"),
			("Create with custom output path:", "scai object-selector create -o custom-selector.yml")
		});
		RegisterCommand("terms", typeof(TermsShowSettings), "Display terms and conditions", "Display the terms and conditions text without prompting for acceptance.\n\n" + ConsoleFormatters.Bold("Behavior:") + "\n  • Displays the full terms and conditions text\n  • Does not prompt for acceptance\n\n" + ConsoleFormatters.Bold("Note:") + "\n  To accept the terms, use 'scai terms accept' instead.", "terms", new(string, string)[1] { ("View terms and conditions:", "scai terms") });
		RegisterCommand(HelpRegistry.BuildCommandPath("terms", "accept"), typeof(TermsAcceptSettings), "Display and accept terms and conditions", "Display terms and conditions and prompt for acceptance.\n\n" + ConsoleFormatters.Bold("Behavior:") + "\n  • Displays the full terms and conditions text\n  • Prompts for interactive acceptance\n  • Records acceptance locally for future CLI sessions\n\n" + ConsoleFormatters.Bold("CI/CD environments:") + "\n  For non-interactive environments, set the environment variable:\n  " + ConsoleFormatters.Highlight("SCAI_ACCEPT_TERMS=true") + "\n\n" + ConsoleFormatters.Bold("Note:") + "\n  Most CLI commands require terms and conditions acceptance before they can run.", "terms accept", new(string, string)[2]
		{
			("Accept terms interactively:", "scai terms accept"),
			("Accept via environment variable (CI/CD):", "export SCAI_ACCEPT_TERMS=true")
		});
	}

	private static void RegisterCommand(string commandPath, Type settingsType, string briefDescription, string description, string usage, (string Description, string Command)[] examples, FeatureProtection.Feature? featureProtection = null)
	{
		HelpRegistry.RegisterCommand(commandPath, new HelpRegistry.CommandHelpInfo(description, briefDescription, usage, examples, settingsType));
	}

	private static string BuildSupportedObjectTypesHelp()
	{
		List<string> list = new List<string>();
		foreach (DbType sourceDatabaseType in DatabaseCapabilities.SourceDatabaseTypes)
		{
			List<string> values = DatabaseCapabilities.GetSupportedObjectTypes(sourceDatabaseType).Select(FormatObjectTypeName).ToList();
			list.Add($"  {sourceDatabaseType,-12} {string.Join(", ", values)}");
		}
		return string.Join("\n", list) + "\n\n";
	}

	private static string FormatObjectTypeName(TopLevelObjectType type)
	{
		return type switch
		{
			TopLevelObjectType.MaterializedView => "MATERIALIZED_VIEW", 
			TopLevelObjectType.TableType => "TABLE_TYPE", 
			TopLevelObjectType.UdfHelper => "UDF_HELPER", 
			_ => type.ToString().ToUpperInvariant(), 
		};
	}
}
