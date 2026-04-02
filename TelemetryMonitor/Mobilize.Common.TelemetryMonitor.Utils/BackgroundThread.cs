using System;
using System.Threading;
using System.Threading.Tasks;

namespace Mobilize.Common.TelemetryMonitor.Utils;

public sealed class BackgroundThread : IAsyncDisposable
{
	private const int MillisecondsBeforeForcefulTermination = 5000;

	private readonly Thread actualThread;

	private readonly ManualResetEvent terminateEvent = new ManualResetEvent(initialState: false);

	private readonly CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();

	private readonly Func<CancellationToken, Task> asyncAction;

	private readonly bool executeManyTimes;

	private readonly TimeSpan delayBetweenExecutions;

	private bool disposedValue;

	public BackgroundThread(Func<CancellationToken, Task> asyncAction, bool executeManyTimes, TimeSpan delayBetweenExecutions)
	{
		BackgroundThread backgroundThread = this;
		this.asyncAction = asyncAction;
		this.executeManyTimes = executeManyTimes;
		this.delayBetweenExecutions = delayBetweenExecutions;
		CancellationToken cancellationToken = cancellationTokenSource.Token;
		actualThread = new Thread((ThreadStart)delegate
		{
			try
			{
				backgroundThread.PerformAction().Wait(cancellationToken);
			}
			catch (OperationCanceledException)
			{
			}
		});
	}

	public void Start()
	{
		actualThread.Start();
	}

	private async Task PerformAction()
	{
		do
		{
			await asyncAction(cancellationTokenSource.Token);
		}
		while (!disposedValue && executeManyTimes && !terminateEvent.WaitOne(delayBetweenExecutions));
	}

	private async Task Terminate()
	{
		if (!actualThread.IsAlive)
		{
			return;
		}
		cancellationTokenSource.Cancel();
		bool wasAbleToTerminate = terminateEvent.Set();
		int millisecondsPassed = 0;
		while (wasAbleToTerminate && millisecondsPassed < 5000)
		{
			if (!actualThread.IsAlive)
			{
				return;
			}
			await Task.Delay(200);
			millisecondsPassed += 200;
		}
		try
		{
			actualThread.Interrupt();
		}
		catch (ThreadInterruptedException)
		{
		}
	}

	public async ValueTask DisposeAsync()
	{
		if (!disposedValue)
		{
			disposedValue = true;
			await Terminate();
		}
	}
}
