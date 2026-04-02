using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Snowflake.SnowConvert.Databases.Abstractions.Models;
using Snowflake.SnowConvert.Databases.Abstractions.Queries;
using Snowflake.SnowConvert.Databases.Redshift.Queries;
using Snowflake.SnowConvert.Databases.Snowflake.Queries;
using Snowflake.SnowConvert.Databases.SqlServer.Queries;

namespace Snowflake.SnowConvert.Databases.Abstractions;

public static class DatabaseCapabilities
{
	private static readonly FrozenDictionary<DbType, IMetadataQueries> MetadataQueries = new Dictionary<DbType, IMetadataQueries>
	{
		[DbType.SqlServer] = new SqlServerMetadataQueries(),
		[DbType.Redshift] = new RedshiftMetadataQueries(),
		[DbType.Snowflake] = new SnowflakeMetadataQueries()
	}.ToFrozenDictionary();

	public static readonly FrozenSet<DbType> SourceDatabaseTypes = new DbType[2]
	{
		DbType.SqlServer,
		DbType.Redshift
	}.ToFrozenSet();

	public static readonly string SourceDatabaseTypesDisplayString = string.Join(", ", SourceDatabaseTypes.Select((DbType d) => d.ToString()));

	public static bool IsSourceDatabase(DbType dbType)
	{
		return SourceDatabaseTypes.Contains(dbType);
	}

	public static IReadOnlySet<TopLevelObjectType> GetSupportedObjectTypes(DbType dbType)
	{
		return MetadataQueries[dbType].SupportedObjectTypes;
	}

	public static bool HasMetadataSupport(DbType dbType)
	{
		return MetadataQueries.ContainsKey(dbType);
	}
}
