using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.SqlClient;

namespace Snowflake.DataMigrator.Core.Infrastructure.Extensions;

public static class SqlExceptionExtensions
{
	private static readonly HashSet<int> _defaultTransientErrors = new HashSet<int>
	{
		1204, 1205, 1222, 49918, 49919, 49920, 4060, 4221, 40143, 40613,
		40501, 40540, 40197, 42108, 42109, 10929, 10928, 10060, 997, 233
	};

	public static bool IsTransient(this SqlException ex)
	{
		return ex.Errors.Cast<SqlError>().Any((SqlError error) => _defaultTransientErrors.Contains(error.Number));
	}
}
