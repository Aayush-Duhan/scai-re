using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Cli.Services.Reports;

public class AssessmentReportReader : IAssessmentReportReader
{
	private readonly ILogger<AssessmentReportReader>? logger;

	private const string AssessmentReportPattern = "Assessment.*.json";

	private const string OtherIssuesProperty = "otherIssues";

	private const string FdmDetailsProperty = "functionalDifferenceMessagesDetails";

	private const string PrfDetailsProperty = "performanceReviewsDetails";

	private const string OosDetailsProperty = "unassessedScopeFiles";

	private static readonly string[] SearchPaths = new string[3] { "Reports/SnowConvert", "Reports", "" };

	public AssessmentReportReader(ILogger<AssessmentReportReader>? logger = null)
	{
		this.logger = logger;
	}

	public Result<EwiSummary> GetEwiSummary(string outputPath)
	{
		string text = FindAssessmentReport(outputPath);
		if (text == null)
		{
			logger?.LogDebug("Assessment report not found in {OutputPath}", outputPath);
			return Result<EwiSummary>.Failure("CVT0015");
		}
		logger?.LogDebug("Found Assessment report at: {ReportPath}", text);
		try
		{
			return Result<EwiSummary>.Success(ReadAssessmentReport(text));
		}
		catch (Exception ex)
		{
			logger?.LogWarning(ex, "Failed to read Assessment report from {ReportPath}", text);
			return Result<EwiSummary>.Failure("CVT0016", ("details", ex.Message));
		}
	}

	private string? FindAssessmentReport(string outputPath)
	{
		string[] searchPaths = SearchPaths;
		foreach (string text in searchPaths)
		{
			string text2 = (string.IsNullOrEmpty(text) ? outputPath : Path.Combine(outputPath, text));
			if (Directory.Exists(text2))
			{
				string text3 = SearchForReport(text2);
				if (text3 != null)
				{
					return text3;
				}
			}
		}
		return null;
	}

	private string? SearchForReport(string searchPath)
	{
		try
		{
			return Directory.EnumerateFiles(searchPath, "Assessment.*.json", SearchOption.TopDirectoryOnly).OrderByDescending(ExtractTimestampFromFilename).FirstOrDefault();
		}
		catch (Exception exception)
		{
			logger?.LogWarning(exception, "Failed to search for Assessment report in {Path}", searchPath);
			return null;
		}
	}

	private static string ExtractTimestampFromFilename(string filePath)
	{
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(filePath);
		int num = fileNameWithoutExtension.IndexOf('.');
		if (num < 0 || num >= fileNameWithoutExtension.Length - 1)
		{
			return fileNameWithoutExtension;
		}
		string text = fileNameWithoutExtension;
		int num2 = num + 1;
		return text.Substring(num2, text.Length - num2);
	}

	private static EwiSummary ReadAssessmentReport(string reportPath)
	{
		JObject jObject = JObject.Parse(File.ReadAllText(reportPath));
		return new EwiSummary
		{
			Ewis = (from e in ParseEntries(jObject["otherIssues"])
				orderby e.Severity descending, e.Instances descending, e.ErrorCode
				select e).ToList(),
			Fdms = (from e in ParseEntries(jObject["functionalDifferenceMessagesDetails"])
				orderby e.Instances descending, e.ErrorCode
				select e).ToList(),
			Prfs = (from e in ParseEntries(jObject["performanceReviewsDetails"])
				orderby e.Severity descending, e.Instances descending, e.ErrorCode
				select e).ToList(),
			Ooss = (from e in ParseEntries(jObject["unassessedScopeFiles"])
				orderby e.Instances descending, e.ErrorCode
				select e).ToList()
		};
	}

	private static IEnumerable<EwiSummaryEntry> ParseEntries(JToken? token)
	{
		if (!(token is JArray jArray))
		{
			yield break;
		}
		foreach (JToken item in jArray)
		{
			EwiSummaryEntry ewiSummaryEntry = item.ToObject<EwiSummaryEntry>();
			if (ewiSummaryEntry != null && !string.IsNullOrEmpty(ewiSummaryEntry.ErrorCode))
			{
				yield return ewiSummaryEntry;
			}
		}
	}
}
