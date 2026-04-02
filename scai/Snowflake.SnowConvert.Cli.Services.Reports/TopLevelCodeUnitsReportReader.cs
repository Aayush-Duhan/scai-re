using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Databases.Abstractions.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.CodeDeployment.Models;
using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Cli.Services.Reports;

public class TopLevelCodeUnitsReportReader : ITopLevelCodeUnitsReportReader
{
	private readonly ILogger<TopLevelCodeUnitsReportReader> logger;

	private const string TopLevelCodeUnitsReportPattern = "TopLevelCodeUnits.*.*.csv";

	private const string ReportsDirectoryName = "Reports";

	private const string SuccessStatus = "Success";

	public TopLevelCodeUnitsReportReader(ILogger<TopLevelCodeUnitsReportReader> logger)
	{
		this.logger = logger;
	}

	public Result<IReadOnlyList<CodeDeploymentOptions.CodeDeploymentObject>> GetDeployableObjects(string projectRoot)
	{
		Result<(List<TopLevelCodeUnitRow>, string, string)> result = FindAndReadReport(projectRoot);
		if (!result.Ok)
		{
			return Result<IReadOnlyList<CodeDeploymentOptions.CodeDeploymentObject>>.Failure(result.Error);
		}
		(List<TopLevelCodeUnitRow>, string, string) data = result.Data;
		List<TopLevelCodeUnitRow> item = data.Item1;
		string convertedPath = data.Item3;
		List<CodeDeploymentOptions.CodeDeploymentObject> list = (from row in item
			where IsDeployable(row, MapCategoryToObjectType(row.Category))
			select ConvertToDeploymentObject(row, MapCategoryToObjectType(row.Category).Value, convertedPath)).ToList();
		logger.LogInformation("Found {Count} deployable objects from report", list.Count);
		if (list.Count == 0)
		{
			return Result<IReadOnlyList<CodeDeploymentOptions.CodeDeploymentObject>>.Failure("DEP0001");
		}
		AssignDeploymentOrderByTypeIfNeeded(list);
		return Result<IReadOnlyList<CodeDeploymentOptions.CodeDeploymentObject>>.Success(list);
	}

	private void AssignDeploymentOrderByTypeIfNeeded(List<CodeDeploymentOptions.CodeDeploymentObject> objects)
	{
		if (!objects.All((CodeDeploymentOptions.CodeDeploymentObject o) => !o.DeploymentOrder.HasValue || o.DeploymentOrder == 0))
		{
			logger.LogDebug("Objects have varying deployment orders, skipping type-based assignment");
			return;
		}
		logger.LogInformation("All objects have deployment order of 0 or null, assigning order based on object type");
		foreach (CodeDeploymentOptions.CodeDeploymentObject @object in objects)
		{
			@object.DeploymentOrder = GetDeploymentOrderByType(@object.Type);
		}
	}

	private static int GetDeploymentOrderByType(TopLevelObjectType objectType)
	{
		return objectType switch
		{
			TopLevelObjectType.Database => 0, 
			TopLevelObjectType.Schema => 1, 
			TopLevelObjectType.Table => 2, 
			TopLevelObjectType.View => 3, 
			_ => 4, 
		};
	}

	public Result<TopLevelCodeUnitsReport> ReadReport(string projectRoot)
	{
		Result<(List<TopLevelCodeUnitRow>, string, string)> result = FindAndReadReport(projectRoot);
		if (!result.Ok)
		{
			return Result<TopLevelCodeUnitsReport>.Failure(result.Error);
		}
		var (list, path, _) = result.Data;
		logger.LogInformation("Read {Count} code units from report", list.Count);
		return Result<TopLevelCodeUnitsReport>.Success(new TopLevelCodeUnitsReport
		{
			ReportFileName = Path.GetFileName(path),
			CodeUnits = list
		});
	}

