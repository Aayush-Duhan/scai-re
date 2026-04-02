using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Jobs.Infrastructure.Common;

public abstract class WriterServiceBase<TModel> : IWriterService<TModel>
{
	protected readonly ILogger Logger;

	public WriterServiceBase(ILogger logger)
	{
		Logger = logger;
	}

	public abstract Result Write(TModel model, string fileFullPath);
}
