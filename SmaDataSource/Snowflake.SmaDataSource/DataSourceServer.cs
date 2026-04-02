using System;
using Mobilize.Common.ElectronCGIAdapter;
using Snowflake.SmaDataSource.enums;
using Snowflake.SmaDataSource.interfaces;
using Snowflake.SmaDataSource.models;

namespace Snowflake.SmaDataSource;

public class DataSourceServer : ICgiServer
{
	public string Prefix => "dataSource";

	public void SubscribeConnection(IExecutionConnection connection)
	{
		SubscribeConnectToDataSource(connection);
		SubscribeConnectAsyncToDataSource(connection);
	}

	private void SubscribeConnectToDataSource(IExecutionConnection connection)
	{
		connection.On("connectToDataSource", delegate(Credentials credentials)
		{
			try
			{
				if (credentials.DatabaseType == "Snowflake")
				{
					return ((IDataSource)SnowflakeDataSource.GetInstance()).Connect((ICredentials)credentials);
				}
				return new DataSourceOperationResult
				{
					Status = DataSourceConnectionStatus.Error.ToString(),
					Message = $"Database type {credentials.DatabaseType} is not supported"
				};
			}
			catch (Exception ex)
			{
				return new DataSourceOperationResult
				{
					Status = DataSourceConnectionStatus.Error.ToString(),
					Message = ex.Message
				};
			}
		});
	}

	private void SubscribeConnectAsyncToDataSource(IExecutionConnection connection)
	{
		try
		{
			connection.OnAsync("connectAsyncToDataSource", async delegate(Credentials credentials)
			{
				try
				{
					if (credentials.DatabaseType == "Snowflake")
					{
						return await ((IDataSource)SnowflakeDataSource.GetInstance()).ConnectAsync((ICredentials)credentials);
					}
					return new DataSourceOperationResult
					{
						Status = DataSourceConnectionStatus.Error.ToString(),
						Message = $"Database type {credentials.DatabaseType} is not supported"
					};
				}
				catch (Exception ex2)
				{
					return new DataSourceOperationResult
					{
						Status = DataSourceConnectionStatus.Error.ToString(),
						Message = ex2.Message
					};
				}
			});
		}
		catch (Exception ex)
		{
			Console.WriteLine("[WARNING] Failed to subscribe async handler for 'connectAsyncToDataSource': " + ex.Message);
		}
	}
}
