using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Mobilize.Common.Controller.Interfaces;
using Mobilize.Common.Utils.LoggerUtils;

namespace Mobilize.Common.Controller;

public class ConversionStatusUpdateTask : IInitializationTask
{
	private const string ConversionStatusDirectoryKey = "ConversionStatusDirectory";

	private readonly IConversionStatusService conversionStatusService;

	private readonly ILogger logger;

	public string Name { get; }

	public ConversionStatusUpdateTask(IConversionStatusService conversionStatusService, ILogger logger)
	{
		this.conversionStatusService = conversionStatusService;
		this.logger = logger;
		Name = "ConversionStatusUpdateTask";
	}

	public async Task<bool> InitializeAsync(Action<string, string> resultCallback = null)
	{
		_ = 1;
		try
		{
			List<Dictionary<string, string>> list = await conversionStatusService.FetchConversionStatusDataAsync();
			if (list == null)
			{
				logger?.LogError("No conversion status data found.");
				return false;
			}
			string filePath = conversionStatusService.GetCsvFilePath();
			bool num = await conversionStatusService.WriteConversionStatusDataToCsvAsync(list, filePath);
			if (num && resultCallback != null)
			{
				string directoryName = Path.GetDirectoryName(filePath);
				resultCallback("ConversionStatusDirectory", directoryName);
				logger?.LogInfo("Conversion status CSV file written to directory: " + directoryName);
			}
			return num;
		}
		catch (Exception exception)
		{
			logger?.LogError(exception, "An error occurred while updating the CSV file.");
			return false;
		}
	}
}
