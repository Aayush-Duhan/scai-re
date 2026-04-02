using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Snowflake.DataMigrator.Core.DbExecutors;

namespace Snowflake.DataMigrator.Core.Infrastructure;

public class SqlServerCompatibilityHelper : ISqlServerCompatibilityHelper, ICompatibilityHelper
{
	private readonly IDbExecutor _dbExecutor;

	private readonly ILogger<SqlServerCompatibilityHelper> _logger;

	private int? _cachedCompatibilityLevel;

	private Dictionary<string, string>? _cachedReplacements;

	public SqlServerCompatibilityHelper([FromKeyedServices("sqlserver")] IDbExecutor dbExecutor, ILogger<SqlServerCompatibilityHelper> logger)
	{
		_dbExecutor = dbExecutor;
		_logger = logger;
	}

	public async Task<Dictionary<string, string>> GetFunctionReplacementsAsync()
	{
		if (_cachedReplacements != null)
		{
			return _cachedReplacements;
		}
		try
		{
			int num = await GetCompatibilityLevelAsync();
			_cachedReplacements = BuildFunctionReplacements(num);
			_logger.LogInformation("Built function replacements for compatibility level {CompatibilityLevel}", num);
			return _cachedReplacements;
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "Failed to get function replacements. Using legacy implementations for safety.");
			_cachedReplacements = BuildFunctionReplacements(120);
			return _cachedReplacements;
		}
	}

	public async Task<int> GetCompatibilityLevelAsync()
	{
		if (_cachedCompatibilityLevel.HasValue)
		{
			return _cachedCompatibilityLevel.Value;
		}
		try
		{
			byte b = await _dbExecutor.ExecuteScalarAsync<byte>("SELECT compatibility_level FROM sys.databases WHERE name = DB_NAME()");
			_cachedCompatibilityLevel = b;
			_logger.LogInformation("SQL Server compatibility level detected: {CompatibilityLevel}", b);
			return _cachedCompatibilityLevel.Value;
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "Failed to retrieve SQL Server compatibility level");
			throw;
		}
	}

	private bool SupportsStringSplitAsync(int compatibilityLevel)
	{
		return compatibilityLevel >= 130;
	}

	private Dictionary<string, string> BuildFunctionReplacements(int compatibilityLevel)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = SupportsStringSplitAsync(compatibilityLevel);
		if (flag)
		{
			dictionary["{TABLE_SPLIT_CTE}"] = "StringSplitCTE AS (\r\n    SELECT value AS SPLIT_VALUE\r\n    FROM STRING_SPLIT(@TableEntries, ',')\r\n)";
		}
		else
		{
			dictionary["{TABLE_SPLIT_CTE}"] = "StringSplitCTE AS (\r\n    SELECT LTRIM(RTRIM(x.f.value('.', 'varchar(255)'))) AS SPLIT_VALUE\r\n    FROM (\r\n        SELECT CAST('<v><i>' + REPLACE(@TableEntries, ',', '</i><i>') + '</i></v>' AS xml) AS x\r\n    ) AS d\r\n    CROSS APPLY x.nodes('//v/i') x(f)\r\n    WHERE LTRIM(RTRIM(x.f.value('.', 'varchar(255)'))) <> ''\r\n)";
		}
		_logger.LogInformation("Using {Implementation} implementations for compatibility level {CompatibilityLevel}", flag ? "modern" : "legacy", compatibilityLevel);
		return dictionary;
	}
}
