using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Snowflake.AiVerification.Models;
using TinyCsvParser;
using TinyCsvParser.Mapping;

namespace Snowflake.AiVerification.Utils;

public static class SelectedObjectsInterpreter
{
	private readonly record struct CodeUnitInfo(string Identifier, string? FileName);

	private class DynamicTopLevelCodeUnitMapping : CsvMapping<TopLevelCodeUnit>
	{
		public DynamicTopLevelCodeUnitMapping(Dictionary<string, int> columnMappings)
		{
			if (columnMappings.TryGetValue("Category", out var value))
			{
				MapProperty(value, (TopLevelCodeUnit unit) => unit.Category);
			}
			else
			{
				Console.WriteLine("Warning: 'Category' column not found in CSV. Using empty values.");
				MapProperty(0, (TopLevelCodeUnit unit) => string.Empty);
			}
			if (columnMappings.TryGetValue("CodeUnitId", out var value2))
			{
				MapProperty(value2, (TopLevelCodeUnit unit) => unit.CodeUnitId);
			}
			else
			{
				Console.WriteLine("Warning: 'CodeUnitId' column not found in CSV. Using empty values.");
				MapProperty(0, (TopLevelCodeUnit unit) => string.Empty);
			}
			if (columnMappings.TryGetValue("FileName", out var value3))
			{
				MapProperty(value3, (TopLevelCodeUnit unit) => unit.FileName);
			}
		}
	}

	private class TopLevelCodeUnit
	{
		public string Category { get; set; } = string.Empty;

		public string CodeUnitId { get; set; } = string.Empty;

		public string? FileName { get; set; }
	}

	private const string CategoryColumnNameInCodeUnitsReport = "Category";

	private const string IdColumnNameInCodeUnitsReport = "CodeUnitId";

	private const string FileNameColumnNameInCodeUnitsReport = "FileName";

	public static List<CodeUnit> MapCodeUnits(List<CodeUnit> codeUnits, string convertedCodeDirectoryPath)
	{
		string text = FileSystemUtils.FindTopLevelCodeUnitsReport(convertedCodeDirectoryPath);
		if (text == null)
		{
			return codeUnits;
		}
		Dictionary<string, HashSet<CodeUnitInfo>> codeUnitsCatalog = CreateCodeUnitsCatalog(text);
		return codeUnits.SelectMany((CodeUnit codeUnit) => MapCodeUnit(codeUnitsCatalog, codeUnit)).ToHashSet().ToList();
	}

	private static IEnumerable<CodeUnit> MapCodeUnit(Dictionary<string, HashSet<CodeUnitInfo>> codeUnitsCatalog, CodeUnit codeUnit)
	{
		foreach (string allNameVariation in CodeUnitIdentifierParts.FromCodeUnit(codeUnit).GetAllNameVariations())
		{
			if (codeUnitsCatalog.TryGetValue(allNameVariation, out HashSet<CodeUnitInfo> value))
			{
				return value.Select((CodeUnitInfo info) => codeUnit with
				{
					Id = info.Identifier,
					SourcePath = info.FileName,
					ConvertedPath = info.FileName
				});
			}
		}
		return Array.Empty<CodeUnit>();
	}

	private static Dictionary<string, HashSet<CodeUnitInfo>> CreateCodeUnitsCatalog(string topLevelCodeUnitsReportPath)
	{
		Dictionary<string, HashSet<CodeUnitInfo>> dictionary = new Dictionary<string, HashSet<CodeUnitInfo>>();
		foreach (TopLevelCodeUnit item2 in ParseTopLevelCodeUnits(topLevelCodeUnitsReportPath))
		{
			foreach (var (key, item) in ComputeCodeUnitAliases(item2))
			{
				if (dictionary.TryGetValue(key, out var value))
				{
					value.Add(item);
					continue;
				}
				dictionary.Add(key, new HashSet<CodeUnitInfo> { item });
			}
		}
		return dictionary;
	}

	private static IEnumerable<(string alias, CodeUnitInfo info)> ComputeCodeUnitAliases(TopLevelCodeUnit topLevelCodeUnit)
	{
		CodeUnitIdentifierParts codeUnitIdentifierParts = CodeUnitIdentifierParts.FromIdentifier(topLevelCodeUnit.CodeUnitId);
		CodeUnitInfo info = new CodeUnitInfo(topLevelCodeUnit.CodeUnitId, topLevelCodeUnit.FileName);
		return from alias in codeUnitIdentifierParts.GetAllNameVariations()
			select (alias: alias, info: info);
	}

	private static ParallelQuery<TopLevelCodeUnit> ParseTopLevelCodeUnits(string topLevelCodeUnitsReportPath)
	{
		Dictionary<string, int> csvColumnMappings = GetCsvColumnMappings(topLevelCodeUnitsReportPath);
		return from result in new CsvParser<TopLevelCodeUnit>(new CsvParserOptions(skipHeader: true, ','), new DynamicTopLevelCodeUnitMapping(csvColumnMappings)).ReadFromFile(topLevelCodeUnitsReportPath, Encoding.UTF8)
			where result.IsValid
			select result.Result;
	}

	private static Dictionary<string, int> GetCsvColumnMappings(string csvFilePath)
	{
		string text = File.ReadLines(csvFilePath).FirstOrDefault() ?? string.Empty;
		Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		if (!string.IsNullOrEmpty(text))
		{
			string[] array = text.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				string text2 = array[i].Trim();
				if (!string.IsNullOrEmpty(text2) && !dictionary.ContainsKey(text2))
				{
					dictionary[text2] = i;
				}
			}
		}
		return dictionary;
	}
}
