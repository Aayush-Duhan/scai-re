namespace Mobilize.Common.TelemetryMonitor.Interfaces;

public interface IEvent
{
	long SequenceNumber { get; }

	bool IsException();
}
