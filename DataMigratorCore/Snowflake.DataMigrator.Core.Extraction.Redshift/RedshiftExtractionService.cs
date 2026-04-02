using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using System.Threading.Tasks.Sources;
using Microsoft.Extensions.Logging;
using Snowflake.DataMigrator.Core.Analyzers;
using Snowflake.DataMigrator.Core.Infrastructure;
using Snowflake.DataMigrator.Core.Infrastructure.Dtos;
using Snowflake.DataMigrator.Core.Infrastructure.Enums;
using Snowflake.DataMigrator.Core.Infrastructure.Extensions;
using Snowflake.DataMigrator.Core.Infrastructure.Telemetry;

namespace Snowflake.DataMigrator.Core.Extraction.Redshift;

public class RedshiftExtractionService : IExtractionService
{
	[CompilerGenerated]
	private sealed class _003CExtractTablesAsync_003Ed__10 : IAsyncEnumerable<ExtractionResult>, IAsyncEnumerator<ExtractionResult>, IAsyncDisposable, IValueTaskSource<bool>, IValueTaskSource, IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncIteratorMethodBuilder _003C_003Et__builder;

		public ManualResetValueTaskSourceCore<bool> _003C_003Ev__promiseOfValueOrEnd;

		private ExtractionResult _003C_003E2__current;

		private bool _003C_003Ew__disposeMode;

		private CancellationTokenSource _003C_003Ex__combinedTokens;

		private int _003C_003El__initialThreadId;

		public RedshiftExtractionService _003C_003E4__this;

		private IReadOnlyCollection<TableDto> tables;

		public IReadOnlyCollection<TableDto> _003C_003E3__tables;

		private CancellationToken cancellationToken;

		public CancellationToken _003C_003E3__cancellationToken;

		private Task _003CextractionTask_003E5__2;

		private IAsyncEnumerator<ExtractionResult> _003C_003E7__wrap2;

		private object _003C_003E7__wrap3;

		private int _003C_003E7__wrap4;

		private ValueTaskAwaiter<bool> _003C_003Eu__1;

		private ValueTaskAwaiter _003C_003Eu__2;

		private TaskAwaiter _003C_003Eu__3;

