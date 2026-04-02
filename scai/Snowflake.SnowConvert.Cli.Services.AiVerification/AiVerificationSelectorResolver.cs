using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;
using Snowflake.SnowConvert.Jobs.Services.Selectors.Models;
using Snowflake.SnowConvert.Jobs.Services.YamlReader;
using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Cli.Services.AiVerification;

public class AiVerificationSelectorResolver : IAiVerificationSelectorResolver
{
	private readonly YamlReaderService _yamlReader;

	private readonly ILogger<AiVerificationSelectorResolver> _logger;

	public AiVerificationSelectorResolver(YamlReaderService yamlReader, ILogger<AiVerificationSelectorResolver> logger)
	{
		_yamlReader = yamlReader;
		_logger = logger;
	}

	public Result<List<AiVerificationCodeUnitStatus>> GetSuggestedFixes(AiVerificationStateData stateData, string projectRoot, string? selectorPath)
	{
		List<AiVerificationCodeUnitStatus> list = stateData.CodeUnitResults.Where((AiVerificationCodeUnitStatus r) => r.UiStatus == "SUGGESTED_FIXES_WITH_AI").ToList();
		if (!string.IsNullOrEmpty(selectorPath))
		{
			_logger.LogInformation("Applying selector file filter: {SelectorPath}", selectorPath);
			Result<List<SelectorObject>> result = LoadSelectorFile(projectRoot, selectorPath);
			if (!result.Ok)
			{
				return Result<List<AiVerificationCodeUnitStatus>>.Failure(result.Error);
			}
			HashSet<string> selectedIds = result.Data.Select((SelectorObject o) => o.CodeUnitId).ToHashSet<string>(StringComparer.OrdinalIgnoreCase);
			list = list.Where((AiVerificationCodeUnitStatus r) => selectedIds.Contains(r.Id)).ToList();
		}
		return Result<List<AiVerificationCodeUnitStatus>>.Success(list);
	}

	private Result<List<SelectorObject>> LoadSelectorFile(string projectRoot, string selectorPath)
	{
		string text = (Path.IsPathRooted(selectorPath) ? selectorPath : Path.Combine(projectRoot, selectorPath));
		if (!File.Exists(text))
		{
			_logger.LogError("Selector file not found: {SelectorPath}", text);
			return Result<List<SelectorObject>>.Failure("AIV9999", ("message", "Selector file not found: " + text));
		}
		Result<ObjectSelectorFile> result = _yamlReader.Read<ObjectSelectorFile>(text);
		if (!result.Ok)
		{
			_logger.LogError("Failed to read selector file: {SelectorPath}", text);
			return Result<List<SelectorObject>>.Failure(result.Error);
		}
		_logger.LogInformation("Loaded {Count} objects from selector file: {SelectorPath}", result.Data.Objects.Count, text);
		return Result<List<SelectorObject>>.Success(result.Data.Objects);
	}
}
