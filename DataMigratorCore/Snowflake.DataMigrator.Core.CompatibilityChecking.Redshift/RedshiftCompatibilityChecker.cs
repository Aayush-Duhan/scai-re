using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Snowflake.DataMigrator.Core.CompatibilityChecking.Interfaces;
using Snowflake.DataMigrator.Core.Infrastructure;

namespace Snowflake.DataMigrator.Core.CompatibilityChecking.Redshift;

public class RedshiftCompatibilityChecker([FromKeyedServices("redshift")] IEnumerable<ICheck> compatibilityChecks) : ICompatibilityChecker
{
	public IEnumerable<ICheck> CompatibilityChecks { get; } = compatibilityChecks;

	public async Task<bool> CheckTable(TableMetadata table)
	{
		bool checkSucceeded = true;
		foreach (ICheck compatibilityCheck in CompatibilityChecks)
		{
			compatibilityCheck.TableMetadata = table;
			if (compatibilityCheck.ShouldCheck())
			{
				((TableMetadataRedshift)table).RequiresUnloadTransformation = true;
				((TableMetadataRedshift)table).RequiresLoadTransformation = true;
				if (!(await compatibilityCheck.Check()))
				{
					checkSucceeded = false;
				}
			}
		}
		return checkSucceeded;
	}
}
