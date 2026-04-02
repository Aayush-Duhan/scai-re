using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Snowflake.SmaDataSource.models;

namespace Snowflake.SmaDataSource.interfaces;

public interface IDataSource
{
	DataSourceOperationResult Connect(ICredentials credentials);

	Task<DataSourceOperationResult> ConnectAsync(ICredentials credentials);

	Task<DataSourceOperationResult> ExecuteQuery(string query, Guid connectionId, List<string>? parameters = null);
}
