using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Mobilize.Common.Controller.Interfaces;
using Mobilize.Common.Utils.LoggerUtils;

namespace Mobilize.Common.Controller.Services;

public class ConversionStatusService : IConversionStatusService
{
	private const string DefaultCompanyFolder = "Snowflake Inc";

	private const string DefaultResultsFolder = "Conversion Status";

	private readonly string fileName;

	private readonly string companyFolder;

	private readonly string resultsFolder;

	private readonly string apiEndpoint;

	private readonly string assessmentApiUri;

	private readonly IHttpClient httpClient;

	private readonly ILogger logger;

	private readonly IFilePathProvider filePathProvider;

	private readonly ICsvService csvService;

	public ConversionStatusService(string assessmentApiUri, IHttpClient httpClient, ILogger logger, IFilePathProvider filePathProvider, ICsvService csvService, string fileName, string apiEndpoint, string companyFolder = "Snowflake Inc", string resultsFolder = "Conversion Status")
	{
		this.assessmentApiUri = assessmentApiUri;
		this.httpClient = httpClient;
		this.logger = logger;
		this.filePathProvider = filePathProvider;
		this.csvService = csvService;
		this.fileName = fileName;
		this.apiEndpoint = apiEndpoint;
		this.companyFolder = companyFolder;
		this.resultsFolder = resultsFolder;
	}

	public string GetCsvFilePath()
	{
		string applicationDataFolder = filePathProvider.GetApplicationDataFolder();
		string text = filePathProvider.CombinePath(applicationDataFolder, companyFolder, resultsFolder);
		filePathProvider.CreateDirectory(text);
		return filePathProvider.CombinePath(text, fileName);
	}

	public async Task<List<Dictionary<string, string>>> FetchConversionStatusDataAsync()
	{
		string requestUri = assessmentApiUri + apiEndpoint;
		using (HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, requestUri))
		{
			_ = 3;
			try
			{
				using (HttpResponseMessage response = await httpClient.SendAsync(request))
				{
					if (!response.IsSuccessStatusCode)
					{
						logger?.LogError($"Failed to fetch data. Status code: {response.StatusCode}");
						return null;
					}
					List<Dictionary<string, string>> result;
					await using (Stream responseStream = await response.Content.ReadAsStreamAsync())
					{
						JsonDocument jsonDocument = await JsonDocument.ParseAsync(responseStream);
						if (jsonDocument.RootElement.ValueKind != JsonValueKind.Array)
						{
							logger?.LogError("JSON response is not an array");
							result = null;
						}
						else
						{
							List<Dictionary<string, string>> list = new List<Dictionary<string, string>>();
							foreach (JsonElement item in jsonDocument.RootElement.EnumerateArray())
							{
								Dictionary<string, string> dictionary = new Dictionary<string, string>();
								foreach (JsonProperty item2 in item.EnumerateObject())
								{
									dictionary[item2.Name] = item2.Value.ToString();
								}
								list.Add(dictionary);
							}
							result = list;
						}
					}
					return result;
				}
				IL_03fd:;
			}
			catch (Exception exception)
			{
				logger?.LogError(exception, "Unexpected error when fetching conversion status data");
				return null;
			}
		}
		List<Dictionary<string, string>> result2;
		return result2;
	}

	public async Task<bool> WriteConversionStatusDataToCsvAsync(List<Dictionary<string, string>> data, string filePath)
	{
		if (data == null || data.Count == 0)
		{
			logger?.LogWarning("No conversion status data to write to CSV");
			return false;
		}
		return await csvService.WriteToCsvAsync(filePath, data);
	}
}
