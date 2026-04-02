using System;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Snowflake.Data.Client;
using Snowflake.DataMigrator.Core.DbExecutors;
using Snowflake.DataMigrator.Core.Infrastructure;
using Snowflake.DataMigrator.Core.Infrastructure.Dtos;

namespace Snowflake.DataMigrator.Core.PreMigration.Snowflake;

public class SnowflakeStageValidator : PreMigrationHandler
{
	private readonly IDbExecutor _dbExecutor;

	private readonly MigrationSettings _migrationSettings;

	private readonly ILogger<SnowflakeStageValidator> _logger;

	private static readonly string _missingOrUnauthorizedMessage = "does not exist or not authorized";

	public SnowflakeStageValidator(MigrationSettings settings, [FromKeyedServices("snowflake")] IDbExecutor dbExecutor, ILogger<SnowflakeStageValidator> logger)
		: base("Snowflake Stage Validator")
	{
		_dbExecutor = dbExecutor;
		_migrationSettings = settings;
		_logger = logger;
	}

	public override async Task RunAsync()
	{
		SnowflakeStageDto stage = _migrationSettings.SnowflakeSettings.Stage;
		if (stage == null)
		{
			UpdateStatus(PreMigrationHandlerStatus.Successful);
			return;
		}
		string text = SnowflakeIdentifierHelper.NormalizeIdentifier(stage.Database);
		string text2 = SnowflakeIdentifierHelper.NormalizeIdentifier(stage.Schema);
		string text3 = SnowflakeIdentifierHelper.NormalizeIdentifier(stage.Name);
		string stageFullName = $"{text}.{text2}.{text3}";
		string exceptionMessage = "An exception occurred while validating the Snowflake stage";
		try
		{
			global::_003C_003Ey__InlineArray4<object> buffer = default(global::_003C_003Ey__InlineArray4<object>);
			global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray4<object>, object>(ref buffer, 0) = text;
			global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray4<object>, object>(ref buffer, 1) = text2;
			global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray4<object>, object>(ref buffer, 2) = text3;
			global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray4<object>, object>(ref buffer, 3) = SnowflakeIdentifierHelper.TrimSurroundingQuotes(text3);
			string sql = string.Format("-- 0 = database\r\n-- 1 = schema\r\n-- 2 = stage\r\n-- 3 = stage as string\r\nBEGIN\r\n    LET stageFileFormat STRING;\r\n    LET stageType STRING;\r\n\r\n    DESCRIBE STAGE {0}.{1}.{2};\r\n    stageFileFormat := (\r\n\t\tSELECT \"property_value\"\r\n\t\tFROM TABLE(RESULT_SCAN(LAST_QUERY_ID()))\r\n\t\tWHERE \"property\" = 'TYPE'\r\n\t);\r\n\r\n    SHOW STAGES IN {0}.{1};\r\n    \r\n    stageType := (\r\n        SELECT \"type\"\r\n        FROM TABLE(RESULT_SCAN(LAST_QUERY_ID()))\r\n        WHERE \"name\" = '{3}'\r\n    );\r\n\r\n    RETURN OBJECT_CONSTRUCT('fileFormat', stageFileFormat, 'type', stageType);\r\nEND;", global::_003CPrivateImplementationDetails_003E.InlineArrayAsReadOnlySpan<global::_003C_003Ey__InlineArray4<object>, object>(in buffer, 4));
			string obj = await _dbExecutor.ExecuteScalarAsync<string>(sql);
			if (string.IsNullOrWhiteSpace(obj))
			{
				throw new InvalidOperationException("Query result is null or empty");
			}
			JsonSerializerOptions options = new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true
			};
			StageDetailsDto stageDetails = JsonSerializer.Deserialize<StageDetailsDto>(obj, options);
			if (!ValidateStageDetails(stageDetails, out string errorMessage))
			{
				UpdateStatus(PreMigrationHandlerStatus.Failed, errorMessage);
			}
			else
			{
				UpdateStatus(PreMigrationHandlerStatus.Successful);
			}
		}
		catch (SnowflakeDbException ex)
		{
			if (ex.SqlState == "02000" && ex.Message.Contains(_missingOrUnauthorizedMessage, StringComparison.OrdinalIgnoreCase))
			{
				string text4 = "Stage " + stageFullName + " does not exist or is not authorized";
				_logger.LogError(ex, text4);
				UpdateStatus(PreMigrationHandlerStatus.Failed, text4);
			}
			else
			{
				_logger.LogError(ex, exceptionMessage + ". SqlState: " + ex.SqlState);
				UpdateStatus(PreMigrationHandlerStatus.Failed, exceptionMessage + ". Check logs for more details");
			}
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, exceptionMessage);
			UpdateStatus(PreMigrationHandlerStatus.Failed, exceptionMessage);
		}
	}

	private bool ValidateStageDetails(StageDetailsDto stageDetails, out string? errorMessage)
	{
		errorMessage = null;
		if (stageDetails.FileFormat != "PARQUET")
		{
			errorMessage = "Invalid stage file format: " + stageDetails.FileFormat + ". Required: PARQUET";
			_logger.LogWarning(errorMessage);
			return false;
		}
		string requiredStageType = GetRequiredStageType();
		if (stageDetails.Type != requiredStageType)
		{
			errorMessage = "Invalid stage type: " + stageDetails.Type + ". Required: " + requiredStageType;
			_logger.LogWarning(errorMessage);
			return false;
		}
		return true;
	}

	private string GetRequiredStageType()
	{
		if (_migrationSettings.Platform.ToLower() == "redshift")
		{
			return "EXTERNAL";
		}
		return "INTERNAL";
	}
}
