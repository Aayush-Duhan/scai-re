using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Snowflake.Data.Client;
using Snowflake.SmaDataSource.enums;
using Snowflake.SmaDataSource.helpers;
using Snowflake.SmaDataSource.interfaces;
using Snowflake.SmaDataSource.models;

namespace Snowflake.SmaDataSource;

public class SnowflakeDataSource : IDataSource
{
	private static SnowflakeDataSource? _instance;

	protected readonly Dictionary<string, Dictionary<string, object>> ActiveConnections = new Dictionary<string, Dictionary<string, object>>();

	protected readonly Dictionary<Guid, string> ActiveConnectionStrings = new Dictionary<Guid, string>();

	public static SnowflakeDataSource GetInstance()
	{
		if (_instance == null)
		{
			_instance = new SnowflakeDataSource();
		}
		return _instance;
	}

	public DataSourceOperationResult Connect(ICredentials credentials)
	{
		Credentials credentials2 = credentials as Credentials;
		string text = JsonSerializer.Serialize(credentials2);
		Guid connectionId = Guid.NewGuid();
		try
		{
			if (credentials2 == null)
			{
				return InvalidCredentialsResponse();
			}
			if (ActiveConnections.TryGetValue(text, out Dictionary<string, object> value))
			{
				if (!(value["connection"] is SnowflakeDbConnection snowflakeDbConnection))
				{
					return InvalidCredentialsResponse();
				}
				if (snowflakeDbConnection.State == ConnectionState.Open && IsConnectionValidAsync(snowflakeDbConnection).Result.isValid && value.TryGetValue("connection_id", out var value2) && Guid.TryParse(value2.ToString(), out var result))
				{
					return ConnectionAlreadyOpenResponse(result);
				}
				RemoveActiveConnection(text, connectionId);
			}
			SnowflakeDbConnection snowflakeDbConnection2 = new SnowflakeDbConnection();
			snowflakeDbConnection2.ConnectionString = GetConnectionString(credentials2);
			snowflakeDbConnection2.Open();
			StoreActiveConnection(text, connectionId, credentials2, snowflakeDbConnection2);
			return GetConnectionResponse(snowflakeDbConnection2, text, connectionId);
		}
		catch (Exception ex)
		{
			RemoveActiveConnection(text, connectionId);
			return ConnectionErrorResponse(ex.Message);
		}
	}

	public async Task<DataSourceOperationResult> ConnectAsync(ICredentials credentials)
	{
		SnowflakeDbConnection connection = null;
		Credentials sfCredentials = credentials as Credentials;
		string credentialsString = JsonSerializer.Serialize(sfCredentials);
		Guid connectionId = Guid.NewGuid();
		try
		{
			if (sfCredentials == null)
			{
				return InvalidCredentialsResponse();
			}
			if (ActiveConnections.TryGetValue(credentialsString, out Dictionary<string, object> value))
			{
				if (!(value["connection"] is SnowflakeDbConnection snowflakeDbConnection))
				{
					return InvalidCredentialsResponse();
				}
				if (snowflakeDbConnection.State == ConnectionState.Open && IsConnectionValidAsync(snowflakeDbConnection).Result.isValid && value.TryGetValue("connection_id", out var value2) && Guid.TryParse(value2.ToString(), out var result))
				{
					return ConnectionAlreadyOpenResponse(result);
				}
				RemoveActiveConnection(credentialsString, connectionId);
			}
			connection = new SnowflakeDbConnection
			{
				ConnectionString = GetConnectionString(sfCredentials)
			};
			await connection.OpenAsync();
			StoreActiveConnection(credentialsString, connectionId, sfCredentials, connection);
			return GetConnectionResponse(connection, credentialsString, connectionId);
		}
		catch (Exception ex)
		{
			if (connection != null)
			{
				await connection.CloseAsync();
			}
			RemoveActiveConnection(credentialsString, connectionId);
			return ConnectionErrorResponse(ex.Message);
		}
	}

