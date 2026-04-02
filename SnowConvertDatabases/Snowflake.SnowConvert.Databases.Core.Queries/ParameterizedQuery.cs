using System.Collections.Generic;

namespace Snowflake.SnowConvert.Databases.Core.Queries;

public class ParameterizedQuery
{
	public string Query { get; set; }

	public Dictionary<string, object> Parameters { get; }

	public bool IsEmpty => string.IsNullOrWhiteSpace(Query);

	public ParameterizedQuery(string query, Dictionary<string, object>? parameters = null)
	{
		Query = query;
		Parameters = parameters ?? new Dictionary<string, object>();
	}

	public ParameterizedQuery AddParameter(string name, object value)
	{
		string key = (name.StartsWith("@") ? name.Substring(1) : name);
		Parameters[key] = value;
		return this;
	}

	public ParameterizedQuery AddParameters(Dictionary<string, object> parameters)
	{
		foreach (KeyValuePair<string, object> parameter in parameters)
		{
			AddParameter(parameter.Key, parameter.Value);
		}
		return this;
	}

	public static ParameterizedQuery FromRawSql(string sql)
	{
		return new ParameterizedQuery(sql);
	}
}
