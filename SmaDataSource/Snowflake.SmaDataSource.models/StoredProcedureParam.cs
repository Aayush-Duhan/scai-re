using System.Data;

namespace Snowflake.SmaDataSource.models;

public class StoredProcedureParam
{
	public string ParameterName { get; set; }

	public DbType DbType { get; set; }

	public object Value { get; set; }
}
