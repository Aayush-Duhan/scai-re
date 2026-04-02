using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Cli.Services.Reports;
using Snowflake.SnowConvert.Jobs.Services.Selectors.Models;
using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Cli.Services.Selectors;

public class TableSelectorResolver : ITableSelectorResolver
{
	private const string TableCategory = "TABLE";

	private readonly IObjectSelectorReader _selectorReader;

	private readonly ITopLevelCodeUnitsReportReader _reportReader;

	private readonly ILogger<TableSelectorResolver> _logger;

	public TableSelectorResolver(IObjectSelectorReader selectorReader, ITopLevelCodeUnitsReportReader reportReader, ILogger<TableSelectorResolver> logger)
	{
		_selectorReader = selectorReader;
		_reportReader = reportReader;
		_logger = logger;
	}

	public Result<IReadOnlyList<SelectorObject>> ResolveTableSelectors(string projectRoot, string? selectorFileName)
	{
		if (!string.IsNullOrWhiteSpace(selectorFileName))
		{
			_logger.LogInformation("Resolving tables from selector file: {SelectorFileName}", selectorFileName);
			return ReadTablesFromSelector(projectRoot, selectorFileName);
		}
		_logger.LogInformation("Resolving tables from codeunits report");
		return ReadTablesFromCodeUnitsReport(projectRoot);
	}

	private Result<IReadOnlyList<SelectorObject>> ReadTablesFromSelector(string projectRoot, string selectorFileName)
	{
		Result<IReadOnlyList<SelectorObject>> result = _selectorReader.ReadSelector(projectRoot, selectorFileName);
		if (!result.Ok)
		{
			return Result<IReadOnlyList<SelectorObject>>.Failure(result.Error);
		}
		List<SelectorObject> list = result.Data.Where((SelectorObject obj) => IsTable(obj.Type)).ToList();
		_logger.LogInformation("Found {Count} tables in selector file", list.Count);
		return Result<IReadOnlyList<SelectorObject>>.Success(list);
	}

	private Result<IReadOnlyList<SelectorObject>> ReadTablesFromCodeUnitsReport(string projectRoot)
	{
		Result<TopLevelCodeUnitsReport> result = _reportReader.ReadReport(projectRoot);
		if (!result.Ok)
		{
			_logger.LogError("Failed to read codeunits report from project: {ProjectRoot}", projectRoot);
			return Result<IReadOnlyList<SelectorObject>>.Failure(result.Error);
		}
		List<SelectorObject> list = result.Data.CodeUnits.Where((TopLevelCodeUnitRow row) => IsTable(row.Category)).Select(ConvertToSelectorObject).ToList();
		_logger.LogInformation("Found {Count} tables in codeunits report", list.Count);
		return Result<IReadOnlyList<SelectorObject>>.Success(list);
	}

	private static bool IsTable(string typeOrCategory)
	{
		if (!string.Equals(typeOrCategory, "TABLE", StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(typeOrCategory, "Table", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private static SelectorObject ConvertToSelectorObject(TopLevelCodeUnitRow row)
	{
		return new SelectorObject
		{
			CodeUnitId = row.CodeUnitId,
			Type = row.Category,
			Source = new ObjectLocation
			{
				Database = row.SourceDatabase,
				Schema = row.SourceSchema,
				Name = row.CodeUnitName
			},
			Target = new ObjectLocation
			{
				Database = row.SnowflakeDatabase,
				Schema = row.SnowflakeSchema,
				Name = row.SnowflakeName
			}
		};
	}
}
