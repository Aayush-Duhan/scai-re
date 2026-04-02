using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Jobs.Services.Configuration;
using Snowflake.SnowConvert.Jobs.Services.ConversionSettings.Models;

namespace Snowflake.SnowConvert.Jobs.Services.ConversionSettings;

public class ConversionSettingsService
{
	private readonly Dictionary<string, SettingsSchema> _settingsSchemasCache = new Dictionary<string, SettingsSchema>();

	private readonly string? _settingsSchemasDirectory;

	private readonly AppConfigurationService _appConfigurationService;

	private readonly ILogger<ConversionSettingsService> _logger;

	public ConversionSettingsService(ILogger<ConversionSettingsService> logger, AppConfigurationService appConfigurationService, string? settingsSchemasDirectory = null)
	{
		_logger = logger;
		_appConfigurationService = appConfigurationService;
		_settingsSchemasDirectory = settingsSchemasDirectory ?? FindDefaultSchemasDirectory();
	}

	public SettingsSchema? GetSettingsSchema(string sourceDialect)
	{
		try
		{
			string text = NormalizeSourceDialect(sourceDialect);
			if (text == null)
			{
				_logger.LogWarning("Unsupported source dialect: {SourceDialect}", sourceDialect);
				return null;
			}
			if (_settingsSchemasCache.TryGetValue(text, out SettingsSchema value))
			{
				_logger.LogDebug("Schema found in cache for: {NormalizedDialect}", text);
				return value;
			}
			string text2 = FindSchemaPath(text);
			if (text2 == null)
			{
				_logger.LogWarning("Settings schema file not found for dialect: {SourceDialect} (normalized: {NormalizedDialect})", sourceDialect, text);
				return null;
			}
			_logger.LogDebug("Loading schema from: {SchemaPath}", text2);
			string text3 = File.ReadAllText(text2);
			_logger.LogDebug("Schema file size: {Size} bytes", text3.Length);
			SettingsSchema settingsSchema = JsonConvert.DeserializeObject<SettingsSchema>(text3);
			if (settingsSchema != null)
			{
				_settingsSchemasCache[text] = settingsSchema;
				_logger.LogInformation("Successfully loaded schema for {SourceDialect} ({Count} settings)", sourceDialect, settingsSchema.Count);
			}
			else
			{
				_logger.LogWarning("JSON deserialization returned null for {SourceDialect}", sourceDialect);
			}
			return settingsSchema;
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "Failed to load settings schema for {SourceDialect}", sourceDialect);
			return null;
		}
	}

	private string? NormalizeSourceDialect(string dialect)
	{
		return SourceDialectExtensions.ParseDialect(dialect)?.ToString();
	}

	private string? FindSchemaPath(string normalizedDialect)
	{
		if (_settingsSchemasDirectory == null)
		{
			return null;
		}
		string text = Path.Combine(_settingsSchemasDirectory, normalizedDialect + ".json");
		if (!File.Exists(text))
		{
			return null;
		}
		return text;
	}

	private string? FindDefaultSchemasDirectory()
	{
		string baseDirectory = AppContext.BaseDirectory;
		List<string> defaultSettingsSchemaPaths = _appConfigurationService.GetDefaultSettingsSchemaPaths();
		foreach (string item in defaultSettingsSchemaPaths)
		{
			string fullPath = Path.GetFullPath(Path.Combine(baseDirectory, item));
			if (Directory.Exists(fullPath))
			{
				int num = Directory.GetFiles(fullPath, "*.json").Length;
				_logger.LogInformation("Found settings schemas at: {ResolvedPath} ({FileCount} files)", fullPath, num);
				return fullPath;
			}
		}
		_logger.LogWarning("Settings schemas directory not found. Searched base directory: {BaseDir}, Searched relative paths: {RelativePaths}", baseDirectory, string.Join(", ", defaultSettingsSchemaPaths));
		return null;
	}

	public static List<string> GetSupportedDialects()
	{
		return SourceDialectExtensions.AllDialects;
	}
}
