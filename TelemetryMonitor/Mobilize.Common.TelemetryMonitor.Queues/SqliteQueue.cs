using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Mobilize.Common.TelemetryMonitor.Interfaces;
using Mobilize.Common.TelemetryMonitor.Models;
using Mobilize.Common.TelemetryMonitor.TelemetryProcessor;
using Mobilize.Common.TelemetryMonitor.Utils;
using Mobilize.Common.Utils.LoggerUtils;
using Newtonsoft.Json;

namespace Mobilize.Common.TelemetryMonitor.Queues;

public sealed class SqliteQueue : ITelemetryQueue, IAsyncDisposable
{
	private const int MaxRetries = 3;

	private readonly string localDbPath;

	private readonly string instrumentationKey;

	private readonly ITelemetryUploader uploader;

	private readonly ILogger logger;

	private readonly ConcurrentQueue<TelemetryDataItem<IEvent>> internalQueue = new ConcurrentQueue<TelemetryDataItem<IEvent>>();

	private readonly BackgroundThread internalQueueThread;

	private readonly SqliteConnection internalQueueConnection;

	private readonly BackgroundThread cleanQueueThread;

	private readonly SqliteConnection cleanQueueConnection;

	private readonly SemaphoreSlim telemetryTableCreationSemaphore;

	private bool disposedValue;

	public SqliteQueue(ITelemetryUploader uploader, string localDbPath, ILogger logger, string instrumentationKey = "")
	{
		this.logger = logger;
		this.uploader = uploader;
		this.localDbPath = localDbPath;
		this.instrumentationKey = instrumentationKey;
		telemetryTableCreationSemaphore = new SemaphoreSlim(1);
		internalQueueConnection = OpenConnection(localDbPath);
		cleanQueueConnection = OpenConnection(localDbPath);
		internalQueueThread = CreateAndStartInternalQueueThread();
		cleanQueueThread = CreateAndStartQueueMaintenanceThread();
		disposedValue = false;
	}

	private BackgroundThread CreateAndStartInternalQueueThread()
	{
		BackgroundThread backgroundThread = new BackgroundThread(async delegate(CancellationToken cancellationToken)
		{
			await InternalQueueing().WaitAsync(cancellationToken);
		}, executeManyTimes: true, TimeSpan.FromSeconds(1.0));
		backgroundThread.Start();
		return backgroundThread;
	}

	private BackgroundThread CreateAndStartQueueMaintenanceThread()
	{
		BackgroundThread backgroundThread = new BackgroundThread(async delegate(CancellationToken cancellationToken)
		{
			await CleanQueue().WaitAsync(cancellationToken);
		}, executeManyTimes: true, TimeSpan.FromSeconds(30.0));
		backgroundThread.Start();
		return backgroundThread;
	}

	private async Task InternalQueueing()
	{
		_ = 2;
		try
		{
			if (await TryPrepareConnection(internalQueueConnection))
			{
				await CreateTelemetryTableIfNeeded(internalQueueConnection);
				TelemetryDataItem<IEvent> result;
				while (internalQueue.TryDequeue(out result))
				{
					await InsertItem(internalQueueConnection, result);
				}
				logger.LogInfo("[Telemetry Monitor] Internal queueing of the SQLite Queue was successful.");
			}
		}
		catch (Exception exception)
		{
			logger.LogError(exception, "[Telemetry Monitor] An error occurred during internal queueing of the SQLite Queue.");
		}
	}

	private static async Task<bool> TryPrepareConnection(DbConnection connection)
	{
		ConnectionState state = connection.State;
		if ((state == ConnectionState.Closed || state == ConnectionState.Broken) ? true : false)
		{
			return false;
		}
		if (connection.State != ConnectionState.Open)
		{
			await connection.OpenAsync();
		}
		return true;
	}

	public Task AddItem(TelemetryDataItem<IEvent> item)
	{
		internalQueue.Enqueue(item);
		return Task.CompletedTask;
	}

