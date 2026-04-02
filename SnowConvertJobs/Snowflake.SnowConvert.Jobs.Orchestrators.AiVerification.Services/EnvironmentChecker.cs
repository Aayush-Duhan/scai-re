using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.Data.Client;
using Snowflake.DataMigrator.Core.DbExecutors;
using Snowflake.SnowConvert.Databases.Snowflake.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Constants;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Results;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Services.Interfaces;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Utils;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Services;

public class EnvironmentChecker(IDbExecutor executor, ILogger? logger = null) : IEnvironmentChecker
{
	public async Task<PartialOrchestrationResult> CheckEnvironmentAsync()
	{
		_ = 2;
		try
		{
			PartialOrchestrationResult partialOrchestrationResult = await CreateDatabaseIfNeeded(executor, logger);
			if (!partialOrchestrationResult.Ok)
			{
				return partialOrchestrationResult;
			}
			PartialOrchestrationResult partialOrchestrationResult2 = await CreateSchemaIfNeeded(executor, logger);
			if (!partialOrchestrationResult2.Ok)
			{
				return partialOrchestrationResult2;
			}
			PartialOrchestrationResult partialOrchestrationResult3 = await PartialOrchestrationResult.WaitAndCombine(CreateStageIfNeeded(executor, SnowflakeAccountConstants.InputStage, logger), CreateStageIfNeeded(executor, SnowflakeAccountConstants.OutputStage, logger));
			if (!partialOrchestrationResult3.Ok)
			{
				return partialOrchestrationResult3;
			}
			return PartialOrchestrationResult.CreateSuccess();
		}
		catch (Exception ex)
		{
			SnowflakeDbException innermostSnowflakeDbException = ExceptionUtils.GetInnermostSnowflakeDbException(ex);
			if (innermostSnowflakeDbException == null)
			{
				throw;
			}
			if (CheckIfExceptionRootCauseIsUnavailableDatabase(innermostSnowflakeDbException))
			{
				logger?.LogError(ex, "The database {DatabaseName} does not exist or it is not accessible. Please create it before running the AI code conversion job.", "SNOWCONVERT_AI");
				return new PartialOrchestrationResult(new UnavailableDatabaseError
				{
					Database = "SNOWCONVERT_AI",
					InternalMessage = innermostSnowflakeDbException.Message
				});
			}
			if (CheckIfExceptionRootCauseIsUnavailableSchema(innermostSnowflakeDbException))
			{
				logger?.LogError(ex, "The schema {SchemaName} does not exist or it is not accessible. Please create it before running the AI code conversion job.", "PUBLIC");
				return new PartialOrchestrationResult(new UnavailableSchemaError
				{
					Database = "SNOWCONVERT_AI",
					Schema = "PUBLIC",
					InternalMessage = innermostSnowflakeDbException.Message
				});
			}
			if (CheckIfExceptionRootCauseIsSnowflakeConnectionError(innermostSnowflakeDbException))
			{
				Exception innermostException = ExceptionUtils.GetInnermostException(ex);
				logger?.LogError(innermostException, "Failed to connect to Snowflake. Please check your connection settings.");
				return new PartialOrchestrationResult(new SnowflakeConnectionError
				{
					InternalMessage = innermostException.Message
				});
			}
			throw;
		}
	}

	private static async Task<PartialOrchestrationResult> CreateDatabaseIfNeeded(IDbExecutor executor, ILogger? logger)
	{
		logger?.LogInformation("Creating database {DatabaseName}.", "SNOWCONVERT_AI");
		string sql = "SHOW DATABASES LIKE 'SNOWCONVERT_AI'";
		if ((await executor.ExecuteQueryAsync(sql)).Count > 0)
		{
			logger?.LogInformation("Skipping creation of DATABASE {DatabaseName}, it already exists", "SNOWCONVERT_AI");
			return PartialOrchestrationResult.CreateSuccess();
		}
		string text = await executor.ExecuteScalarAsync<string>("CREATE DATABASE IF NOT EXISTS SNOWCONVERT_AI");
		if (!SnowflakeMessagesInterpreter.ObjectCreationResultIndicatesSuccess(text))
		{
			logger?.LogError("Failed to create database {DatabaseName}.", "SNOWCONVERT_AI");
			return new PartialOrchestrationResult(new UnavailableDatabaseError
			{
				Database = "SNOWCONVERT_AI",
				InternalMessage = (text ?? string.Empty)
			});
		}
		logger?.LogInformation("Successfully created database {DatabaseName}.", "SNOWCONVERT_AI");
		return PartialOrchestrationResult.CreateSuccess();
	}

