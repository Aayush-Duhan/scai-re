using System;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Mobilize.Common.Controller.Interfaces;
using Mobilize.Common.Controller.Model;
using Snowflake.SnowConvert.Cli.Services.Updates.Models;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace Snowflake.SnowConvert.Cli.Services.Updates;

public class ApplicationUpdateService : IApplicationUpdateService
{
	private readonly ILogger _logger;

	private readonly IConfiguration _configuration;

	private readonly HttpClient _httpClient;

	private readonly IVersionInfoProvider _versionInfoProvider;

	private readonly IDeserializer _yamlDeserializer;

	private readonly IPlatformUtils _platformUtils;

	private readonly string? _cacheDirectory;

	private static readonly TimeSpan RequestTimeout = TimeSpan.FromSeconds(10L);

	private static readonly TimeSpan CacheExpiry = TimeSpan.FromHours(24);

	private const string CacheFileName = "update_cache.json";

	private const string ScaiConfigDir = ".scai";

	private const string CacheDir = "cache";

	private string? CacheDirectory => _cacheDirectory ?? GetDefaultCacheDirectory();

	private string? CacheFilePath
	{
		get
		{
			if (CacheDirectory == null)
			{
				return null;
			}
			return Path.Combine(CacheDirectory, "update_cache.json");
		}
	}

	private static string? GetDefaultCacheDirectory()
	{
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
		if (string.IsNullOrWhiteSpace(folderPath) || !Path.IsPathRooted(folderPath))
		{
			return null;
		}
		return Path.Combine(folderPath, ".scai", "cache");
	}

	public ApplicationUpdateService(ILogger logger, IVersionInfoProvider versionInfoProvider, IConfiguration configuration, IHttpClientFactory httpClientFactory, IPlatformUtils platformUtils, string? cacheDirectory = null)
	{
		_logger = logger;
		_configuration = configuration;
		_httpClient = httpClientFactory.CreateClient("ApplicationUpdateService");
		_httpClient.Timeout = RequestTimeout;
		_versionInfoProvider = versionInfoProvider;
		_platformUtils = platformUtils;
		_cacheDirectory = cacheDirectory;
		_yamlDeserializer = new DeserializerBuilder().WithNamingConvention(CamelCaseNamingConvention.Instance).Build();
	}

	public async Task<UpdateInfo?> CheckForUpdatesAsync()
	{
		try
		{
			_logger.LogDebug("Checking for application updates...");
			if (TryGetCachedUpdateInfo(out UpdateInfo updateInfo))
			{
				_logger.LogDebug("Using cached update check result");
				return updateInfo;
			}
			UpdateInfo updateInfo2 = await FetchUpdateInfoFromServerAsync();
			SaveUpdateInfoToCache(updateInfo2);
			return updateInfo2;
		}
		catch (Exception ex) when (((ex is HttpRequestException || ex is TaskCanceledException) ? 1 : 0) != 0)
		{
			_logger.LogDebug(ex, "Network error or timeout while checking for updates");
			return null;
		}
		catch (Exception exception)
		{
			_logger.LogWarning(exception, "Error checking for updates");
			return null;
		}
	}

	internal async Task<UpdateInfo?> FetchUpdateInfoFromServerAsync()
	{
		string text = _configuration["artifact_repo_base"];
		string metadataFileName = _platformUtils.GetMetadataFileName();
		if (string.IsNullOrEmpty(text))
		{
			_logger.LogWarning("Update server URL is not configured");
			return null;
		}
		Uri baseUri = new Uri(text);
		Uri uri = new Uri(baseUri, metadataFileName);
		_logger.LogDebug("Fetching update metadata from: {Url}", uri);
		HttpResponseMessage httpResponseMessage = await _httpClient.GetAsync(uri);
		if (!httpResponseMessage.IsSuccessStatusCode)
		{
			_logger.LogDebug("No update metadata found (HTTP {StatusCode})", httpResponseMessage.StatusCode);
			return null;
		}
		string input = await httpResponseMessage.Content.ReadAsStringAsync();
		VersionMetadata versionMetadata = _yamlDeserializer.Deserialize<VersionMetadata>(input);
		if (string.IsNullOrEmpty(versionMetadata?.Version))
		{
			_logger.LogError("Invalid metadata file format");
			return null;
		}
		string appVersion = _versionInfoProvider.GetVersionInfo().AppVersion;
		if (IsNewerVersion(appVersion, versionMetadata.Version))
		{
			_logger.LogInformation("New version available: {NewVersion} (current: {CurrentVersion})", versionMetadata.Version, appVersion);
			return new UpdateInfo
			{
				Version = versionMetadata.Version,
				ReleaseDate = versionMetadata.ReleaseDate,
				DownloadUrl = new Uri(baseUri, versionMetadata.Path).ToString()
			};
		}
		_logger.LogDebug("Application is up to date (current: {CurrentVersion})", appVersion);
		return null;
	}

	private bool TryGetCachedUpdateInfo(out UpdateInfo? updateInfo)
	{
		updateInfo = null;
		try
		{
			if (CacheFilePath == null || !File.Exists(CacheFilePath))
			{
				return false;
			}
			UpdateCheckCache updateCheckCache = JsonSerializer.Deserialize<UpdateCheckCache>(File.ReadAllText(CacheFilePath));
			if (updateCheckCache == null)
			{
				return false;
			}
			if (DateTime.UtcNow - updateCheckCache.CheckedAt > CacheExpiry)
			{
				_logger.LogDebug("Update cache expired, will refresh");
				return false;
			}
			AppVersionInfo versionInfo = _versionInfoProvider.GetVersionInfo();
			if (updateCheckCache.AppVersion != versionInfo.AppVersion)
			{
				_logger.LogDebug("App version changed since last cache, will refresh");
				return false;
			}
			updateInfo = updateCheckCache.UpdateInfo;
			return true;
		}
		catch (Exception exception)
		{
			_logger.LogDebug(exception, "Error reading update cache, will refresh");
			return false;
		}
	}

	private void SaveUpdateInfoToCache(UpdateInfo? updateInfo)
	{
		try
		{
			if (CacheDirectory == null || CacheFilePath == null)
			{
				_logger.LogDebug("Cache directory path could not be determined, skipping cache save");
				return;
			}
			if (!Directory.Exists(CacheDirectory))
			{
				Directory.CreateDirectory(CacheDirectory);
			}
			AppVersionInfo versionInfo = _versionInfoProvider.GetVersionInfo();
			string contents = JsonSerializer.Serialize(new UpdateCheckCache
			{
				CheckedAt = DateTime.UtcNow,
				AppVersion = versionInfo.AppVersion,
				UpdateInfo = updateInfo
			}, new JsonSerializerOptions
			{
				WriteIndented = true
			});
			File.WriteAllText(CacheFilePath, contents);
			_logger.LogDebug("Update check result cached successfully");
		}
		catch (Exception exception)
		{
			_logger.LogDebug(exception, "Error saving update cache");
		}
	}

	private bool IsNewerVersion(string currentVersion, string remoteVersion)
	{
		try
		{
			return VersionUtils.IsNewerVersion(currentVersion, remoteVersion);
		}
		catch (Exception exception)
		{
			_logger.LogWarning(exception, "Error comparing versions: {Current} vs {Remote}", currentVersion, remoteVersion);
			return false;
		}
	}
}
