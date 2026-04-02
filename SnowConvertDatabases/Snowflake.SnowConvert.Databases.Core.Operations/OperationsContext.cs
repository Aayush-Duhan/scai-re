using System.Threading;
using Snowflake.SnowConvert.Databases.Abstractions.Operations;

namespace Snowflake.SnowConvert.Databases.Core.Operations;

public abstract class OperationsContext : IOperationsContext
{
	private string connectionString = string.Empty;

	private CancellationToken cancellationToken;

	public virtual void InitializeContext(string connectionStr, CancellationToken cancellationTkn = default(CancellationToken))
	{
		connectionString = connectionStr;
		cancellationToken = cancellationTkn;
	}

	public string GetConnectionString()
	{
		return connectionString;
	}

	public CancellationToken GetCancellationToken()
	{
		return cancellationToken;
	}
}
