using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Snowflake.DataMigrator.Core.DbExecutors;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Databases.Abstractions.Models.CloudDataMigration;
using Snowflake.SnowConvert.Databases.Abstractions.Operations;
using Snowflake.SnowConvert.Databases.Core.Operations;
using Snowflake.SnowConvert.Databases.Snowflake.Models;
using Snowflake.SnowConvert.Databases.Snowflake.Spcs;
using Snowflake.SnowConvert.Databases.Utils;
using Snowflake.SnowConvertDesktop.Common.Utils;

namespace Snowflake.SnowConvert.Databases.Snowflake.Operations;

public class SnowflakeCloudDataMigrationOperations(IExecutorProvider executorProvider, ILogger<SnowflakeCloudDataMigrationOperations> logger) : OperationsContext(), ICloudDataMigrationOperations, IOperationsContext
{
	private const int FrequencyForCheckingResourceReadinessInSeconds = 10;

	private const int TimeoutForResourceReadinessInMinutes = 2;

	private const string TableResourceType = "TABLES";

	private const string ViewResourceType = "VIEWS";

	private const string SnowConvertAiDatabaseName = "SNOWCONVERT_AI";

	private const string PublicSchemaName = "PUBLIC";

	private const string DataMigrationSchemaName = "DATA_MIGRATION";

	private const string TaskResultsStageName = "TASK_RESULTS";

	private const string WorkflowsTableName = "WORKFLOW";

	private const string ProgressViewName = "TABLE_PROGRESS";

	private const string DataMigrationServiceName = "DATA_MIGRATION_SERVICE";

	private const string WorkflowInitiatorId = "SnowConvertDesktop";

	private const string DataMigrationWorkflowType = "data-migration";

	private const string DefaultTargetCloudStageName = "snowflake:stage";

	private const string DefaultTargetCloudUrl = "";

	private const string DefaultSchemaVersion = "1.0";

	private const string ServiceSpecTemplate = "spec:\n  containers:\n    - name: {{ container_name | default('orchestrator') }}\n      image: {{ image_name }}\n      env:\n        SNOWFLAKE_WAREHOUSE: {{ snowflake_warehouse }}\n      resources:\n        requests:\n          memory: {{ requests_memory | default('2Gi') }}\n          cpu: {{ requests_cpu | default('0.1') }}";

	private static readonly ImageIdentifier DataMigrationOrchestratorImage = new ImageIdentifier(new SnowflakeIdentifier("SNOWCONVERT_AI", "PUBLIC", "IMAGES"), "data-migration-orchestrator", "latest");

	public async Task<MaybeError<string>> StartDataMigrationServiceIfNeeded(string computePoolName, string? warehouseName)
	{
		logger.LogInformation("Starting Data Migration Service if needed");
		IDbExecutor executor = executorProvider.GetOrCreateExecutorAsync(GetConnectionString());
		MaybeError<string> result = await CreateDatabaseIfNotExists(executor, "SNOWCONVERT_AI");
		if (!result.Ok)
		{
			return result;
		}
		MaybeError<string> result2 = await CreateSchemaIfNeeded(executor, "SNOWCONVERT_AI", "DATA_MIGRATION");
		if (!result2.Ok)
		{
			return result2;
		}
		return await StartDataMigrationService(executor, computePoolName, warehouseName);
	}

	private async Task<MaybeError<string>> StartDataMigrationService(IDbExecutor executor, string computePoolName, string? warehouseName)
	{
		SpcsManager spcsManager = new SpcsManager(executor);
		logger.LogInformation("Starting/resuming Data Migration Service (Compute Pool = {ComputePool}).", computePoolName);
		try
		{
			SnowflakeIdentifier serviceName = new SnowflakeIdentifier("SNOWCONVERT_AI", "DATA_MIGRATION", "DATA_MIGRATION_SERVICE");
			Dictionary<string, object> specificationParameters = new Dictionary<string, object>
			{
				["image_name"] = DataMigrationOrchestratorImage.ImagePath,
				["snowflake_warehouse"] = warehouseName ?? string.Empty
			};
			SpcsOperationResult spcsOperationResult = await spcsManager.CreateService(computePoolName, serviceName, "spec:\n  containers:\n    - name: {{ container_name | default('orchestrator') }}\n      image: {{ image_name }}\n      env:\n        SNOWFLAKE_WAREHOUSE: {{ snowflake_warehouse }}\n      resources:\n        requests:\n          memory: {{ requests_memory | default('2Gi') }}\n          cpu: {{ requests_cpu | default('0.1') }}", specificationParameters, warehouseName, ifNotExists: true);
			if (!spcsOperationResult.Ok)
			{
				string error = "Failed to start Data Migration Service. Error Message: " + spcsOperationResult.Message;
				logger.LogError("Failed to start/resume Data Migration Service. Error Message: {ErrorMessage}", spcsOperationResult.Message);
				return MaybeError<string>.Failure(error);
			}
			logger.LogInformation("Data Migration Service started/resumed successfully. Message: {Message}", spcsOperationResult.Message);
			return MaybeError<string>.NoError();
		}
		catch (Exception ex)
		{
			logger.LogError(ex, "Failed to start Data Migration Service.");
			return MaybeError<string>.Failure("Failed to start/resume Data Migration Service: " + ex.Message);
		}
	}

