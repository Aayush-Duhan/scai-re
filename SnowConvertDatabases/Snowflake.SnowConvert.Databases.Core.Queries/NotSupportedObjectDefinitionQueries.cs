using System;
using System.Collections.Generic;
using Snowflake.SnowConvert.Databases.Abstractions.Models;
using Snowflake.SnowConvert.Databases.Abstractions.Queries;

namespace Snowflake.SnowConvert.Databases.Core.Queries;

public class NotSupportedObjectDefinitionQueries : IObjectDefinitionQueries
{
	public IEnumerable<ParameterizedQuery> GetDatabaseDefinitionQuery(ObjectSelector objectSelector)
	{
		throw new NotImplementedException();
	}

	public IEnumerable<ParameterizedQuery> GetSchemaDefinitionQuery(ObjectSelector objectSelector)
	{
		throw new NotImplementedException();
	}

	public IEnumerable<ParameterizedQuery> GetTableDefinitionQuery(ObjectSelector objectSelector)
	{
		throw new NotImplementedException();
	}

	public IEnumerable<ParameterizedQuery> GetViewDefinitionQuery(ObjectSelector objectSelector)
	{
		throw new NotImplementedException();
	}

	public IEnumerable<ParameterizedQuery> GetMaterializedViewDefinitionQueries(ObjectSelector objectSelector)
	{
		throw new NotImplementedException();
	}

	public IEnumerable<ParameterizedQuery> GetProcedureDefinitionQuery(ObjectSelector objectSelector)
	{
		throw new NotImplementedException();
	}

	public IEnumerable<ParameterizedQuery> GetFunctionDefinitionQuery(ObjectSelector objectSelector)
	{
		throw new NotImplementedException();
	}

	public IEnumerable<ParameterizedQuery> GetSequenceDefinitionQuery(ObjectSelector objectSelector)
	{
		throw new NotImplementedException();
	}

	public IEnumerable<ParameterizedQuery> GetTableTypeDefinitionQuery(ObjectSelector objectSelector)
	{
		throw new NotImplementedException();
	}

	public IEnumerable<ParameterizedQuery> GetTriggerDefinitionQuery(ObjectSelector objectSelector)
	{
		throw new NotImplementedException();
	}
}
