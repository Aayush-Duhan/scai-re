using System.Collections.Generic;
using Snowflake.SnowConvert.Databases.Abstractions.Models;
using Snowflake.SnowConvert.Databases.Core.Queries;

namespace Snowflake.SnowConvert.Databases.Abstractions.Queries;

public interface IObjectDefinitionQueries
{
	IEnumerable<ParameterizedQuery> GetDatabaseDefinitionQuery(ObjectSelector objectSelector);

	IEnumerable<ParameterizedQuery> GetSchemaDefinitionQuery(ObjectSelector objectSelector);

	IEnumerable<ParameterizedQuery> GetTableDefinitionQuery(ObjectSelector objectSelector);

	IEnumerable<ParameterizedQuery> GetViewDefinitionQuery(ObjectSelector objectSelector);

	IEnumerable<ParameterizedQuery> GetMaterializedViewDefinitionQueries(ObjectSelector objectSelector);

	IEnumerable<ParameterizedQuery> GetProcedureDefinitionQuery(ObjectSelector objectSelector);

	IEnumerable<ParameterizedQuery> GetFunctionDefinitionQuery(ObjectSelector objectSelector);

	IEnumerable<ParameterizedQuery> GetSequenceDefinitionQuery(ObjectSelector objectSelector);

	IEnumerable<ParameterizedQuery> GetTableTypeDefinitionQuery(ObjectSelector objectSelector);

	IEnumerable<ParameterizedQuery> GetTriggerDefinitionQuery(ObjectSelector objectSelector);
}
