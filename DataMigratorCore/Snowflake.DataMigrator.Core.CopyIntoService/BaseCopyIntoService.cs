using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Snowflake.DataMigrator.Core.DbExecutors;
using Snowflake.DataMigrator.Core.Infrastructure;

namespace Snowflake.DataMigrator.Core.CopyIntoService;

public abstract class BaseCopyIntoService : ICopyIntoService
{
	private readonly IDbExecutor _dbExecutor;

	private readonly ILogger<BaseCopyIntoService> _logger;

	protected BaseCopyIntoService([FromKeyedServices("snowflake")] IDbExecutor dbExecutor, ILogger<BaseCopyIntoService> logger)
	{
		_dbExecutor = dbExecutor;
		_logger = logger;
	}

	public abstract string GenerateCopyIntoQuery(CopyIntoSettings settings);

	public async Task<CopyIntoSummary> ExecuteCopyIntoAsync(CopyIntoSettings settings)
	{
		string sql = GenerateCopyIntoQuery(settings);
		string tableIdentifier = SnowflakeIdentifierHelper.NormalizeIdentifier(settings.TableMetadata.TargetSchema) + "." + SnowflakeIdentifierHelper.NormalizeIdentifier(settings.TableMetadata.TargetName);
		try
		{
			_logger.LogInformation("Executing COPY INTO query for table " + tableIdentifier + " at stage path " + settings.StagePath);
			List<Dictionary<string, object>> results = await _dbExecutor.ExecuteQueryAsync(sql);
			_logger.LogInformation("COPY INTO executed successfully for table " + tableIdentifier);
			return SummarizeCopyIntoResults(ParseResults(results));
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Error executing COPY INTO for table " + tableIdentifier);
			throw new InvalidOperationException("Error executing COPY INTO command", ex);
		}
	}

	protected static string FormatValue(object value)
	{
		if (!(value is bool flag))
		{
			if (value is string text)
			{
				return "'" + text + "'";
			}
			return value.ToString() ?? string.Empty;
		}
		return flag.ToString().ToUpper();
	}

	protected static void AddFileFormatOptions(CopyIntoSettings settings, StringBuilder queryBuilder)
	{
		if (settings.FileFormatOptions != null && settings.FileFormatOptions.Any())
		{
			IEnumerable<string> values = settings.FileFormatOptions.Select<KeyValuePair<string, object>, string>((KeyValuePair<string, object> kv) => kv.Key + " = " + FormatValue(kv.Value));
			queryBuilder.Append(string.Join(", ", values));
		}
	}

	private static List<CopyIntoResult> ParseResults(List<Dictionary<string, object?>> results)
	{
		object value;
		object value2;
		object value3;
		object value4;
		object value5;
		object value6;
		object value7;
		object value8;
		object value9;
		return results.Select((Dictionary<string, object> result) => new CopyIntoResult
		{
			File = ((!result.TryGetValue("file", out value)) ? string.Empty : value?.ToString()),
			Status = (result["status"]?.ToString() ?? string.Empty),
			RowsParsed = (result.TryGetValue("rows_parsed", out value2) ? Convert.ToInt32(value2) : 0),
			RowsLoaded = (result.TryGetValue("rows_loaded", out value3) ? Convert.ToInt32(value3) : 0),
			ErrorLimit = (result.TryGetValue("error_limit", out value4) ? Convert.ToInt32(value4) : 0),
			ErrorsSeen = (result.TryGetValue("errors_seen", out value5) ? Convert.ToInt32(value5) : 0),
			FirstError = ((!result.TryGetValue("first_error", out value6)) ? null : value6?.ToString()),
			FirstErrorLine = (result.TryGetValue("first_error_line", out value7) ? new int?(Convert.ToInt32(value7)) : ((int?)null)),
			FirstErrorCharacter = (result.TryGetValue("first_error_character", out value8) ? new int?(Convert.ToInt32(value8)) : ((int?)null)),
			FirstErrorColumnName = ((!result.TryGetValue("first_error_column_name", out value9)) ? null : value9?.ToString())
		}).ToList();
	}

	private static CopyIntoSummary SummarizeCopyIntoResults(List<CopyIntoResult> results)
	{
		return new CopyIntoSummary
		{
			TotalFilesProcessed = results.Count,
			TotalRowsParsed = results.Sum((CopyIntoResult r) => r.RowsParsed),
			TotalRowsLoaded = results.Sum((CopyIntoResult r) => r.RowsLoaded),
			TotalErrorsSeen = results.Sum((CopyIntoResult r) => r.ErrorsSeen),
			FailedFiles = (from r in results
				where r.ErrorsSeen > 0
				select r.File).ToList()
		};
	}
}
