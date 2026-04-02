using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mobilize.Common.Controller.Interfaces;

public interface IConversionStatusService
{
	Task<List<Dictionary<string, string>>> FetchConversionStatusDataAsync();

	Task<bool> WriteConversionStatusDataToCsvAsync(List<Dictionary<string, string>> data, string filePath);

	string GetCsvFilePath();
}
