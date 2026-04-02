using System.Threading;

namespace Snowflake.SnowConvert.Databases.Abstractions.Operations;

public interface IOperationsContext
{
	void InitializeContext(string connectionString, CancellationToken cancellationToken = default(CancellationToken));

	string GetConnectionString();

	CancellationToken GetCancellationToken();
}
