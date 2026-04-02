using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.DataMigrator.Core.DbExecutors;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Databases.Abstractions.Models;
using Snowflake.SnowConvert.Databases.Abstractions.Queries;
using Snowflake.SnowConvert.Databases.Core.Operations;
using Snowflake.SnowConvert.Databases.Core.Queries;
using Snowflake.SnowConvert.Databases.Redshift.Utils;

namespace Snowflake.SnowConvert.Databases.Redshift.Operations;

public class RedshiftObjectDefinitionOperations : DefaultObjectDefinitionOperations
{
	public RedshiftObjectDefinitionOperations(IQueryProvider queryProvider, IExecutorProvider executorProvider, ILogger<RedshiftObjectDefinitionOperations> logger)
		: base(queryProvider, executorProvider, logger)
	{
	}

	public override bool SupportsObjectType(TopLevelObjectType objectType)
	{
		return objectType switch
		{
			TopLevelObjectType.Database => true, 
			TopLevelObjectType.Schema => true, 
			TopLevelObjectType.Table => true, 
			TopLevelObjectType.View => true, 
			TopLevelObjectType.MaterializedView => true, 
			TopLevelObjectType.Procedure => true, 
			TopLevelObjectType.Function => false, 
			_ => false, 
		};
	}

	protected override async Task<string?> ExecuteObjectDefinitionQuery(ParameterizedQuery query, IDbExecutor executor)
	{
		List<Dictionary<string, object>> list = await executor.ExecuteQueryAsync(query.Query, query.Parameters);
		if (list.Count == 0 || list[0].Count == 0)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (object item in list.Select((Dictionary<string, object> row) => row.Values.First()))
		{
			if (item == null)
			{
				Logger.LogWarning("Expected DDL line to be non-null, but found null. Skipping this line.");
			}
			else
			{
				stringBuilder.AppendLine(item.ToString());
			}
		}
		return stringBuilder.ToString();
	}

	public override string FormatDdlStatement(string ddlStatement, ObjectSelector objectSelector)
	{
		TopLevelObjectType objectType = objectSelector.ObjectType;
		if ((uint)(objectType - 3) <= 1u)
		{
			string defaultSchema;
			if (string.IsNullOrWhiteSpace(objectSelector.ParentSchema))
			{
				Logger.LogWarning("ObjectSelector for {ObjectType} '{ObjectName}' does not have a schema specified. Defaulting to 'public'.", objectSelector.ObjectType, objectSelector.ObjectName);
				defaultSchema = "public";
			}
			else
			{
				defaultSchema = objectSelector.ParentSchema;
			}
			return RedshiftQueryUtils.GetSchemaQualifiedViewObjectName(ddlStatement, objectSelector.ObjectType, defaultSchema);
		}
		return ddlStatement;
	}
}