	private Result<(List<TopLevelCodeUnitRow> Rows, string ReportPath, string ConvertedPath)> FindAndReadReport(string projectRoot)
	{
		string text = Path.Combine(projectRoot, "converted");
		if (!Directory.Exists(text))
		{
			return Result<(List<TopLevelCodeUnitRow>, string, string)>.Failure("RPT0001", ("path", text));
		}
		string text2 = FindTopLevelCodeUnitsReport(text);
		if (text2 == null)
		{
			return Result<(List<TopLevelCodeUnitRow>, string, string)>.Failure("RPT0002", ("convertedPath", text));
		}
		logger.LogDebug("Found TopLevelCodeUnits report at: {ReportPath}", text2);
		try
		{
			return Result<(List<TopLevelCodeUnitRow>, string, string)>.Success((ReadCsvReport(text2), text2, text));
		}
		catch (Exception ex)
		{
			logger.LogError(ex, "Failed to read TopLevelCodeUnits report");
			return Result<(List<TopLevelCodeUnitRow>, string, string)>.Failure("RPT0003", ("error", ex.Message), ("reportPath", text2));
		}
	}

	private string? FindTopLevelCodeUnitsReport(string convertedPath)
	{
		string text = Path.Combine(convertedPath, "Reports");
		if (!Directory.Exists(text))
		{
			return SearchForReport(convertedPath);
		}
		return SearchForReport(text) ?? SearchForReport(convertedPath);
	}

	private string? SearchForReport(string searchPath)
	{
		try
		{
			return Directory.EnumerateFiles(searchPath, "TopLevelCodeUnits.*.*.csv", SearchOption.AllDirectories).OrderByDescending(File.GetCreationTime).FirstOrDefault();
		}
		catch (Exception exception)
		{
			logger.LogWarning(exception, "Failed to search for report in {Path}", searchPath);
			return null;
		}
	}

	private List<TopLevelCodeUnitRow> ReadCsvReport(string reportPath)
	{
		CsvConfiguration configuration = new CsvConfiguration(CultureInfo.InvariantCulture)
		{
			HeaderValidated = null,
			MissingFieldFound = null,
			PrepareHeaderForMatch = (PrepareHeaderForMatchArgs args) => args.Header.Trim(),
			TrimOptions = TrimOptions.Trim
		};
		using StreamReader reader = new StreamReader(reportPath);
		using CsvReader csvReader = new CsvReader(reader, configuration);
		return csvReader.GetRecords<TopLevelCodeUnitRow>().ToList();
	}

	private bool IsDeployable(TopLevelCodeUnitRow row, TopLevelObjectType? objectType)
	{
		if (!string.Equals(row.ConversionStatus, "Success", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (string.IsNullOrWhiteSpace(row.FileName))
		{
			return false;
		}
		if (string.IsNullOrWhiteSpace(row.CodeUnitId))
		{
			return false;
		}
		return objectType.HasValue;
	}

	private CodeDeploymentOptions.CodeDeploymentObject ConvertToDeploymentObject(TopLevelCodeUnitRow row, TopLevelObjectType objectType, string convertedPath)
	{
		string text = Path.Combine(convertedPath, "Output", "SnowConvert", row.FileName);
		text = text.Replace('/', Path.DirectorySeparatorChar).Replace('\\', Path.DirectorySeparatorChar);
		int? deploymentOrder = null;
		if (!string.IsNullOrWhiteSpace(row.DeploymentOrder) && int.TryParse(row.DeploymentOrder, out var result))
		{
			deploymentOrder = result;
		}
		return new CodeDeploymentOptions.CodeDeploymentObject
		{
			FilePath = text,
			Name = row.CodeUnitId,
			Type = objectType,
			DeploymentOrder = deploymentOrder
		};
	}

	private TopLevelObjectType? MapCategoryToObjectType(string? category)
	{
		if (string.IsNullOrWhiteSpace(category))
		{
			return null;
		}
		return category.ToUpperInvariant() switch
		{
			"DATABASE" => TopLevelObjectType.Database, 
			"SCHEMA" => TopLevelObjectType.Schema, 
			"TABLE" => TopLevelObjectType.Table, 
			"VIEW" => TopLevelObjectType.View, 
			"MATERIALIZED VIEW" => TopLevelObjectType.MaterializedView, 
			"PROCEDURE" => TopLevelObjectType.Procedure, 
			"FUNCTION" => TopLevelObjectType.Function, 
			"SEQUENCE" => TopLevelObjectType.Sequence, 
			"STAGE" => TopLevelObjectType.Stage, 
			"TRIGGER" => TopLevelObjectType.Trigger, 
			"TABLE TYPE" => TopLevelObjectType.TableType, 
			"UDF HELPER" => TopLevelObjectType.UdfHelper, 
			_ => null, 
		};
	}
}
