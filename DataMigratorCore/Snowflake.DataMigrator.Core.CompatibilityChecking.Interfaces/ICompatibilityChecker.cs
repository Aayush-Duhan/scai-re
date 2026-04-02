using System.Collections.Generic;
using System.Threading.Tasks;
using Snowflake.DataMigrator.Core.Infrastructure;

namespace Snowflake.DataMigrator.Core.CompatibilityChecking.Interfaces;

public interface ICompatibilityChecker
{
	IEnumerable<ICheck> CompatibilityChecks { get; }

	Task<bool> CheckTable(TableMetadata table);
}
