using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using System.Threading.Tasks.Sources;
using Microsoft.Extensions.Logging;
using Snowflake.DataMigrator.Core.Connectors;

namespace Snowflake.DataMigrator.Core.DbExecutors;

public abstract class BaseDbExecutor(IDbConnector dbConnector, ILogger<BaseDbExecutor> logger, IDbExecutionConfiguration configuration) : IDbExecutor
{
	[CompilerGenerated]
	private sealed class _003CExecuteQueryStreamImplementationAsync_003Ed__16 : IAsyncEnumerable<Dictionary<string, object?>>, IAsyncEnumerator<Dictionary<string, object?>>, IAsyncDisposable, IValueTaskSource<bool>, IValueTaskSource, IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncIteratorMethodBuilder _003C_003Et__builder;

		public ManualResetValueTaskSourceCore<bool> _003C_003Ev__promiseOfValueOrEnd;

		private Dictionary<string, object?> _003C_003E2__current;

		private bool _003C_003Ew__disposeMode;

		private CancellationTokenSource _003C_003Ex__combinedTokens;

		private int _003C_003El__initialThreadId;

		public BaseDbExecutor _003C_003E4__this;

		private string query;

		public string _003C_003E3__query;

		private int? timeoutSeconds;

		public int? _003C_003E3__timeoutSeconds;

		private Dictionary<string, object> parameters;

		public Dictionary<string, object> _003C_003E3__parameters;

		private CancellationToken cancellationToken;

		public CancellationToken _003C_003E3__cancellationToken;

		private DbConnection _003Cconnection_003E5__2;

		private DbCommand _003Ccommand_003E5__3;

		private DbDataReader _003Creader_003E5__4;

		private string[] _003CcolumnNames_003E5__5;

		private TaskAwaiter<DbConnection> _003C_003Eu__1;

		private object _003C_003E7__wrap5;

		private int _003C_003E7__wrap6;

		private object _003C_003E7__wrap7;

		private int _003C_003E7__wrap8;

		private TaskAwaiter<DbDataReader> _003C_003Eu__2;

		private object _003C_003E7__wrap9;

		private int _003C_003E7__wrap10;

		private TaskAwaiter<bool> _003C_003Eu__3;

		private ValueTaskAwaiter _003C_003Eu__4;

