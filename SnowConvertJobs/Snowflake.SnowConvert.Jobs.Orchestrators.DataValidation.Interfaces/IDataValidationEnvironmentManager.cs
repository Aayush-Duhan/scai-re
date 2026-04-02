using System.Threading.Tasks;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.DataValidation.Interfaces;

public interface IDataValidationEnvironmentManager
{
	Task SetupPythonEnvironmentAsync();

	string GetPythonExecutablePath(string? pythonEnvPath = null);
}
