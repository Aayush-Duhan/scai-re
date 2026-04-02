using System;
using Snowflake.DataMigrator.Core.Infrastructure.Dtos;
using Snowflake.DataMigrator.Core.Infrastructure.Progress;
using Snowflake.DataMigrator.Core.PreMigration;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.DataMigration.Models;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.DataMigration;

public class PreMigrationProgressReporter : IProgressReporter<PreMigrationTaskProgressDto>
{
	private readonly JobContext<DataMigrationStateData> jobContext;

	public PreMigrationProgressReporter(JobContext<DataMigrationStateData> jobContext)
	{
		this.jobContext = jobContext;
	}

	public void ReportProgress(PreMigrationTaskProgressDto progressMetadata)
	{
		jobContext.ReportProgress(delegate(JobState<DataMigrationStateData> jobState)
		{
			JobState<DataMigrationStateData> jobState2 = jobState.Clone();
			if (string.Equals(progressMetadata.Status, PreMigrationHandlerStatus.Failed.ToString()))
			{
				jobState2.Status = JobStatus.Failed;
				jobState2.Message = progressMetadata.ErrorMessage;
				jobState2.Data.Phase = DataMigrationPhase.Failed;
			}
			else
			{
				jobState2.Data.Phase = DataMigrationPhase.Initializing;
			}
			jobState2.Data.Timestamp = DateTime.UtcNow;
			jobState2.Data.ErrorMessages.Add(progressMetadata.ErrorMessage);
			jobState2.Data.PreMigrationStatus = progressMetadata.Status;
			return jobState2;
		});
	}
}
