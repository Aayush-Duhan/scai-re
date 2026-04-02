using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Snowflake.DataMigrator.Core.DbExecutors;
using Snowflake.DataMigrator.Core.Extraction;
using Snowflake.DataMigrator.Core.Infrastructure;

namespace Snowflake.DataMigrator.Core.CopyIntoService;

public class RedshiftCopyIntoService : BaseCopyIntoService
{
	private readonly MigrationSettings _migrationSettings;

	private readonly IColumnCastingProvider _columnCastingProvider;

	public RedshiftCopyIntoService([FromKeyedServices("snowflake")] IDbExecutor dbExecutor, ILogger<RedshiftCopyIntoService> logger, [FromKeyedServices("LOAD")] IColumnCastingProvider columnCastingProvider, MigrationSettings migrationSettings)
		: base(dbExecutor, logger)
	{
		_migrationSettings = migrationSettings;
		_columnCastingProvider = columnCastingProvider;
	}

	public override string GenerateCopyIntoQuery(CopyIntoSettings settings)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string value = settings.TableMetadata.TargetSchema + "." + settings.TableMetadata.TargetName;
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(10, 1, stringBuilder2);
		handler.AppendLiteral("COPY INTO ");
		handler.AppendFormatted(value);
		stringBuilder3.AppendLine(ref handler);
		stringBuilder.AppendLine(GetFromClause(settings.TableMetadata));
		stringBuilder.Append("FILE_FORMAT = (");
		BaseCopyIntoService.AddFileFormatOptions(settings, stringBuilder);
		stringBuilder.AppendLine(")");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
		handler.AppendLiteral("PURGE = ");
		handler.AppendFormatted(BaseCopyIntoService.FormatValue(settings.Purge));
		handler.AppendLiteral(";");
		stringBuilder4.Append(ref handler);
		return stringBuilder.ToString();
	}

	private string GetFromClause(TableMetadata tableMetadata)
	{
		TableMetadataRedshift tableMetadataRedshift = (TableMetadataRedshift)tableMetadata;
		string value = $"{_migrationSettings.SnowflakeSettings.Stage.Database}.{_migrationSettings.SnowflakeSettings.Stage.Schema}.{_migrationSettings.SnowflakeSettings.Stage.Name}/{tableMetadataRedshift.TargetSchema}/{tableMetadataRedshift.TargetName}/";
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("FROM (");
		stringBuilder.AppendLine("SELECT");
		stringBuilder.AppendLine(string.Join(',', _columnCastingProvider.GetCastExpressions(tableMetadataRedshift.Columns)));
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(8, 1, stringBuilder2);
		handler.AppendLiteral("FROM '@");
		handler.AppendFormatted(value);
		handler.AppendLiteral("'");
		stringBuilder2.AppendLine(ref handler);
		stringBuilder.AppendLine(")");
		return stringBuilder.ToString();
	}
}
