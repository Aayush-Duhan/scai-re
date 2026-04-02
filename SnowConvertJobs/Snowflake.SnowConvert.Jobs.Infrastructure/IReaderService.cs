using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Jobs.Infrastructure;

public interface IReaderService
{
	Result<TModel> Read<TModel>(string fileFullPath);
}