	public async Task CreateWorkflow(string workflowName, SourceDialect sourcePlatform, CloudDataMigrationConfigDto workflowConfiguration, CancellationToken cancellationToken = default(CancellationToken))
	{
		logger.LogInformation("Creating Data Migration workflow");
		IDbExecutor executor = executorProvider.GetOrCreateExecutorAsync(GetConnectionString());
		await WaitForWorkflowTableToBeReady(executor, cancellationToken);
		string affinity = workflowConfiguration.Affinity;
		string value = workflowConfiguration.SchemaVersion ?? "1.0";
		string value2 = JsonConvert.SerializeObject(workflowConfiguration);
		string sql = $"     INSERT INTO {"SNOWCONVERT_AI"}.{"DATA_MIGRATION"}.{"WORKFLOW"}(\n         NAME,\n         WORKFLOW_TYPE,\n         SOURCE_PLATFORM,\n         TARGET_CLOUD_TYPE,\n         TARGET_CLOUD_STAGE_NAME,\n         TARGET_CLOUD_URL,\n         SCHEMA_VERSION,\n         INITIATOR_ID,\n         CONFIGURATION,\n         AFFINITY\n     )\n     SELECT\n         '{workflowName}',\n         '{"data-migration"}',\n         '{MapSourcePlatformToDataMigrationOrchestratorFormat(sourcePlatform)}',\n         '{"snowflake:stage"}',\n         '@{"SNOWCONVERT_AI"}.{"DATA_MIGRATION"}.{"TASK_RESULTS"}',\n         '{""}',\n         '{value}',\n         '{"SnowConvertDesktop"}',\n         PARSE_JSON('{value2}'),\n         '{affinity}'\n     ;";
		_ = new long?(await executor.ExecuteScalarAsync<long>(sql)) == 0;
	}

	public async Task<DataMigrationWorkflow?> GetWorkflowState(string workflowName)
	{
		List<Dictionary<string, object>> list = await executorProvider.GetOrCreateExecutorAsync(GetConnectionString()).ExecuteQueryAsync("SELECT STATUS FROM SNOWCONVERT_AI.DATA_MIGRATION.WORKFLOW WHERE NAME = ?", new Dictionary<string, object> { ["@workflowName"] = workflowName });
		if (list.Count == 0)
		{
			return null;
		}
		string status = list[0]["STATUS"]?.ToString() ?? string.Empty;
		return new DataMigrationWorkflow(workflowName, status);
	}

	private static Task WaitForWorkflowTableToBeReady(IDbExecutor executor, CancellationToken cancellationToken)
	{
		return WaitForResourceToBeReady(executor, "TABLES", "WORKFLOW", cancellationToken).WaitAsync(TimeSpan.FromMinutes(2L), cancellationToken);
	}

	public Task WaitForProgressViewToBeReady(CancellationToken? cancellationToken = null)
	{
		CancellationToken cancellationToken2 = cancellationToken ?? CancellationToken.None;
		return WaitForResourceToBeReady(executorProvider.GetOrCreateExecutorAsync(GetConnectionString()), "VIEWS", "TABLE_PROGRESS", cancellationToken2).WaitAsync(TimeSpan.FromMinutes(2L), cancellationToken2);
	}

	private static async Task WaitForResourceToBeReady(IDbExecutor executor, string resourceType, string tableName, CancellationToken cancellationToken)
	{
		string query = $"SHOW {resourceType} LIKE '{tableName}' IN SCHEMA {"SNOWCONVERT_AI"}.{"DATA_MIGRATION"}";
		while (!cancellationToken.IsCancellationRequested && (await executor.ExecuteQueryAsync(query)).Count <= 0)
		{
			await Task.Delay(TimeSpan.FromSeconds(10L), cancellationToken);
		}
	}