	private static async Task InsertItem(SqliteConnection connection, TelemetryDataItem<IEvent> item)
	{
		await using SqliteCommand command = connection.CreateCommand();
		command.CommandText = "\r\n                INSERT INTO telemetry(uuid, data, retries, status, type, product_name, session_id)\r\n                VALUES(@uuid, @data, @retries, @status, @type, @productName, @sessionId)\r\n            ";
		command.Parameters.Add("@uuid", SqliteType.Text).Value = item.Uuid;
		command.Parameters.Add("@data", SqliteType.Text).Value = JsonConvert.SerializeObject(item.TelemetryData);
		command.Parameters.Add("@retries", SqliteType.Text).Value = item.CurrentRetries;
		command.Parameters.Add("@status", SqliteType.Text).Value = item.Status;
		command.Parameters.Add("@type", SqliteType.Text).Value = item.EventType;
		command.Parameters.Add("@productName", SqliteType.Text).Value = item.ProductName;
		command.Parameters.Add("@sessionId", SqliteType.Text).Value = item.SessionId;
		await command.ExecuteNonQueryAsync();
	}

	public async Task ProcessCurrentQueue()
	{
		_ = 8;
		try
		{
			await using SqliteConnection connection = OpenConnection(localDbPath);
			await CreateTelemetryTableIfNeeded(connection);
			SqliteTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable);
			List<TelemetryDataItem<IEvent>> pendingItems = await ReadPendingItems(connection, transaction);
			await MarkPendingEventsAsSending(connection, transaction);
			await transaction.CommitAsync();
			List<TelemetryUploadResult> uploadResults = await uploader.UploadItems(pendingItems);
			HashSet<int> first = pendingItems.Select((TelemetryDataItem<IEvent> item) => item.Id).ToHashSet();
			ISet<int> idsOfEventsThatWereNotUploaded = ComputeIdsOfEventsThatWereNotUploaded(uploadResults, pendingItems);
			IEnumerable<int> eventsIds = first.Except(idsOfEventsThatWereNotUploaded);
			await MarkEventsAsUploaded(connection, eventsIds);
			await MarkEventsForRetry(connection, idsOfEventsThatWereNotUploaded);
			if (idsOfEventsThatWereNotUploaded.Any())
			{
				logger.LogWarning("[Telemetry Monitor] Some events were not uploaded.");
			}
			await MarkCorrespondingEventsAsNotSend(connection);
			logger.LogInfo("[Telemetry Monitor] SQLite Queue successfully processed the current elements.");
		}
		catch (Exception exception)
		{
			logger.LogError(exception, "[Telemetry Monitor] An exception was thrown while processing the current queue");
		}
	}

	private ISet<int> ComputeIdsOfEventsThatWereNotUploaded(List<TelemetryUploadResult> uploadResults, List<TelemetryDataItem<IEvent>> pendingItems)
	{
		IReadOnlyDictionary<string, List<TelemetryDataItem<IEvent>>> allEventsBySessionId = OrganizeBySessionId(pendingItems);
		ISet<int> set = new HashSet<int>();
		foreach (TelemetryUploadResult uploadResult in uploadResults)
		{
			if (uploadResult.TryRead(out string error, out IEnumerable<TelemetryDataItem<IEvent>> eventsThatWereNotUploaded))
			{
				continue;
			}
			logger.LogError("[Telemetry Monitor] An error occurred while uploading a batch of telemetry events: $" + error);
			foreach (TelemetryDataItem<IEvent> item in eventsThatWereNotUploaded)
			{
				int? databaseIdForSpecificEvent = GetDatabaseIdForSpecificEvent(allEventsBySessionId, item.SessionId, item.TelemetryData.SequenceNumber);
				if (databaseIdForSpecificEvent.HasValue)
				{
					set.Add(databaseIdForSpecificEvent.Value);
				}
			}
		}
		return set;
	}

	private async Task CleanQueue()
	{
		_ = 4;
		try
		{
			if (await TryPrepareConnection(cleanQueueConnection))
			{
				await ProcessCurrentQueue();
				await CreateTelemetryTableIfNeeded(cleanQueueConnection);
				await MarkEventsThatWereInterruptedAsPending(cleanQueueConnection);
				await DeleteEventsThatNoLongerApply(cleanQueueConnection);
				logger.LogInfo("[Telemetry Monitor] SQLite Queue was successfully cleaned.");
			}
		}
		catch (Exception exception)
		{
			logger.LogError(exception, "[Telemetry Monitor] An error occurred while cleaning the SQLite Queue.");
		}
	}

	private static async Task MarkEventsThatWereInterruptedAsPending(SqliteConnection connection)
	{
		await using SqliteCommand command = connection.CreateCommand();
		command.CommandText = $"UPDATE telemetry SET status = {0} WHERE status = {3}";
		await command.ExecuteNonQueryAsync();
	}

	private static IReadOnlyDictionary<string, List<TelemetryDataItem<IEvent>>> OrganizeBySessionId(List<TelemetryDataItem<IEvent>> events)
	{
		SortedList<string, List<TelemetryDataItem<IEvent>>> sortedList = new SortedList<string, List<TelemetryDataItem<IEvent>>>();
		foreach (TelemetryDataItem<IEvent> @event in events)
		{
			if (sortedList.TryGetValue(@event.SessionId, out var value))
			{
				value.Add(@event);
				continue;
			}
			sortedList[@event.SessionId] = new List<TelemetryDataItem<IEvent>> { @event };
		}
		return sortedList;
	}

	private static int? GetDatabaseIdForSpecificEvent(IReadOnlyDictionary<string, List<TelemetryDataItem<IEvent>>> allEventsBySessionId, string sessionId, long sequenceNumber)
	{
		if (!allEventsBySessionId.TryGetValue(sessionId, out List<TelemetryDataItem<IEvent>> value))
		{
			return null;
		}
		return value.Find((TelemetryDataItem<IEvent> e) => e.TelemetryData.SequenceNumber == sequenceNumber)?.Id;
	}

	private static async Task DeleteEventsThatNoLongerApply(SqliteConnection connection)
	{
		await using SqliteCommand command = connection.CreateCommand();
		command.CommandText = "DELETE FROM telemetry " + $"WHERE status = {1} " + $"OR status = {2}";
		await command.ExecuteNonQueryAsync();
	}

	private static async Task MarkPendingEventsAsSending(SqliteConnection connection, SqliteTransaction transaction)
	{
		await using SqliteCommand command = new SqliteCommand($"UPDATE telemetry SET status = {3} WHERE status = {0}", connection, transaction);
		await command.ExecuteNonQueryAsync();
	}

	private static async Task MarkEventsForRetry(SqliteConnection connection, IEnumerable<int> eventsIds)
	{
		string text = "(" + string.Join(',', eventsIds) + ")";
		await using SqliteCommand command = connection.CreateCommand();
		command.CommandText = "UPDATE telemetry " + $"SET status = {0}, retries = retries + 1 " + "WHERE id IN " + text;
		await command.ExecuteNonQueryAsync();
	}

	private static async Task MarkCorrespondingEventsAsNotSend(SqliteConnection connection)
	{
		await using SqliteCommand command = connection.CreateCommand();
		command.CommandText = "UPDATE telemetry " + $"SET status = {2} " + $"WHERE status = {0} AND retries >= {3}";
		await command.ExecuteNonQueryAsync();
	}

	private Task MarkEventsAsUploaded(SqliteConnection connection, IEnumerable<int> eventsIds)
	{
		return MarkEventsWithStatus(connection, eventsIds, ItemStatus.StatusSent);
	}

	private static async Task MarkEventsWithStatus(SqliteConnection connection, IEnumerable<int> eventsIds, ItemStatus status)
	{
		string value = "(" + string.Join(',', eventsIds) + ")";
		await using SqliteCommand command = connection.CreateCommand();
		command.CommandText = $"UPDATE telemetry SET status = {status} WHERE id IN {value}";
		await command.ExecuteNonQueryAsync();
	}

	private async Task<List<TelemetryDataItem<IEvent>>> ReadPendingItems(SqliteConnection connection, SqliteTransaction transaction)
	{
		List<TelemetryDataItem<IEvent>> result;
		await using (SqliteCommand command = new SqliteCommand($"SELECT * FROM telemetry WHERE status = {0}", connection, transaction))
		{
			List<TelemetryDataItem<IEvent>> list;
			await using (SqliteDataReader reader = await command.ExecuteReaderAsync())
			{
				List<TelemetryDataItem<IEvent>> results = new List<TelemetryDataItem<IEvent>>();
				while (await reader.ReadAsync())
				{
					if (TryReadTelemetryDataItem(reader, out TelemetryDataItem<IEvent> telemetryItem))
					{
						results.Add(telemetryItem);
					}
				}
				list = results;
			}
			result = list;
		}
		return result;
	}

	private bool TryReadTelemetryDataItem(IDataRecord record, [MaybeNullWhen(false)] out TelemetryDataItem<IEvent> telemetryItem)
	{
		try
		{
			ItemType itemType = (ItemType)(long)record["type"];
			string text = (string)record["data"];
			string productName = ((string)GetNullable(record, "product_name")) ?? string.Empty;
			string sessionId = ((string)GetNullable(record, "session_id")) ?? string.Empty;
			IEvent telemetryData = ((itemType != ItemType.EventTypeException) ? ((IEvent)JsonConvert.DeserializeObject<Event>(text)) : ((IEvent)RobustDeserializer.DeserializeExceptionEvent(text)));
			telemetryItem = new TelemetryDataItem<IEvent>(telemetryData, productName, sessionId, instrumentationKey)
			{
				EventType = itemType,
				Id = (int)(long)record["id"],
				Uuid = (string)record["uuid"],
				CurrentRetries = (int)(long)record["retries"],
				Status = (ItemStatus)(long)record["status"]
			};
			return true;
		}
		catch (Exception exception)
		{
			logger.LogError(exception, "[Telemetry Monitor] An error occurred while reading a telemetry data item from the local database.");
			telemetryItem = null;
			return false;
		}
	}

	private static object? GetNullable(IDataRecord record, string fieldName)
	{
		object obj = record[fieldName];
		if (DBNull.Value != obj)
		{
			return obj;
		}
		return null;
	}

	private static SqliteConnection OpenConnection(string localDbPath)
	{
		SqliteConnection sqliteConnection = new SqliteConnection(new SqliteConnectionStringBuilder
		{
			DataSource = localDbPath
		}.ConnectionString);
		sqliteConnection.Open();
		return sqliteConnection;
	}

	private static async Task<bool> DoesTelemetryTableExists(SqliteConnection connection)
	{
		bool result;
		await using (SqliteCommand command = connection.CreateCommand())
		{
			command.CommandText = "SELECT name FROM sqlite_master WHERE type='table' AND name ='telemetry'";
			bool flag;
			await using (SqliteDataReader reader = await command.ExecuteReaderAsync())
			{
				flag = await reader.ReadAsync();
			}
			result = flag;
		}
		return result;
	}

	private static async Task CreateTelemetryTable(SqliteConnection connection)
	{
		await using SqliteCommand command = connection.CreateCommand();
		command.CommandText = "\r\n                CREATE TABLE telemetry(\r\n                    id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                    uuid TEXT,\r\n                    data TEXT,\r\n                    retries INTEGER,\r\n                    status INTEGER,\r\n                    type INTEGER,\r\n                    product_name TEXT,\r\n                    session_id TEXT\r\n                )\r\n            ";
		await command.ExecuteNonQueryAsync();
	}

	private async Task CreateTelemetryTableIfNeeded(SqliteConnection connection)
	{
		await telemetryTableCreationSemaphore.WaitAsync();
		try
		{
			if (!(await DoesTelemetryTableExists(connection)))
			{
				await CreateTelemetryTable(connection);
			}
		}
		finally
		{
			telemetryTableCreationSemaphore.Release();
		}
	}

	public async ValueTask DisposeAsync()
	{
		if (!disposedValue)
		{
			disposedValue = true;
			logger.Dispose();
			await uploader.DisposeAsync();
			await internalQueueThread.DisposeAsync();
			await internalQueueConnection.DisposeAsync();
			await cleanQueueThread.DisposeAsync();
			await cleanQueueConnection.DisposeAsync();
		}
	}
}