		Dictionary<string, object?> IAsyncEnumerator<Dictionary<string, object>>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public _003CExecuteQueryStreamImplementationAsync_003Ed__16(int _003C_003E1__state)
		{
			_003C_003Et__builder = AsyncIteratorMethodBuilder.Create();
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			BaseDbExecutor baseDbExecutor = _003C_003E4__this;
			try
			{
				TaskAwaiter<DbConnection> awaiter2;
				ValueTaskAwaiter awaiter;
				DbConnection result;
				object obj2;
				int num2;
				switch (num)
				{
				default:
					if (!_003C_003Ew__disposeMode)
					{
						num = (_003C_003E1__state = -1);
						_003C_003E2__current = null;
						awaiter2 = baseDbExecutor.dbConnector.OpenConnectionAsync().GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter2;
							_003CExecuteQueryStreamImplementationAsync_003Ed__16 stateMachine = this;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref stateMachine);
							return;
						}
						goto IL_00b9;
					}
					goto end_IL_000e;
				case 0:
					awaiter2 = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter<DbConnection>);
					num = (_003C_003E1__state = -1);
					goto IL_00b9;
				case -4:
				case 1:
				case 2:
				case 3:
				case 4:
					try
					{
						switch (num)
						{
						default:
							_003Ccommand_003E5__3 = _003Cconnection_003E5__2.CreateCommand();
							_003C_003E7__wrap7 = null;
							_003C_003E7__wrap8 = 0;
							goto case -4;
						case -4:
						case 1:
						case 2:
						case 3:
							try
							{
								TaskAwaiter<DbDataReader> awaiter3;
								DbDataReader result2;
								switch (num)
								{
								default:
									_003Ccommand_003E5__3.CommandText = query;
									_003Ccommand_003E5__3.CommandTimeout = timeoutSeconds ?? baseDbExecutor.configuration.DefaultCommandTimeoutSeconds;
									baseDbExecutor.AddParameters(_003Ccommand_003E5__3, parameters);
									_003C_003E2__current = null;
									awaiter3 = _003Ccommand_003E5__3.ExecuteReaderAsync(cancellationToken).GetAwaiter();
									if (!awaiter3.IsCompleted)
									{
										num = (_003C_003E1__state = 1);
										_003C_003Eu__2 = awaiter3;
										_003CExecuteQueryStreamImplementationAsync_003Ed__16 stateMachine = this;
										_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref stateMachine);
										return;
									}
									goto IL_0200;
								case 1:
									awaiter3 = _003C_003Eu__2;
									_003C_003Eu__2 = default(TaskAwaiter<DbDataReader>);
									num = (_003C_003E1__state = -1);
									goto IL_0200;
								case -4:
								case 2:
									try
									{
										TaskAwaiter<bool> awaiter4;
										if (num != -4)
										{
											if (num != 2)
											{
												_003CcolumnNames_003E5__5 = new string[_003Creader_003E5__4.FieldCount];
												for (int i = 0; i < _003Creader_003E5__4.FieldCount; i++)
												{
													_003CcolumnNames_003E5__5[i] = _003Creader_003E5__4.GetName(i);
												}
												goto IL_0302;
											}
											awaiter4 = _003C_003Eu__3;
											_003C_003Eu__3 = default(TaskAwaiter<bool>);
											num = (_003C_003E1__state = -1);
											goto IL_036f;
										}
										num = (_003C_003E1__state = -1);
										if (!_003C_003Ew__disposeMode)
										{
											goto IL_0302;
										}
										goto end_IL_0220;
										IL_0302:
										_003C_003E2__current = null;
										awaiter4 = _003Creader_003E5__4.ReadAsync(cancellationToken).GetAwaiter();
										if (!awaiter4.IsCompleted)
										{
											num = (_003C_003E1__state = 2);
											_003C_003Eu__3 = awaiter4;
											_003CExecuteQueryStreamImplementationAsync_003Ed__16 stateMachine = this;
											_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter4, ref stateMachine);
											return;
										}
										goto IL_036f;
										IL_036f:
										if (!awaiter4.GetResult())
										{
											_003C_003E7__wrap10 = 1;
											goto end_IL_0220;
										}
										Dictionary<string, object> dictionary = new Dictionary<string, object>(_003Creader_003E5__4.FieldCount);
										for (int j = 0; j < _003Creader_003E5__4.FieldCount; j++)
										{
											dictionary[_003CcolumnNames_003E5__5[j]] = (_003Creader_003E5__4.IsDBNull(j) ? null : _003Creader_003E5__4.GetValue(j));
										}
										_003C_003E2__current = dictionary;
										num = (_003C_003E1__state = -4);
										goto end_IL_0124;
										end_IL_0220:;
									}
									catch (object obj)
									{
										_003C_003E7__wrap9 = obj;
									}
									if (_003Creader_003E5__4 == null)
									{
										break;
									}
									_003C_003E2__current = null;
									awaiter = _003Creader_003E5__4.DisposeAsync().GetAwaiter();
									if (!awaiter.IsCompleted)
									{
										num = (_003C_003E1__state = 3);
										_003C_003Eu__4 = awaiter;
										_003CExecuteQueryStreamImplementationAsync_003Ed__16 stateMachine = this;
										_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref stateMachine);
										return;
									}
									goto IL_0403;
								case 3:
									{
										awaiter = _003C_003Eu__4;
										_003C_003Eu__4 = default(ValueTaskAwaiter);
										num = (_003C_003E1__state = -1);
										goto IL_0403;
									}
									IL_0200:
									result2 = awaiter3.GetResult();
									_003Creader_003E5__4 = result2;
									_003C_003E7__wrap9 = null;
									_003C_003E7__wrap10 = 0;
									goto case -4;
									IL_0403:
									awaiter.GetResult();
									break;
								}
								obj2 = _003C_003E7__wrap9;
								if (obj2 != null)
								{
									ExceptionDispatchInfo.Capture((obj2 as Exception) ?? throw obj2).Throw();
								}
								num2 = _003C_003E7__wrap10;
								if (num2 != 1)
								{
									if (!_003C_003Ew__disposeMode)
									{
										_003C_003E7__wrap9 = null;
									}
								}
								else
								{
									_003C_003E7__wrap8 = 1;
								}
								goto IL_0462;
								end_IL_0124:;
							}
							catch (object obj)
							{
								_003C_003E7__wrap7 = obj;
								goto IL_0462;
							}
							goto end_IL_00d7;
						case 4:
							{
								awaiter = _003C_003Eu__4;
								_003C_003Eu__4 = default(ValueTaskAwaiter);
								num = (_003C_003E1__state = -1);
								goto IL_04d5;
							}
							IL_0462:
							if (_003Ccommand_003E5__3 == null)
							{
								break;
							}
							_003C_003E2__current = null;
							awaiter = _003Ccommand_003E5__3.DisposeAsync().GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 4);
								_003C_003Eu__4 = awaiter;
								_003CExecuteQueryStreamImplementationAsync_003Ed__16 stateMachine = this;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref stateMachine);
								return;
							}
							goto IL_04d5;
							IL_04d5:
							awaiter.GetResult();
							break;
						}
						obj2 = _003C_003E7__wrap7;
						if (obj2 != null)
						{
							ExceptionDispatchInfo.Capture((obj2 as Exception) ?? throw obj2).Throw();
						}
						num2 = _003C_003E7__wrap8;
						if (num2 != 1)
						{
							if (!_003C_003Ew__disposeMode)
							{
								_003C_003E7__wrap7 = null;
							}
						}
						else
						{
							_003C_003E7__wrap6 = 1;
						}
						goto IL_0534;
						end_IL_00d7:;
					}
					catch (object obj)
					{
						_003C_003E7__wrap5 = obj;
						goto IL_0534;
					}
					goto IL_06fd;
				case 5:
					{
						awaiter = _003C_003Eu__4;
						_003C_003Eu__4 = default(ValueTaskAwaiter);
						num = (_003C_003E1__state = -1);
						goto IL_05a7;
					}
					IL_0534:
					if (_003Cconnection_003E5__2 == null)
					{
						break;
					}
					_003C_003E2__current = null;
					awaiter = _003Cconnection_003E5__2.DisposeAsync().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__4 = awaiter;
						_003CExecuteQueryStreamImplementationAsync_003Ed__16 stateMachine = this;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref stateMachine);
						return;
					}
					goto IL_05a7;
					IL_05a7:
					awaiter.GetResult();
					break;
					IL_00b9:
					result = awaiter2.GetResult();
					_003Cconnection_003E5__2 = result;
					_003C_003E7__wrap5 = null;
					_003C_003E7__wrap6 = 0;
					goto case -4;
				}
				obj2 = _003C_003E7__wrap5;
				if (obj2 != null)
				{
					ExceptionDispatchInfo.Capture((obj2 as Exception) ?? throw obj2).Throw();
				}
				num2 = _003C_003E7__wrap6;
				if (num2 != 1 && !_003C_003Ew__disposeMode)
				{
					_003C_003E7__wrap5 = null;
					_003Cconnection_003E5__2 = null;
					_003Ccommand_003E5__3 = null;
					_003Creader_003E5__4 = null;
					_003CcolumnNames_003E5__5 = null;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cconnection_003E5__2 = null;
				_003Ccommand_003E5__3 = null;
				_003Creader_003E5__4 = null;
				_003CcolumnNames_003E5__5 = null;
				_003C_003E7__wrap5 = null;
				_003C_003E7__wrap7 = null;
				_003C_003E7__wrap9 = null;
				if (_003C_003Ex__combinedTokens != null)
				{
					_003C_003Ex__combinedTokens.Dispose();
					_003C_003Ex__combinedTokens = null;
				}
				_003C_003E2__current = null;
				_003C_003Et__builder.Complete();
				_003C_003Ev__promiseOfValueOrEnd.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cconnection_003E5__2 = null;
			_003Ccommand_003E5__3 = null;
			_003Creader_003E5__4 = null;
			_003CcolumnNames_003E5__5 = null;
			_003C_003E7__wrap5 = null;
			_003C_003E7__wrap7 = null;
			_003C_003E7__wrap9 = null;
			if (_003C_003Ex__combinedTokens != null)
			{
				_003C_003Ex__combinedTokens.Dispose();
				_003C_003Ex__combinedTokens = null;
			}
			_003C_003E2__current = null;
			_003C_003Et__builder.Complete();
			_003C_003Ev__promiseOfValueOrEnd.SetResult(result: false);
			return;
			IL_06fd:
			_003C_003Ev__promiseOfValueOrEnd.SetResult(result: true);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}

		[DebuggerHidden]
		IAsyncEnumerator<Dictionary<string, object?>> IAsyncEnumerable<Dictionary<string, object>>.GetAsyncEnumerator(CancellationToken cancellationToken = default(CancellationToken))
		{
			_003CExecuteQueryStreamImplementationAsync_003Ed__16 _003CExecuteQueryStreamImplementationAsync_003Ed__;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = -3;
				_003C_003Et__builder = AsyncIteratorMethodBuilder.Create();
				_003C_003Ew__disposeMode = false;
				_003CExecuteQueryStreamImplementationAsync_003Ed__ = this;
			}
			else
			{
				_003CExecuteQueryStreamImplementationAsync_003Ed__ = new _003CExecuteQueryStreamImplementationAsync_003Ed__16(-3)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			_003CExecuteQueryStreamImplementationAsync_003Ed__.query = _003C_003E3__query;
			_003CExecuteQueryStreamImplementationAsync_003Ed__.parameters = _003C_003E3__parameters;
			_003CExecuteQueryStreamImplementationAsync_003Ed__.timeoutSeconds = _003C_003E3__timeoutSeconds;
			if (_003C_003E3__cancellationToken.Equals(default(CancellationToken)))
			{
				_003CExecuteQueryStreamImplementationAsync_003Ed__.cancellationToken = cancellationToken;
			}
			else if (cancellationToken.Equals(_003C_003E3__cancellationToken) || cancellationToken.Equals(default(CancellationToken)))
			{
				_003CExecuteQueryStreamImplementationAsync_003Ed__.cancellationToken = _003C_003E3__cancellationToken;
			}
			else
			{
				_003C_003Ex__combinedTokens = CancellationTokenSource.CreateLinkedTokenSource(_003C_003E3__cancellationToken, cancellationToken);
				_003CExecuteQueryStreamImplementationAsync_003Ed__.cancellationToken = _003C_003Ex__combinedTokens.Token;
			}
			return _003CExecuteQueryStreamImplementationAsync_003Ed__;
		}

		[DebuggerHidden]
		ValueTask<bool> IAsyncEnumerator<Dictionary<string, object>>.MoveNextAsync()
		{
			if (_003C_003E1__state == -2)
			{
				return default(ValueTask<bool>);
			}
			_003C_003Ev__promiseOfValueOrEnd.Reset();
			_003CExecuteQueryStreamImplementationAsync_003Ed__16 stateMachine = this;
			_003C_003Et__builder.MoveNext(ref stateMachine);
			short version = _003C_003Ev__promiseOfValueOrEnd.Version;
			if (_003C_003Ev__promiseOfValueOrEnd.GetStatus(version) == ValueTaskSourceStatus.Succeeded)
			{
				return new ValueTask<bool>(_003C_003Ev__promiseOfValueOrEnd.GetResult(version));
			}
			return new ValueTask<bool>(this, version);
		}

		[DebuggerHidden]
		bool IValueTaskSource<bool>.GetResult(short token)
		{
			return _003C_003Ev__promiseOfValueOrEnd.GetResult(token);
		}

		[DebuggerHidden]
		ValueTaskSourceStatus IValueTaskSource<bool>.GetStatus(short token)
		{
			return _003C_003Ev__promiseOfValueOrEnd.GetStatus(token);
		}

		[DebuggerHidden]
		void IValueTaskSource<bool>.OnCompleted(Action<object?> continuation, object? state, short token, ValueTaskSourceOnCompletedFlags flags)
		{
			_003C_003Ev__promiseOfValueOrEnd.OnCompleted(continuation, state, token, flags);
		}

		[DebuggerHidden]
		void IValueTaskSource.GetResult(short token)
		{
			_003C_003Ev__promiseOfValueOrEnd.GetResult(token);
		}

		[DebuggerHidden]
		ValueTaskSourceStatus IValueTaskSource.GetStatus(short token)
		{
			return _003C_003Ev__promiseOfValueOrEnd.GetStatus(token);
		}

		[DebuggerHidden]
		void IValueTaskSource.OnCompleted(Action<object?> continuation, object? state, short token, ValueTaskSourceOnCompletedFlags flags)
		{
			_003C_003Ev__promiseOfValueOrEnd.OnCompleted(continuation, state, token, flags);
		}

		[DebuggerHidden]
		ValueTask IAsyncDisposable.DisposeAsync()
		{
			if (_003C_003E1__state >= -1)
			{
				throw new NotSupportedException();
			}
			if (_003C_003E1__state == -2)
			{
				return default(ValueTask);
			}
			_003C_003Ew__disposeMode = true;
			_003C_003Ev__promiseOfValueOrEnd.Reset();
			_003CExecuteQueryStreamImplementationAsync_003Ed__16 stateMachine = this;
			_003C_003Et__builder.MoveNext(ref stateMachine);
			return new ValueTask(this, _003C_003Ev__promiseOfValueOrEnd.Version);
		}
	}

	public async Task<int> ExecuteNonQueryAsync(string query, Dictionary<string, object>? parameters = null)
	{
		return await ExecuteNonQueryAsync(query, parameters, null);
	}

	public async Task<int> ExecuteNonQueryAsync(string query, Dictionary<string, object>? parameters, int? timeoutSeconds)
	{
		return await ExecuteWithExceptionHandlingAsync(async () => await ExecuteNonQueryImplementationAsync(query, parameters, timeoutSeconds), query);
	}

	public async Task<T?> ExecuteScalarAsync<T>(string query, Dictionary<string, object>? parameters = null)
	{
		return await ExecuteScalarAsync<T>(query, parameters, null);
	}

	public async Task<T?> ExecuteScalarAsync<T>(string query, Dictionary<string, object>? parameters, int? timeoutSeconds)
	{
		return await ExecuteWithExceptionHandlingAsync(async () => await ExecuteScalarImplementationAsync<T>(query, parameters, timeoutSeconds), query);
	}

	public async Task<List<Dictionary<string, object?>>> ExecuteQueryAsync(string query, Dictionary<string, object>? parameters = null)
	{
		return await ExecuteQueryAsync(query, parameters, null);
	}

	public async Task<List<Dictionary<string, object?>>> ExecuteQueryAsync(string query, Dictionary<string, object>? parameters, int? timeoutSeconds)
	{
		return await ExecuteWithExceptionHandlingAsync(async () => await ExecuteQueryImplementationAsync(query, parameters, timeoutSeconds), query);
	}

	public async Task<List<Dictionary<string, object?>>> ExecuteQuery(string query, Dictionary<string, object>? parameters = null)
	{
		return await ExecuteQuery(query, parameters, null);
	}

	public async Task<List<Dictionary<string, object?>>> ExecuteQuery(string query, Dictionary<string, object>? parameters, int? timeoutSeconds)
	{
		return await ExecuteWithExceptionHandlingAsync(async () => await ExecuteQueryImplementation(query, parameters, timeoutSeconds), query);
	}

	private async Task<T> ExecuteWithExceptionHandlingAsync<T>(Func<Task<T>> function, string query)
	{
		try
		{
			return await function();
		}
		catch (ConnectorException exception)
		{
			logger.LogError(exception, "Error while opening connection to database");
			throw;
		}
		catch (DbException exception2)
		{
			logger.LogError(exception2, "Database error occurred while executing query: {Query}", query);
			throw;
		}
		catch (TimeoutException exception3)
		{
			logger.LogError(exception3, "Query execution timed out: {Query}", query);
			throw;
		}
		catch (Exception exception4)
		{
			logger.LogError(exception4, "An unexpected error occurred while executing query: {Query}", query);
			throw;
		}
	}

	protected virtual async Task<int> ExecuteNonQueryImplementationAsync(string query, Dictionary<string, object>? parameters, int? timeoutSeconds = null)
	{
		int result;
		await using (DbConnection connection = await dbConnector.OpenConnectionAsync())
		{
			int num;
			await using (DbCommand command = connection.CreateCommand())
			{
				command.CommandText = query;
				command.CommandTimeout = timeoutSeconds ?? configuration.DefaultCommandTimeoutSeconds;
				AddParameters(command, parameters);
				num = await command.ExecuteNonQueryAsync();
			}
			result = num;
		}
		return result;
	}

	protected virtual async Task<T?> ExecuteScalarImplementationAsync<T>(string query, Dictionary<string, object>? parameters, int? timeoutSeconds = null)
	{
		T result;
		await using (DbConnection connection = await dbConnector.OpenConnectionAsync())
		{
			T val;
			await using (DbCommand command = connection.CreateCommand())
			{
				command.CommandText = query;
				command.CommandTimeout = timeoutSeconds ?? configuration.DefaultCommandTimeoutSeconds;
				AddParameters(command, parameters);
				val = (T)(await command.ExecuteScalarAsync());
			}
			result = val;
		}
		return result;
	}

	protected virtual async Task<List<Dictionary<string, object?>>> ExecuteQueryImplementationAsync(string query, Dictionary<string, object>? parameters, int? timeoutSeconds = null)
	{
		List<Dictionary<string, object?>> results = new List<Dictionary<string, object>>();
		List<Dictionary<string, object?>> result;
		await using (DbConnection connection = await dbConnector.OpenConnectionAsync())
		{
			List<Dictionary<string, object?>> list2;
			await using (DbCommand command = connection.CreateCommand())
			{
				command.CommandText = query;
				command.CommandTimeout = timeoutSeconds ?? configuration.DefaultCommandTimeoutSeconds;
				AddParameters(command, parameters);
				List<Dictionary<string, object?>> list;
				await using (DbDataReader reader = await command.ExecuteReaderAsync())
				{
					while (await reader.ReadAsync())
					{
						Dictionary<string, object> dictionary = new Dictionary<string, object>();
						for (int i = 0; i < reader.FieldCount; i++)
						{
							dictionary[reader.GetName(i)] = (reader.IsDBNull(i) ? null : reader.GetValue(i));
						}
						results.Add(dictionary);
					}
					list = results;
				}
				list2 = list;
			}
			result = list2;
		}
		return result;
	}

	[AsyncIteratorStateMachine(typeof(_003CExecuteQueryStreamImplementationAsync_003Ed__16))]
	protected IAsyncEnumerable<Dictionary<string, object?>> ExecuteQueryStreamImplementationAsync(string query, Dictionary<string, object>? parameters = null, int? timeoutSeconds = null, [EnumeratorCancellation] CancellationToken cancellationToken = default(CancellationToken))
	{
		return new _003CExecuteQueryStreamImplementationAsync_003Ed__16(-2)
		{
			_003C_003E4__this = this,
			_003C_003E3__query = query,
			_003C_003E3__parameters = parameters,
			_003C_003E3__timeoutSeconds = timeoutSeconds,
			_003C_003E3__cancellationToken = cancellationToken
		};
	}

	protected virtual async Task<List<Dictionary<string, object?>>> ExecuteQueryImplementation(string query, Dictionary<string, object>? parameters, int? timeoutSeconds = null)
	{
		List<Dictionary<string, object?>> results = new List<Dictionary<string, object>>();
		List<Dictionary<string, object?>> result;
		await using (DbConnection connection = await dbConnector.OpenConnectionAsync())
		{
			DbCommand command = connection.CreateCommand();
			List<Dictionary<string, object?>> list2;
			try
			{
				command.CommandText = query;
				command.CommandTimeout = timeoutSeconds ?? configuration.DefaultCommandTimeoutSeconds;
				AddParameters(command, parameters);
				List<Dictionary<string, object?>> list;
				await using (DbDataReader reader = await Task.Run(() => command.ExecuteReader()))
				{
					while (await reader.ReadAsync())
					{
						Dictionary<string, object> dictionary = new Dictionary<string, object>();
						for (int num = 0; num < reader.FieldCount; num++)
						{
							dictionary[reader.GetName(num)] = (reader.IsDBNull(num) ? null : reader.GetValue(num));
						}
						results.Add(dictionary);
					}
					list = results;
				}
				list2 = list;
			}
			finally
			{
				if (command != null)
				{
					await command.DisposeAsync();
				}
			}
			result = list2;
		}
		return result;
	}

	protected abstract void AddParameters(DbCommand command, Dictionary<string, object>? parameters);
}
