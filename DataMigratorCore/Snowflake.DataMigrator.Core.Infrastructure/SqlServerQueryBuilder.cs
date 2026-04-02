using System.Collections.Generic;
using System.Threading.Tasks;

namespace Snowflake.DataMigrator.Core.Infrastructure;

public class SqlServerQueryBuilder : ISqlServerQueryBuilder, IQueryBuilder
{
	private readonly ICompatibilityHelper _compatibilityHelper;

	public SqlServerQueryBuilder(ICompatibilityHelper compatibilityHelper)
	{
		_compatibilityHelper = compatibilityHelper;
	}

	public async Task<string> BuildQueryAsync(string queryTemplate)
	{
		Dictionary<string, string> obj = await _compatibilityHelper.GetFunctionReplacementsAsync();
		string text = queryTemplate;
		foreach (KeyValuePair<string, string> item in obj)
		{
			text = text.Replace(item.Key, item.Value);
		}
		return text;
	}

	public Task<Dictionary<string, object>> BuildParameters(string tableEntries)
	{
		return Task.FromResult(new Dictionary<string, object> { { "TableEntries", tableEntries } });
	}

	public async Task<(string Query, Dictionary<string, object> Parameters)> BuildCompleteQueryAsync(string queryTemplate, string tableEntries)
	{
		return (Query: await BuildQueryAsync(queryTemplate), Parameters: await BuildParameters(tableEntries));
	}
}
