using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Snowflake.DataMigrator.Core.DbExecutors;
using Snowflake.DataMigrator.Core.Infrastructure;

namespace Snowflake.DataMigrator.Core.CopyIntoService;

public class SqlServerCopyIntoService : BaseCopyIntoService
{
	public SqlServerCopyIntoService([FromKeyedServices("snowflake")] IDbExecutor dbExecutor, ILogger<BaseCopyIntoService> logger)
		: base(dbExecutor, logger)
	{
	}

	public override string GenerateCopyIntoQuery(CopyIntoSettings settings)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string value = SnowflakeIdentifierHelper.NormalizeIdentifier(settings.TableMetadata.TargetSchema) + "." + SnowflakeIdentifierHelper.NormalizeIdentifier(settings.TableMetadata.TargetName);
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(10, 1, stringBuilder2);
		handler.AppendLiteral("COPY INTO ");
		handler.AppendFormatted(value);
		stringBuilder3.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(11, 1, stringBuilder2);
		handler.AppendLiteral("FROM '@~/");
		handler.AppendFormatted(settings.StagePath);
		handler.AppendLiteral("/'");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder.Append("FILE_FORMAT = (");
		BaseCopyIntoService.AddFileFormatOptions(settings, stringBuilder);
		stringBuilder.AppendLine(")");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(8, 1, stringBuilder2);
		handler.AppendLiteral("PURGE = ");
		handler.AppendFormatted(BaseCopyIntoService.FormatValue(settings.Purge));
		stringBuilder5.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder2);
		handler.AppendLiteral("MATCH_BY_COLUMN_NAME = ");
		handler.AppendFormatted(BaseCopyIntoService.FormatValue(settings.MatchByColumnName));
		handler.AppendLiteral(";");
		stringBuilder6.Append(ref handler);
		return stringBuilder.ToString();
	}
}