		ExtractionResult IAsyncEnumerator<ExtractionResult>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public _003CExtractTablesAsync_003Ed__10(int _003C_003E1__state)
		{
			_003C_003Et__builder = AsyncIteratorMethodBuilder.Create();
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			RedshiftExtractionService redshiftExtractionService = _003C_003E4__this;
			try
			{
				ValueTaskAwaiter awaiter2;
				TaskAwaiter awaiter;
				object obj2;
				switch (num)
				{
				default:
					if (!_003C_003Ew__disposeMode)
					{
						num = (_003C_003E1__state = -1);
						int maxParallelExtractions = redshiftExtractionService.MaxParallelExtractions;
						Dictionary<TableMetadataRedshift, IExtractionStrategy> tablesWithStrategies = redshiftExtractionService.GetTablesWithStrategies(tables);
						Channel<ExtractionResult> channel = Channel.CreateBounded<ExtractionResult>(maxParallelExtractions);
						_003CextractionTask_003E5__2 = redshiftExtractionService.CreateExtractionTask(cancellationToken, tablesWithStrategies, maxParallelExtractions, channel);
						_003C_003E7__wrap2 = channel.Reader.ReadAllAsync(cancellationToken).GetAsyncEnumerator();
						_003C_003E7__wrap3 = null;
						_003C_003E7__wrap4 = 0;
						goto case -4;
					}
					goto end_IL_000e;
				case -4:
				case 0:
					try
					{
						ValueTaskAwaiter<bool> awaiter3;
						if (num != -4)
						{
							if (num != 0)
							{
								goto IL_00f8;
							}
							awaiter3 = _003C_003Eu__1;
							_003C_003Eu__1 = default(ValueTaskAwaiter<bool>);
							num = (_003C_003E1__state = -1);
							goto IL_0163;
						}
						num = (_003C_003E1__state = -1);
						if (!_003C_003Ew__disposeMode)
						{
							goto IL_00f8;
						}
						goto end_IL_00b1;
						IL_00f8:
						_003C_003E2__current = null;
						awaiter3 = _003C_003E7__wrap2.MoveNextAsync().GetAwaiter();
						if (!awaiter3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter3;
							_003CExtractTablesAsync_003Ed__10 stateMachine = this;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref stateMachine);
							return;
						}
						goto IL_0163;
						IL_0163:
						if (awaiter3.GetResult())
						{
							ExtractionResult current = _003C_003E7__wrap2.Current;
							_003C_003E2__current = current;
							num = (_003C_003E1__state = -4);
							goto IL_0357;
						}
						end_IL_00b1:;
					}
					catch (object obj)
					{
						_003C_003E7__wrap3 = obj;
					}
					if (_003C_003E7__wrap2 != null)
					{
						_003C_003E2__current = null;
						awaiter2 = _003C_003E7__wrap2.DisposeAsync().GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = awaiter2;
							_003CExtractTablesAsync_003Ed__10 stateMachine = this;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref stateMachine);
							return;
						}
						goto IL_01f0;
					}
					goto IL_01f7;
				case 1:
					awaiter2 = _003C_003Eu__2;
					_003C_003Eu__2 = default(ValueTaskAwaiter);
					num = (_003C_003E1__state = -1);
					goto IL_01f0;
				case 2:
					{
						awaiter = _003C_003Eu__3;
						_003C_003Eu__3 = default(TaskAwaiter);
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01f0:
					awaiter2.GetResult();
					goto IL_01f7;
					IL_01f7:
					obj2 = _003C_003E7__wrap3;
					if (obj2 != null)
					{
						ExceptionDispatchInfo.Capture((obj2 as Exception) ?? throw obj2).Throw();
					}
					_ = _003C_003E7__wrap4;
					if (!_003C_003Ew__disposeMode)
					{
						_003C_003E7__wrap3 = null;
						_003C_003E7__wrap2 = null;
						_003C_003E2__current = null;
						awaiter = _003CextractionTask_003E5__2.GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__3 = awaiter;
							_003CExtractTablesAsync_003Ed__10 stateMachine = this;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref stateMachine);
							return;
						}
						break;
					}
					goto end_IL_000e;
				}
				awaiter.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CextractionTask_003E5__2 = null;
				_003C_003E7__wrap2 = null;
				_003C_003E7__wrap3 = null;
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
			_003CextractionTask_003E5__2 = null;
			_003C_003E7__wrap2 = null;
			_003C_003E7__wrap3 = null;
			if (_003C_003Ex__combinedTokens != null)
			{
				_003C_003Ex__combinedTokens.Dispose();
				_003C_003Ex__combinedTokens = null;
			}
			_003C_003E2__current = null;
			_003C_003Et__builder.Complete();
			_003C_003Ev__promiseOfValueOrEnd.SetResult(result: false);
			return;
			IL_0357:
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
		IAsyncEnumerator<ExtractionResult> IAsyncEnumerable<ExtractionResult>.GetAsyncEnumerator(CancellationToken cancellationToken = default(CancellationToken))
		{
			_003CExtractTablesAsync_003Ed__10 _003CExtractTablesAsync_003Ed__;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = -3;
				_003C_003Et__builder = AsyncIteratorMethodBuilder.Create();
				_003C_003Ew__disposeMode = false;
				_003CExtractTablesAsync_003Ed__ = this;
			}
			else
			{
				_003CExtractTablesAsync_003Ed__ = new _003CExtractTablesAsync_003Ed__10(-3)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			_003CExtractTablesAsync_003Ed__.tables = _003C_003E3__tables;
			if (_003C_003E3__cancellationToken.Equals(default(CancellationToken)))
			{
				_003CExtractTablesAsync_003Ed__.cancellationToken = cancellationToken;
			}
			else if (cancellationToken.Equals(_003C_003E3__cancellationToken) || cancellationToken.Equals(default(CancellationToken)))
			{
				_003CExtractTablesAsync_003Ed__.cancellationToken = _003C_003E3__cancellationToken;
			}
			else
			{
				_003C_003Ex__combinedTokens = CancellationTokenSource.CreateLinkedTokenSource(_003C_003E3__cancellationToken, cancellationToken);
				_003CExtractTablesAsync_003Ed__.cancellationToken = _003C_003Ex__combinedTokens.Token;
			}
			return _003CExtractTablesAsync_003Ed__;
		}

		[DebuggerHidden]
		ValueTask<bool> IAsyncEnumerator<ExtractionResult>.MoveNextAsync()
		{
			if (_003C_003E1__state == -2)
			{
				return default(ValueTask<bool>);
			}
			_003C_003Ev__promiseOfValueOrEnd.Reset();
			_003CExtractTablesAsync_003Ed__10 stateMachine = this;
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
			_003CExtractTablesAsync_003Ed__10 stateMachine = this;
			_003C_003Et__builder.MoveNext(ref stateMachine);
			return new ValueTask(this, _003C_003Ev__promiseOfValueOrEnd.Version);
		}
	}

	private readonly ITableAnalyzer _tableAnalyzer;

	private readonly IEnumerable<IExtractionStrategy> _extractionStrategies;

	private readonly ILogger<RedshiftExtractionService> _logger;

	private readonly RedshiftMigrationSettings _migrationSettings;

	private readonly IDataMigrationTelemetryService _telemetryService;

	public int MaxParallelExtractions { get; set; } = 5;

	public RedshiftExtractionService(ITableAnalyzer tableAnalyzer, IEnumerable<IExtractionStrategy> extractionStrategies, ILogger<RedshiftExtractionService> logger, IDataMigrationTelemetryService telemetryService, MigrationSettings migrationSettings)
	{
		_tableAnalyzer = tableAnalyzer;
		_extractionStrategies = extractionStrategies;
		_logger = logger;
		_migrationSettings = (RedshiftMigrationSettings)migrationSettings;
		_telemetryService = telemetryService;
	}

	[AsyncIteratorStateMachine(typeof(_003CExtractTablesAsync_003Ed__10))]
	public IAsyncEnumerable<ExtractionResult> ExtractTablesAsync(IReadOnlyCollection<TableDto> tables, [EnumeratorCancellation] CancellationToken cancellationToken = default(CancellationToken))
	{
		return new _003CExtractTablesAsync_003Ed__10(-2)
		{
			_003C_003E4__this = this,
			_003C_003E3__tables = tables,
			_003C_003E3__cancellationToken = cancellationToken
		};
	}

	private async Task CreateExtractionTask(CancellationToken cancellationToken, Dictionary<TableMetadataRedshift, IExtractionStrategy?> tablesWithStrategies, int maxParallelExtractions, Channel<ExtractionResult> channel)
	{
		try
		{
			await Parallel.ForEachAsync<KeyValuePair<TableMetadataRedshift, IExtractionStrategy>>(tablesWithStrategies, new ParallelOptions
			{
				MaxDegreeOfParallelism = maxParallelExtractions,
				CancellationToken = cancellationToken
			}, async delegate(KeyValuePair<TableMetadataRedshift, IExtractionStrategy> entry, CancellationToken ct)
			{
				TableMetadataRedshift key = entry.Key;
				IExtractionStrategy value = entry.Value;
				TableMetadataRedshift tableMetadata = key;
				try
				{
					ExtractionResult item = await ExtractTableAsync(tableMetadata, value, ct);
					await channel.Writer.WriteAsync(item, ct);
				}
				catch (Exception exception2)
				{
					_logger.LogError(exception2, $"Unhandled exception extracting table {tableMetadata}");
					_telemetryService.TrackException(exception2, "RedshiftExtractionService.CreateExtractionTask.ExtractTableAsync");
				}
			});
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "Unexpected error in extraction service.");
			_telemetryService.TrackException(exception, "RedshiftExtractionService.CreateExtractionTask");
		}
		finally
		{
			channel.Writer.Complete();
		}
	}

	private async Task<ExtractionResult> ExtractTableAsync(TableMetadata tableMetadata, IExtractionStrategy? strategy, CancellationToken cancellationToken)
	{
		TableMetadataRedshift redshiftTableMetadata = (TableMetadataRedshift)tableMetadata;
		if (strategy == null)
		{
			return ExtractionResult.Failure(redshiftTableMetadata, null, "Not found", TimeSpan.Zero, 0L, "Table is not supported for data migration.");
		}
		string tablePath = _migrationSettings.GetTableStagePath(tableMetadata);
		if (!redshiftTableMetadata.IsSnowflakeCompatible)
		{
			string text = $"Unable to perform data extraction for table {tableMetadata}. It is not compatible with Snowflake.";
			_logger.LogError(text);
			return new ExtractionResult(tableMetadata, tablePath, ExtractionStatus.Failure, TimeSpan.FromSeconds(0L), redshiftTableMetadata.TotalRows, strategy.Name, text);
		}
		try
		{
			_logger.LogInformation($"Starting data extraction for table {redshiftTableMetadata} using strategy '{strategy.Name}'.");
			ExtractionResult extractionResult = await strategy.ExtractAsync(redshiftTableMetadata, cancellationToken);
			_logger.LogInformation($"Finished data extraction for table {redshiftTableMetadata} - Status: {extractionResult.Status}, Rows: {extractionResult.TotalRows}, Duration: {extractionResult.Duration}.");
			return extractionResult;
		}
		catch (OperationCanceledException)
		{
			_logger.LogWarning($"Data Extraction cancelled for table {redshiftTableMetadata}.");
			return ExtractionResult.Cancelled(redshiftTableMetadata, tablePath, TimeSpan.Zero, strategy.Name, 0L);
		}
		catch (Exception ex2)
		{
			_logger.LogError(ex2, $"Unhandled exception during data extraction for table {redshiftTableMetadata}.");
			return ExtractionResult.Failure(tableMetadata, null, strategy?.Name, TimeSpan.Zero, 0L, "Unhandled exception: " + ex2.Message);
		}
	}

	private Dictionary<TableMetadataRedshift, IExtractionStrategy?> GetTablesWithStrategies(IReadOnlyCollection<TableDto> tables)
	{
		return (from tableMetadata in tables.Select(delegate(TableDto table)
			{
				if (!(_tableAnalyzer.GetTable(table.Schema, table.Name) is TableMetadataRedshift existingTableMetadata))
				{
					_logger.LogWarning($"Table {table.Schema}.{table.Name} was not analyzed. Skipping extraction.");
					return (TableMetadataRedshift)null;
				}
				return new TableMetadataRedshift(existingTableMetadata, table.TargetSchema, table.TargetName);
			})
			where tableMetadata != null
			select tableMetadata).ToDictionary((TableMetadataRedshift tableMetadata) => tableMetadata, (TableMetadataRedshift tableMetadata) => _extractionStrategies.FirstOrDefault((IExtractionStrategy s) => s.Qualifies(tableMetadata)));
	}
}
