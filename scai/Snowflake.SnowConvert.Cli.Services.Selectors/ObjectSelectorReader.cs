using System.Collections.Generic;
using System.IO;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Jobs.Services.Project;
using Snowflake.SnowConvert.Jobs.Services.Selectors.Models;
using Snowflake.SnowConvert.Jobs.Services.YamlReader;
using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Cli.Services.Selectors;

public class ObjectSelectorReader : IObjectSelectorReader
{
	private readonly YamlReaderService _yamlReader;

	private readonly ILogger<ObjectSelectorReader> _logger;

	public ObjectSelectorReader(YamlReaderService yamlReader, ILogger<ObjectSelectorReader> logger)
	{
		_yamlReader = yamlReader;
		_logger = logger;
	}

	public Result<IReadOnlyList<SelectorObject>> ReadSelector(string projectRoot, string selectorFileName)
	{
		string text = ResolveSelectorPath(projectRoot, selectorFileName);
		if (!File.Exists(text))
		{
			_logger.LogWarning("Selector file not found: {SelectorPath}", text);
			return Result<IReadOnlyList<SelectorObject>>.Failure("LDM0005", ("SelectorPath", text));
		}
		Result<ObjectSelectorFile> result = _yamlReader.Read<ObjectSelectorFile>(text);
		if (!result.Ok)
		{
			_logger.LogError("Failed to read selector file: {SelectorPath}", text);
			return Result<IReadOnlyList<SelectorObject>>.Failure(result.Error);
		}
		ObjectSelectorFile data = result.Data;
		_logger.LogInformation("Found {Count} objects in selector file: {SelectorPath}", data.Objects.Count, text);
		return Result<IReadOnlyList<SelectorObject>>.Success(data.Objects);
	}

	private static string ResolveSelectorPath(string projectRoot, string selectorFileName)
	{
		if (Path.IsPathRooted(selectorFileName))
		{
			return selectorFileName;
		}
		if (selectorFileName.Contains(Path.DirectorySeparatorChar) || selectorFileName.Contains(Path.AltDirectorySeparatorChar))
		{
			return Path.Combine(projectRoot, selectorFileName);
		}
		return Path.Combine(projectRoot, ProjectPaths.Selectors, selectorFileName);
	}
}
