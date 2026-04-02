using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.Extensions.Logging;

namespace Snowflake.SnowConvert.Cli.Services.Reports;

public class DataValidationReportReader : IDataValidationReportReader
{
	private readonly ILogger<DataValidationReportReader>? logger;

	private const string DataValidationReportPattern = "*_data_validation_report.csv";

	public DataValidationReportReader(ILogger<DataValidationReportReader>? logger = null)
	{
		this.logger = logger;
	}

	public DataValidationReportData? ReadReportRows(string outputPath)
	{
		if (string.IsNullOrWhiteSpace(outputPath) || !Directory.Exists(outputPath))
		{
			logger?.LogWarning("Output path does not exist: {OutputPath}", outputPath);
			return null;
		}
		string text = FindDataValidationReport(outputPath);
		if (text == null)
		{
			logger?.LogWarning("Data validation report not found in: {OutputPath}", outputPath);
			return null;
		}
		logger?.LogDebug("Found data validation report at: {ReportPath}", text);
		try
		{
			List<DataValidationReportRow> rows = ReadCsvReport(text);
			return new DataValidationReportData
			{
				ReportFileName = Path.GetFileName(text),
				Rows = rows
			};
		}
		catch (Exception exception)
		{
			logger?.LogError(exception, "Failed to read data validation report");
			return null;
		}
	}

	private string? FindDataValidationReport(string outputPath)
	{
		try
		{
			return Directory.EnumerateFiles(outputPath, "*_data_validation_report.csv", SearchOption.TopDirectoryOnly).OrderByDescending(File.GetCreationTime).FirstOrDefault();
		}
		catch (Exception exception)
		{
			logger?.LogWarning(exception, "Failed to search for report in {Path}", outputPath);
			return null;
		}
	}

	private List<DataValidationReportRow> ReadCsvReport(string reportPath)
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
		return csvReader.GetRecords<DataValidationReportRow>().ToList();
	}
}
