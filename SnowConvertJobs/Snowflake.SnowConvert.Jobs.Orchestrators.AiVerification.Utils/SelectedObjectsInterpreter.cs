using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Text;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Utils;

[ExcludeFromCodeCoverage]
public static class SelectedObjectsInterpreter
{
	private readonly record struct CodeUnitInfo(string Identifier, string? FileName);

	private class TopLevelCodeUnit
	{
		public string Category { get; set; } = string.Empty;

		public string CodeUnitId { get; set; } = string.Empty;

		public string? FileName { get; set; }
	}

	private const string CategoryColumnName = "Category";

	private const string IdColumnName = "CodeUnitId";

	private const string FileNameColumnName = "FileName";

	public const string InvalidCodeUnitId = "N/A";

	public static List<AiVerificationCodeUnit> GetAllCodeUnits(string convertedCodeDirectoryPath)
	{
		string text = FileSystemUtils.FindTopLevelCodeUnitsReport(convertedCodeDirectoryPath);
		if (text == null)
		{
			return new List<AiVerificationCodeUnit>();
		}
		return (from cu in ParseTopLevelCodeUnits(text)
			where IsValidCodeUnitId(cu.CodeUnitId)
			select new AiVerificationCodeUnit
			{
				Id = cu.CodeUnitId,
				Type = cu.Category,
				SourcePath = cu.FileName,
				ConvertedPath = cu.FileName
			}).DistinctBy((AiVerificationCodeUnit cu) => cu.Id).ToList();
	}

	public static bool IsValidCodeUnitId(string? id)
	{
		if (!string.IsNullOrWhiteSpace(id))
		{
			return id != "N/A";
		}
		return false;
	}

	public static List<AiVerificationCodeUnit> MapCodeUnits(List<AiVerificationCodeUnit> codeUnits, string convertedCodeDirectoryPath)
	{
		string text = FileSystemUtils.FindTopLevelCodeUnitsReport(convertedCodeDirectoryPath);
		if (text == null)
		{
			return codeUnits;
		}
		Dictionary<string, HashSet<CodeUnitInfo>> codeUnitsCatalog = CreateCodeUnitsCatalog(text);
		return codeUnits.SelectMany((AiVerificationCodeUnit codeUnit) => MapCodeUnit(codeUnitsCatalog, codeUnit)).DistinctBy((AiVerificationCodeUnit c) => c.Id).ToList();
	}

	private static IEnumerable<AiVerificationCodeUnit> MapCodeUnit(Dictionary<string, HashSet<CodeUnitInfo>> codeUnitsCatalog, AiVerificationCodeUnit codeUnit)
	{
		foreach (string allNameVariation in CodeUnitIdentifierParts.FromCodeUnit(codeUnit).GetAllNameVariations())
		{
			if (codeUnitsCatalog.TryGetValue(allNameVariation, out HashSet<CodeUnitInfo> value))
			{
				return value.Select((CodeUnitInfo info) => new AiVerificationCodeUnit
				{
					Id = info.Identifier,
					Type = codeUnit.Type,
					SourcePath = info.FileName,
					ConvertedPath = info.FileName
				});
			}
		}
		return Array.Empty<AiVerificationCodeUnit>();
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

	private static IEnumerable<TopLevelCodeUnit> ParseTopLevelCodeUnits(string topLevelCodeUnitsReportPath)
	{
		string[] lines = File.ReadAllLines(topLevelCodeUnitsReportPath);
		if (lines.Length == 0)
		{
			yield break;
		}
		Dictionary<string, int> columnMappings = GetColumnMappings(lines[0]);
		if (!columnMappings.TryGetValue("CodeUnitId", out var idIndex))
		{
			yield break;
		}
		columnMappings.TryGetValue("Category", out var categoryIndex);
		columnMappings.TryGetValue("FileName", out var fileNameIndex);
		for (int i = 1; i < lines.Length; i++)
		{
			List<string> list = ParseCsvLine(lines[i]);
			if (list.Count > idIndex)
			{
				yield return new TopLevelCodeUnit
				{
					Category = ((categoryIndex >= 0 && categoryIndex < list.Count) ? list[categoryIndex] : string.Empty),
					CodeUnitId = list[idIndex],
					FileName = ((fileNameIndex >= 0 && fileNameIndex < list.Count) ? list[fileNameIndex] : null)
				};
			}
		}
	}

	private static Dictionary<string, int> GetColumnMappings(string headerLine)
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		List<string> list = ParseCsvLine(headerLine);
		for (int i = 0; i < list.Count; i++)
		{
			string text = list[i].Trim();
			if (!string.IsNullOrEmpty(text) && !dictionary.ContainsKey(text))
			{
				dictionary[text] = i;
			}
		}
		return dictionary;
	}

	private static List<string> ParseCsvLine(string line)
	{
		List<string> list = new List<string>();
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		for (int i = 0; i < line.Length; i++)
		{
			char c = line[i];
			switch (c)
			{
			case '"':
				if (flag && i + 1 < line.Length && line[i + 1] == '"')
				{
					stringBuilder.Append('"');
					i++;
				}
				else
				{
					flag = !flag;
				}
				continue;
			case ',':
				if (!flag)
				{
					list.Add(stringBuilder.ToString());
					stringBuilder.Clear();
					continue;
				}
				break;
			}
			stringBuilder.Append(c);
		}
		list.Add(stringBuilder.ToString());
		return list;
	}
}