	public async Task<List<TablePartitionProgress>> GetTablePartitionProgressAsync(string workflowName)
	{
		return (await executorProvider.GetOrCreateExecutorAsync(GetConnectionString()).ExecuteQueryAsync("SELECT\n    TABLE_NAME,\n    HAS_BEEN_PREPROCESSED,\n    TOTAL_PARTITIONS,\n    PARTITIONS_IN_EXTRACTION_PHASE,\n    PARTITIONS_IN_LOADING_PHASE,\n    LOADED_PARTITIONS,\n    FAILED_PARTITIONS,\nFROM SNOWCONVERT_AI.DATA_MIGRATION.TABLE_PROGRESS AS TP\n    LEFT JOIN SNOWCONVERT_AI.DATA_MIGRATION.WORKFLOW AS W ON W.ID =  TP.WORKFLOW_ID\nWHERE W.NAME = ?;", new Dictionary<string, object> { ["@workflowName"] = workflowName })).Select((Dictionary<string, object> row) => new TablePartitionProgress
		{
			TableName = (row["TABLE_NAME"]?.ToString() ?? string.Empty),
			HasBeenPreprocessed = Convert.ToBoolean(row["HAS_BEEN_PREPROCESSED"]),
			TotalPartitions = Convert.ToInt32(row["TOTAL_PARTITIONS"] ?? ((object)0)),
			PartitionsInExtractionPhase = Convert.ToInt32(row["PARTITIONS_IN_EXTRACTION_PHASE"] ?? ((object)0)),
			PartitionsInLoadingPhase = Convert.ToInt32(row["PARTITIONS_IN_LOADING_PHASE"] ?? ((object)0)),
			LoadedPartitions = Convert.ToInt32(row["LOADED_PARTITIONS"] ?? ((object)0)),
			FailedPartitions = Convert.ToInt32(row["FAILED_PARTITIONS"] ?? ((object)0))
		}).ToList();
	}

	private async Task<MaybeError<string>> CreateDatabaseIfNotExists(IDbExecutor executor, string dbName)
	{
		logger.LogInformation("Creating database {DatabaseName}.", dbName);
		string sql = "SHOW DATABASES LIKE '" + dbName + "'";
		if ((await executor.ExecuteQueryAsync(sql)).Count > 0)
		{
			logger.LogInformation("Skipping creation of DATABASE {DatabaseName}, it already exists", dbName);
			return MaybeError<string>.NoError();
		}
		string sql2 = "CREATE DATABASE IF NOT EXISTS " + dbName;
		string text = await executor.ExecuteScalarAsync<string>(sql2);
		if (!SnowflakeMessagesInterpreter.ObjectCreationResultIndicatesSuccess(text))
		{
			logger.LogError("Failed to create database {DatabaseName}.", dbName);
			return MaybeError<string>.Failure("Failed to create database " + dbName + ": " + text);
		}
		logger.LogInformation("Successfully created database {DatabaseName}.", dbName);
		return MaybeError<string>.NoError();
	}

	private async Task<MaybeError<string>> CreateSchemaIfNeeded(IDbExecutor executor, string dbName, string schemaName)
	{
		string qualifiedSchemaName = dbName + "." + schemaName;
		logger.LogInformation("Creating schema {QualifiedSchemaName}.", qualifiedSchemaName);
		string sql = "SHOW SCHEMAS LIKE '" + schemaName + "' IN DATABASE " + dbName;
		if ((await executor.ExecuteQueryAsync(sql)).Count > 0)
		{
			logger.LogInformation("Skipping creation of SCHEMA {QualifiedSchemaName}, it already exists", qualifiedSchemaName);
			return MaybeError<string>.NoError();
		}
		string sql2 = "CREATE SCHEMA IF NOT EXISTS " + qualifiedSchemaName;
		string text = await executor.ExecuteScalarAsync<string>(sql2);
		if (!SnowflakeMessagesInterpreter.ObjectCreationResultIndicatesSuccess(text))
		{
			logger.LogError("Failed to create schema {QualifiedSchemaName}.", qualifiedSchemaName);
			return MaybeError<string>.Failure("Failed to create schema " + qualifiedSchemaName + ": " + text);
		}
		logger.LogInformation("Successfully created schema {QualifiedSchemaName}.", qualifiedSchemaName);
		return MaybeError<string>.NoError();
	}

	private static string MapSourcePlatformToDataMigrationOrchestratorFormat(SourceDialect sourcePlatform)
	{
		if (sourcePlatform == SourceDialect.SqlServer)
		{
			return "sqlserver";
		}
		throw new NotSupportedException($"Data Migration is not supported for {sourcePlatform}.");
	}
}
