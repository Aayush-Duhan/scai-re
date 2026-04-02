using System;
using System.Threading;
using System.Threading.Tasks;
using Snowflake.AiVerification.Models.Status;

namespace Snowflake.AiVerification.Interfaces;

public interface IProgressManager
{
	event StatusChangedEventHandler StatusUpdated;

	void StartListeningForProgressUpdates(TimeSpan frequency, CancellationToken? token = null);

	Task<JobStatus?> ReadLatestProgressUpdateAsync();
}
