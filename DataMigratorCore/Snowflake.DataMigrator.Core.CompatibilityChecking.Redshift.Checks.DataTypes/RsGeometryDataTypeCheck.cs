using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Snowflake.DataMigrator.Core.DbExecutors;

namespace Snowflake.DataMigrator.Core.CompatibilityChecking.Redshift.Checks.DataTypes;

public sealed class RsGeometryDataTypeCheck : RsComplexDataTypeCheck
{
	public override string TypeName => "GEOMETRY";

	public override string Warning => "Snowflake only supports 2D shapes.";

	public override string Script => "\r\nSELECT\r\n    COUNT(*) as invalid_records\r\nFROM\r\n    {0}.{1}\r\nWHERE\r\n    ST_NDims({2}) > 2;\r\n";

	public RsGeometryDataTypeCheck([FromKeyedServices("redshift")] IDbExecutor dbExecutor, ILogger<RsGeometryDataTypeCheck> logger)
		: base(dbExecutor, logger)
	{
	}
}