	public async Task<IpcResponse> ExecuteStoredProcedure(string spCall, Guid connectionId, List<StoredProcedureParam>? parameters = null)
	{
		List<Dictionary<string, object?>> result = new List<Dictionary<string, object>>();
		try
		{
			if (ActiveConnections.Count <= 0 || !ActiveConnectionStrings.TryGetValue(connectionId, out string value) || !ActiveConnections.TryGetValue(value, out Dictionary<string, object> value2))
			{
				return CreateIpcResponse(DataSourceConnectionStatus.Error.ToString(), "No active connection found.");
			}
			SnowflakeDbConnection snowflakeDbConnection = value2["connection"] as SnowflakeDbConnection;
			var (flag, text) = IsConnectionValidAsync(snowflakeDbConnection).Result;
			if (snowflakeDbConnection == null || snowflakeDbConnection.State != ConnectionState.Open || !flag)
			{
				return CreateIpcResponse(DataSourceConnectionStatus.Error.ToString(), "Invalid or closed connection. " + text);
			}
			await using DbCommand cmd = snowflakeDbConnection.CreateCommand();
			cmd.CommandText = spCall;
			if (parameters != null)
			{
				foreach (StoredProcedureParam parameter in parameters)
				{
					DbParameter dbParameter = cmd.CreateParameter();
					dbParameter.ParameterName = parameter.ParameterName;
					dbParameter.Value = parameter.Value;
					dbParameter.DbType = parameter.DbType;
					cmd.Parameters.Add(dbParameter);
				}
			}
			using IDataReader dataReader = await cmd.ExecuteReaderAsync();
			while (dataReader.Read())
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				for (int i = 0; i < dataReader.FieldCount; i++)
				{
					string name = dataReader.GetName(i);
					object value3 = (dataReader.IsDBNull(i) ? null : dataReader.GetValue(i));
					dictionary[name] = value3;
				}
				result.Add(dictionary);
			}
		}
		catch (Exception ex)
		{
			return CreateIpcResponse(DataSourceConnectionStatus.Error.ToString(), ex.Message);
		}
		return CreateIpcResponse(DataSourceConnectionStatus.Connected.ToString(), "Query executed successfully.", result.ToArray());
	}

	public async Task<IpcResponse> BeginTransaction(Guid connectionId)
	{
		if (ActiveConnections.Count <= 0 || !ActiveConnectionStrings.TryGetValue(connectionId, out string value) || !ActiveConnections.TryGetValue(value, out Dictionary<string, object> value2))
		{
			return CreateIpcResponse(DataSourceConnectionStatus.Error.ToString(), "No active connection found.");
		}
		SnowflakeDbConnection snowflakeDbConnection = value2["connection"] as SnowflakeDbConnection;
		var (flag, text) = IsConnectionValidAsync(snowflakeDbConnection).Result;
		if (snowflakeDbConnection == null || snowflakeDbConnection.State != ConnectionState.Open || !flag)
		{
			return CreateIpcResponse(DataSourceConnectionStatus.Error.ToString(), "Invalid or closed connection. " + text);
		}
		DbTransaction value3 = await snowflakeDbConnection.BeginTransactionAsync(IsolationLevel.ReadCommitted);
		return CreateIpcResponse(DataSourceConnectionStatus.Connected.ToString(), "Query executed successfully.", new Dictionary<string, object>[1]
		{
			new Dictionary<string, object> { { "transaction", value3 } }
		});
	}

	public async Task<IpcResponse> CommitTransaction(DbTransaction? dbTransaction, Guid connectionId)
	{
		if (dbTransaction == null)
		{
			return CreateIpcResponse(DataSourceConnectionStatus.Error.ToString(), "Invalid Transaction");
		}
		if (ActiveConnections.Count <= 0 || !ActiveConnectionStrings.TryGetValue(connectionId, out string value) || !ActiveConnections.TryGetValue(value, out Dictionary<string, object> value2))
		{
			return CreateIpcResponse(DataSourceConnectionStatus.Error.ToString(), "No active connection found.");
		}
		SnowflakeDbConnection snowflakeDbConnection = value2["connection"] as SnowflakeDbConnection;
		var (flag, text) = IsConnectionValidAsync(snowflakeDbConnection).Result;
		if (snowflakeDbConnection == null || snowflakeDbConnection.State != ConnectionState.Open || !flag)
		{
			return CreateIpcResponse(DataSourceConnectionStatus.Error.ToString(), "Invalid or closed connection. " + text);
		}
		await dbTransaction.CommitAsync();
		return CreateIpcResponse(DataSourceConnectionStatus.Connected.ToString(), "Query executed successfully.");
	}

	public async Task<IpcResponse> RollbackTransaction(DbTransaction? dbTransaction, Guid connectionId)
	{
		if (dbTransaction == null)
		{
			return CreateIpcResponse(DataSourceConnectionStatus.Error.ToString(), "Invalid Transaction");
		}
		if (ActiveConnections.Count <= 0 || !ActiveConnectionStrings.TryGetValue(connectionId, out string value) || !ActiveConnections.TryGetValue(value, out Dictionary<string, object> value2))
		{
			return CreateIpcResponse(DataSourceConnectionStatus.Error.ToString(), "No active connection found.");
		}
		SnowflakeDbConnection snowflakeDbConnection = value2["connection"] as SnowflakeDbConnection;
		var (flag, text) = IsConnectionValidAsync(snowflakeDbConnection).Result;
		if (snowflakeDbConnection == null || snowflakeDbConnection.State != ConnectionState.Open || !flag)
		{
			return CreateIpcResponse(DataSourceConnectionStatus.Error.ToString(), "Invalid or closed connection. " + text);
		}
		await dbTransaction.RollbackAsync();
		return CreateIpcResponse(DataSourceConnectionStatus.Connected.ToString(), "Query executed successfully.");
	}

	public IpcResponse ExecuteNonAsyncQuery(string query, Guid connectionId)
	{
		try
		{
			if (ActiveConnections.Count <= 0 || !ActiveConnectionStrings.TryGetValue(connectionId, out string value) || !ActiveConnections.TryGetValue(value, out Dictionary<string, object> value2))
			{
				return CreateIpcResponse(DataSourceConnectionStatus.Error.ToString(), "No active connection found.");
			}
			SnowflakeDbConnection snowflakeDbConnection = value2["connection"] as SnowflakeDbConnection;
			var (flag, text) = IsConnectionValidAsync(snowflakeDbConnection).Result;
			if (snowflakeDbConnection == null || snowflakeDbConnection.State != ConnectionState.Open || !flag)
			{
				return CreateIpcResponse(DataSourceConnectionStatus.Error.ToString(), "Invalid or closed connection. " + text);
			}
			using DbCommand dbCommand = snowflakeDbConnection.CreateCommand();
			dbCommand.CommandText = query;
			dbCommand.ExecuteNonQuery();
			return CreateIpcResponse(DataSourceConnectionStatus.Connected.ToString(), "Query executed successfully.");
		}
		catch (Exception ex)
		{
			return CreateIpcResponse(DataSourceConnectionStatus.Error.ToString(), ex.Message);
		}
	}

	public async Task<IpcResponse> ExecuteQuery(string query, Guid connectionId)
	{
		_ = 1;
		try
		{
			if (ActiveConnections.Count <= 0 || !ActiveConnectionStrings.TryGetValue(connectionId, out string value) || !ActiveConnections.TryGetValue(value, out Dictionary<string, object> value2))
			{
				return CreateIpcResponse(DataSourceConnectionStatus.Error.ToString(), "No active connection found.");
			}
			SnowflakeDbConnection snowflakeDbConnection = value2["connection"] as SnowflakeDbConnection;
			var (flag, text) = IsConnectionValidAsync(snowflakeDbConnection).Result;
			if (snowflakeDbConnection == null || snowflakeDbConnection.State != ConnectionState.Open || !flag)
			{
				return CreateIpcResponse(DataSourceConnectionStatus.Error.ToString(), "Invalid or closed connection. " + text);
			}
			IpcResponse result;
			await using (DbCommand cmd = snowflakeDbConnection.CreateCommand())
			{
				cmd.CommandText = query;
				await cmd.ExecuteNonQueryAsync();
				result = CreateIpcResponse(DataSourceConnectionStatus.Connected.ToString(), "Query executed successfully.");
			}
			return result;
		}
		catch (Exception ex)
		{
			return CreateIpcResponse(DataSourceConnectionStatus.Error.ToString(), ex.Message);
		}
	}

	public async Task<DataSourceOperationResult> ExecuteQuery(string query, Guid connectionId, List<string>? parameters = null)
	{
		if (ActiveConnections.Count <= 0 || !ActiveConnectionStrings.TryGetValue(connectionId, out string value) || !ActiveConnections.TryGetValue(value, out Dictionary<string, object> value2))
		{
			return CreateIpcResponse(DataSourceConnectionStatus.Error.ToString(), "No active connection found.");
		}
		SnowflakeDbConnection snowflakeDbConnection = value2["connection"] as SnowflakeDbConnection;
		var (flag, text) = IsConnectionValidAsync(snowflakeDbConnection).Result;
		if (snowflakeDbConnection == null || snowflakeDbConnection.State != ConnectionState.Open || !flag)
		{
			return CreateIpcResponse(DataSourceConnectionStatus.Error.ToString(), "Invalid or closed connection. " + text);
		}
		DataSourceOperationResult result2;
		await using (DbCommand command = snowflakeDbConnection.CreateCommand())
		{
			command.CommandText = query;
			if (parameters != null)
			{
				foreach (string parameter in parameters)
				{
					DbParameter dbParameter = command.CreateParameter();
					dbParameter.Value = (string.IsNullOrEmpty(parameter) ? ((IConvertible)DBNull.Value) : ((IConvertible)parameter));
					command.Parameters.Add(dbParameter);
				}
			}
			try
			{
				DataSourceOperationResult dataSourceOperationResult;
				await using (DbDataReader reader = await command.ExecuteReaderAsync())
				{
					List<Dictionary<string, object>> result = new List<Dictionary<string, object>>();
					while (await reader.ReadAsync())
					{
						Dictionary<string, object> dictionary = new Dictionary<string, object>();
						for (int i = 0; i < reader.FieldCount; i++)
						{
							string key = reader.GetName(i) ?? $"Column{i}";
							object value3 = (reader.IsDBNull(i) ? null : reader.GetValue(i));
							dictionary[key] = value3;
						}
						result.Add(dictionary);
					}
					dataSourceOperationResult = CreateIpcResponse(DataSourceConnectionStatus.Connected.ToString(), "Query executed successfully.", result.ToArray());
				}
				result2 = dataSourceOperationResult;
			}
			catch (Exception ex)
			{
				result2 = CreateIpcResponse(DataSourceConnectionStatus.Error.ToString(), ex.Message);
			}
		}
		return result2;
	}

	public Dictionary<string, string> GetConnectionDetails(Guid connectionId)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (ActiveConnections.Count <= 0 || !ActiveConnectionStrings.TryGetValue(connectionId, out string value) || !ActiveConnections.TryGetValue(value, out Dictionary<string, object> value2))
		{
			return dictionary;
		}
		if (!(value2["credentials"] is Credentials credentials))
		{
			return dictionary;
		}
		dictionary["account"] = credentials.Account ?? string.Empty;
		dictionary["user"] = credentials.User ?? string.Empty;
		dictionary["database"] = credentials.Database ?? string.Empty;
		dictionary["schema"] = credentials.Schema ?? string.Empty;
		dictionary["warehouse"] = credentials.Warehouse ?? string.Empty;
		dictionary["role"] = credentials.Role ?? string.Empty;
		return dictionary;
	}

	private IpcResponse GetConnectionResponse(SnowflakeDbConnection connection, string credentialsString, Guid connectionId)
	{
		var (flag, errorMessage) = IsConnectionValidAsync(connection).Result;
		if (connection.State == ConnectionState.Open && flag)
		{
			return ConnectionSuccessResponse(connectionId);
		}
		connection.CloseAsync();
		ActiveConnections.Remove(credentialsString);
		return ConnectionErrorResponse(errorMessage);
	}

	private void StoreActiveConnection(string credentialsString, Guid connectionId, Credentials sfCredentials, SnowflakeDbConnection connection)
	{
		Dictionary<string, object> value = new Dictionary<string, object>
		{
			["connection_id"] = connectionId,
			["credentials"] = sfCredentials,
			["connection"] = connection
		};
		ActiveConnections.Add(credentialsString, value);
		ActiveConnectionStrings.Add(connectionId, credentialsString);
	}

	private void RemoveActiveConnection(string credentialsString, Guid connectionId)
	{
		ActiveConnections.Remove(credentialsString);
		ActiveConnectionStrings.Remove(connectionId);
	}

	private static void AddConnectionStringKeyValue(string key, string? value, StringBuilder stringBuilder, string? stringBuilderKey = null)
	{
		if (value != null)
		{
			AppendConnectionStringValue(stringBuilderKey ?? key, value, stringBuilder);
		}
	}

	private static void AppendConnectionStringValue(string key, object value, StringBuilder stringBuilder)
	{
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(2, 2, stringBuilder);
		handler.AppendFormatted(key);
		handler.AppendLiteral("=");
		handler.AppendFormatted<object>(value);
		handler.AppendLiteral(";");
		stringBuilder.Append(ref handler);
	}

	private static void AddConnectionStringAuthenticationType(ICredentials credentials, StringBuilder stringBuilder)
	{
		if (credentials is Credentials { AuthenticationType: not null } credentials2)
		{
			switch (credentials2.AuthenticationType)
			{
			case "Password":
				AddConnectionStringKeyValue("password", credentials2.Password, stringBuilder);
				break;
			case "OAuth":
				AddConnectionStringKeyValue("pat", credentials2.Pat, stringBuilder, "token");
				break;
			case "SSO":
				AppendConnectionStringValue("authenticator", "externalbrowser", stringBuilder);
				break;
			}
		}
	}

	private static string GetConnectionString(ICredentials credentials)
	{
		if (!(credentials is Credentials credentials2))
		{
			return string.Empty;
		}
		return new ConnectionStringBuilder().Add("account", credentials2.Account).Add("user", credentials2.User).AddAuthentication(credentials)
			.Add("database", credentials2.Database)
			.Add("schema", credentials2.Schema)
			.Add("warehouse", credentials2.Warehouse)
			.Add("role", credentials2.Role)
			.ToString();
	}

	private static async Task<(bool isValid, string errorMessage)> IsConnectionValidAsync(SnowflakeDbConnection? connection)
	{
		_ = 1;
		try
		{
			if (connection == null || connection.State != ConnectionState.Open)
			{
				return (isValid: false, errorMessage: "Connection is not open.");
			}
			(bool isValid, string errorMessage) result;
			await using (DbCommand command = connection.CreateCommand())
			{
				command.CommandText = "SELECT 1";
				await command.ExecuteScalarAsync();
				result = (isValid: true, errorMessage: string.Empty);
			}
			return result;
		}
		catch (Exception ex)
		{
			return (isValid: false, errorMessage: ex.Message);
		}
	}

	private static IpcResponse InvalidCredentialsResponse()
	{
		return CreateIpcResponse(DataSourceConnectionStatus.Error.ToString(), "Invalid Credentials");
	}

	private static IpcResponse ConnectionAlreadyOpenResponse(Guid connectionId)
	{
		return CreateIpcResponse(DataSourceConnectionStatus.Connected.ToString(), "Connection already open.", new Dictionary<string, object>[1]
		{
			new Dictionary<string, object> { { "connection_id", connectionId } }
		});
	}

	private static IpcResponse ConnectionErrorResponse(string errorMessage)
	{
		return CreateIpcResponse(DataSourceConnectionStatus.Error.ToString(), errorMessage);
	}

	private static IpcResponse ConnectionSuccessResponse(Guid connectionId)
	{
		return CreateIpcResponse(DataSourceConnectionStatus.Connected.ToString(), "Connected successfully!", new Dictionary<string, object>[1]
		{
			new Dictionary<string, object> { { "connection_id", connectionId } }
		});
	}

	private static IpcResponse CreateIpcResponse(string status, string message, Dictionary<string, object?>[] data = null)
	{
		return new IpcResponse
		{
			Status = status,
			Message = message,
			Data = data
		};
	}
}
