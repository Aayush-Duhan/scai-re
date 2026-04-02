using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Jobs.Infrastructure.Common;

public abstract class ReaderServiceBase : IReaderService
{
	protected readonly ILogger Logger;

	public ReaderServiceBase(ILogger logger)
	{
		Logger = logger;
	}

	public abstract Result<TModel> Read<TModel>(string fileFullPath);
}
