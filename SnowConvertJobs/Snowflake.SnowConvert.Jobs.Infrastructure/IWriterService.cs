using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Jobs.Infrastructure;

public interface IWriterService<TModel>
{
	Result Write(TModel model, string fileFullPath);
}
