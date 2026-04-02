using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mobilize.Common.Controller.Interfaces;

public interface ICsvService
{
	Task<bool> WriteToCsvAsync(string filePath, List<Dictionary<string, string>> data);
}