	private static async Task<PartialOrchestrationResult> CreateSchemaIfNeeded(IDbExecutor executor, ILogger? logger)
	{
		logger?.LogInformation("Creating schema {QualifiedSchemaName}.", "SNOWCONVERT_AI.PUBLIC");
		string sql = "SHOW SCHEMAS LIKE 'PUBLIC' IN DATABASE SNOWCONVERT_AI";
		if ((await executor.ExecuteQueryAsync(sql)).Count > 0)
		{
			logger?.LogInformation("Skipping creation of SCHEMA {QualifiedSchemaName}, it already exists", "SNOWCONVERT_AI.PUBLIC");
			return PartialOrchestrationResult.CreateSuccess();
		}
		string text = await executor.ExecuteScalarAsync<string>("CREATE SCHEMA IF NOT EXISTS SNOWCONVERT_AI.PUBLIC");
		if (!SnowflakeMessagesInterpreter.ObjectCreationResultIndicatesSuccess(text))
		{
			logger?.LogError("Failed to create schema {QualifiedSchemaName}.", "SNOWCONVERT_AI.PUBLIC");
			return new PartialOrchestrationResult(new UnavailableSchemaError
			{
				Database = "SNOWCONVERT_AI",
				Schema = "PUBLIC",
				InternalMessage = (text ?? string.Empty)
			});
		}
		logger?.LogInformation("Successfully created schema {QualifiedSchemaName}.", "SNOWCONVERT_AI.PUBLIC");
		return new PartialOrchestrationResult();
	}

	private static async Task<PartialOrchestrationResult> CreateStageIfNeeded(IDbExecutor executor, SnowflakeIdentifier stage, ILogger? logger)
	{
		logger?.LogInformation("Creating stage.");
		string sql = $"SHOW STAGES LIKE '{stage.Name}' IN {"SNOWCONVERT_AI"}.{"PUBLIC"}";
		if ((await executor.ExecuteQueryAsync(sql)).Count > 0)
		{
			logger?.LogInformation("Skipping creation of STAGE {StageName}, it already exists", stage.AsFullyQualifiedName);
			return PartialOrchestrationResult.CreateSuccess();
		}
		string text = await executor.ExecuteScalarAsync<string>($"CREATE STAGE IF NOT EXISTS {stage.AsFullyQualifiedName} DIRECTORY = ( ENABLE = true ) ENCRYPTION = ( TYPE = 'SNOWFLAKE_SSE' );");
		if (!SnowflakeMessagesInterpreter.ObjectCreationResultIndicatesSuccess(text))
		{
			return new PartialOrchestrationResult(UnavailableObjectError.FromIdentifier(stage, text));
		}
		logger?.LogInformation("Finished creating stage.");
		return PartialOrchestrationResult.CreateSuccess();
	}

	private static bool CheckIfExceptionRootCauseIsUnavailableDatabase(SnowflakeDbException innermostSnowflakeDbException)
	{
		if (!SnowflakeMessagesInterpreter.OperationFailedDueToMissingDatabase(innermostSnowflakeDbException.Message) && !SnowflakeMessagesInterpreter.OperationFailedDueToInsufficientPrivilegesOnAccount(innermostSnowflakeDbException.Message))
		{
			return SnowflakeMessagesInterpreter.OperationFailedDueToInsufficientPrivilegesOnDatabase(innermostSnowflakeDbException.Message);
		}
		return true;
	}

	private static bool CheckIfExceptionRootCauseIsUnavailableSchema(SnowflakeDbException innermostSnowflakeDbException)
	{
		return SnowflakeMessagesInterpreter.OperationFailedDueToInsufficientPrivilegesOnSchema(innermostSnowflakeDbException.Message);
	}

	private static bool CheckIfExceptionRootCauseIsSnowflakeConnectionError(SnowflakeDbException innermostSnowflakeDbException)
	{
		if (!SnowflakeMessagesInterpreter.OperationFailedDueToConnectionError(innermostSnowflakeDbException.Message))
		{
			return SnowflakeMessagesInterpreter.OperationFailedDueIncorrectCredentials(innermostSnowflakeDbException.Message);
		}
		return true;
	}
}
