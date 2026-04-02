using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;
using Snowflake.SnowConvert.Jobs.Services.Credentials.TomlManagers;
using Snowflake.SnowConvert.Results;
using Tomlyn.Model;

namespace Snowflake.SnowConvert.Jobs.Services.Credentials;

public class SnowflakeConnectionsProvider
{
	private readonly SnowflakeConnectionsTomlManager _connectionsManager;

	private readonly SnowflakeConfigTomlManager _configManager;

	private readonly ILogger<SnowflakeConnectionsProvider> _logger;

	public SnowflakeConnectionsProvider(SnowflakeConnectionsTomlManager connectionsManager, SnowflakeConfigTomlManager configManager, ILogger<SnowflakeConnectionsProvider> logger)
	{
		_connectionsManager = connectionsManager;
		_configManager = configManager;
		_logger = logger;
	}

	private (TomlTable Table, string Source)? TryGetTable<TModel>(string id, SnowflakeTomlFileManagerBase<TModel> manager, string sourceName) where TModel : IConnectionsTomlBaseModel, new()
	{
		if (!manager.Exists())
		{
			return null;
		}
		Result<TomlTable> result = manager.ReadConnections();
		if (result.Ok)
		{
			TomlTable? data = result.Data;
			if (data != null && data.TryGetValue(id, out object value) && value is TomlTable item)
			{
				_logger.LogDebug("Found connection '{ConnectionId}' in {Source}", id, sourceName);
				return (item, sourceName);
			}
		}
		return null;
	}

	public string? GetCredentialsFilePath()
	{
		if (_connectionsManager.Exists())
		{
			return _connectionsManager.GetFilePath(DbType.Snowflake);
		}
		return _configManager.GetFilePath(DbType.Snowflake);
	}

	public virtual bool ConfigFileExists()
	{
		return _configManager.Exists();
	}

	public virtual bool ConnectionsFileExists()
	{
		return _connectionsManager.Exists();
	}

	public virtual bool AnyConnectionFileExists()
	{
		if (!ConfigFileExists())
		{
			return ConnectionsFileExists();
		}
		return true;
	}

	public Result<TomlTable> ReadConnections()
	{
		if (_connectionsManager.Exists())
		{
			_logger.LogDebug("Reading credentials from connections.toml");
			return _connectionsManager.ReadConnections();
		}
		_logger.LogDebug("Reading credentials from config.toml");
		return _configManager.ReadConnections();
	}

	public Result SaveConnection(string connectionId, TomlTable connectionData)
	{
		if (_connectionsManager.Exists())
		{
			_logger.LogDebug("Saving connection {ConnectionId} to connections.toml", connectionId);
			return _connectionsManager.SaveConnection(connectionId, connectionData);
		}
		_logger.LogDebug("connections.toml not found, saving connection {ConnectionId} to config.toml", connectionId);
		return _configManager.SaveConnection(connectionId, connectionData);
	}

	public Result RenameConnection(string existingConnectionId, DbCredentialsToSave newCredentials)
	{
		if (_connectionsManager.Exists())
		{
			return _connectionsManager.RenameConnection(existingConnectionId, newCredentials);
		}
		return _configManager.RenameConnection(existingConnectionId, newCredentials);
	}

	public virtual Result<DbCredentials?> GetDefaultConnection()
	{
		Result<string> defaultConnectionName = _configManager.GetDefaultConnectionName();
		if (!defaultConnectionName.Ok)
		{
			return Result<DbCredentials>.Failure(defaultConnectionName.Error);
		}
		string data = defaultConnectionName.Data;
		if (string.IsNullOrEmpty(data))
		{
			_logger.LogDebug("No default connection name set in config.toml");
			return Result<DbCredentials>.Success(null);
		}
		_logger.LogDebug("Default connection name from config.toml: {ConnectionName}", data);
		return GetConnectionById(data);
	}

	public Result SetDefaultConnectionName(string connectionName)
	{
		_logger.LogDebug("Setting default_connection_name in config.toml to {ConnectionName}", connectionName);
		return _configManager.SetDefaultConnectionName(connectionName);
	}

	public Result<DbCredentials?> GetConnectionById(string connectionId)
	{
		if (string.IsNullOrEmpty(connectionId))
		{
			return Result<DbCredentials>.Success(null);
		}
		_logger.LogDebug("Looking for connection '{ConnectionId}'", connectionId);
		var (tomlTable, text) = TryGetTable(connectionId, _connectionsManager, "connections.toml") ?? TryGetTable(connectionId, _configManager, "config.toml") ?? (null, null);
		if (tomlTable == null)
		{
			_logger.LogDebug("Connection '{ConnectionId}' not found in any TOML file", connectionId);
			return Result<DbCredentials>.Success(null);
		}
		try
		{
			BaseSnowflakeCredentials baseSnowflakeCredentials = BaseSnowflakeCredentials.FromToml(tomlTable);
			if (baseSnowflakeCredentials != null)
			{
				baseSnowflakeCredentials.Id = connectionId;
			}
			return Result<DbCredentials>.Success(baseSnowflakeCredentials);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Error parsing credentials for '{ConnectionId}' from {SourceFile}", connectionId, text);
			string text2 = ((text == "connections.toml") ? _connectionsManager.GetFilePath(DbType.Snowflake) : _configManager.GetFilePath(DbType.Snowflake));
			return Result<DbCredentials>.Failure("CNX0020", ("error", ex.Message), ("path", text2 ?? "unknown"));
		}
	}

	public Result<IEnumerable<string>> ListConnectionIds()
	{
		Result<TomlTable> result = ReadConnections();
		if (!result.Ok)
		{
			return Result<IEnumerable<string>>.Failure(result.Error);
		}
		return Result<IEnumerable<string>>.Success(result.Data.Keys);
	}

	public virtual List<(string ConnectionName, string FileName)> ListConnectionsWithSources()
	{
		List<(string, string)> list = new List<(string, string)>();
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		if (_connectionsManager.Exists())
		{
			Result<TomlTable> result = _connectionsManager.ReadConnections();
			if (result.Ok && result.Data != null)
			{
				foreach (string key in result.Data.Keys)
				{
					list.Add((key, "connections.toml"));
					hashSet.Add(key);
				}
			}
		}
		if (_configManager.Exists())
		{
			Result<TomlTable> result2 = _configManager.ReadConnections();
			if (result2.Ok && result2.Data != null)
			{
				foreach (string key2 in result2.Data.Keys)
				{
					if (!hashSet.Contains(key2))
					{
						list.Add((key2, "config.toml"));
						hashSet.Add(key2);
					}
				}
			}
		}
		return list;
	}
}
