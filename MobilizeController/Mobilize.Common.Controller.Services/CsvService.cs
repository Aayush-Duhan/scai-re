using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using CsvHelper;
using Mobilize.Common.Controller.Interfaces;
using Mobilize.Common.Utils.LoggerUtils;

namespace Mobilize.Common.Controller.Services;

public class CsvService : ICsvService
{
	private readonly ILogger logger;

	public CsvService(ILogger logger)
	{
		this.logger = logger;
	}

	public async Task<bool> WriteToCsvAsync(string filePath, List<Dictionary<string, string>> data)
	{
		if (data == null || data.Count == 0)
		{
			logger?.LogWarning("No data to write to CSV file.");
			return false;
		}
		try
		{
			bool result;
			await using (StreamWriter writer = new StreamWriter(filePath))
			{
				bool flag;
				await using (CsvWriter csvWriter = new CsvWriter(writer, CultureInfo.InvariantCulture))
				{
					if (data.Count > 0)
					{
						foreach (string key in data[0].Keys)
						{
							csvWriter.WriteField(key);
						}
						await csvWriter.NextRecordAsync();
					}
					int count = 0;
					foreach (Dictionary<string, string> datum in data)
					{
						foreach (string key2 in data[0].Keys)
						{
							if (datum.TryGetValue(key2, out var value))
							{
								csvWriter.WriteField(value);
							}
							else
							{
								csvWriter.WriteField(string.Empty);
							}
						}
						await csvWriter.NextRecordAsync();
						count++;
					}
					logger?.LogInfo($"Successfully wrote {count} items to {filePath}");
					flag = true;
				}
				result = flag;
			}
			return result;
		}
		catch (Exception exception)
		{
			logger?.LogError(exception, "Error writing to CSV file: " + filePath);
			return false;
		}
	}
}
