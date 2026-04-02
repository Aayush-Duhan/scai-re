using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Cli.Services.Reports;

public interface IDataValidationConfigFileReader
{
	Result<DataValidationConfigData> ReadConfig(string configFilePath);
}
