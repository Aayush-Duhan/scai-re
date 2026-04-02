using Snowflake.DataMigrator.Core.DbExecutors;

namespace Snowflake.DataMigrator.Core.CompatibilityChecking.Interfaces;

public interface IDataTypeCheck : ICheck
{
	IDbExecutor DbExecutor { get; }

	string TypeName { get; }

	string Script { get; }
}
