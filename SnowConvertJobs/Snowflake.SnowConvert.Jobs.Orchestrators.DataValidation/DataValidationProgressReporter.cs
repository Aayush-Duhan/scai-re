using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.DataValidation.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.DataValidation.Models.Messages;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.DataValidation;

public class DataValidationProgressReporter(JobContext<DataValidationStateData> context, ILogger logger)
{
	private readonly List<string> errorLines = new List<string>();

	public string? LastError
	{
		get
		{
			if (errorLines.Count <= 0)
			{
				return null;
			}
			return string.Join(Environment.NewLine, errorLines);
		}
	}

	public void ProcessStandardOutput(string rawMessage)
	{
		try
		{
			logger.LogDebug("[Data Validation Job {jobId} | stdout] {rawMessage}", context.JobId, rawMessage);
			DataValidationMessage dataValidationMessage = JsonConvert.DeserializeObject<DataValidationMessage>(rawMessage);
			if (dataValidationMessage != null && !(dataValidationMessage.Code != "TableDataValidationProgress"))
			{
				DataValidationProgressMessage dataValidationProgressMessage = JsonConvert.DeserializeObject<DataValidationProgressMessage>(rawMessage);
				if (dataValidationProgressMessage != null)
				{
					ProcessProgressMessage(dataValidationProgressMessage);
				}
			}
		}
		catch (JsonException exception)
		{
			logger.LogWarning(exception, "[Data Validation Job {jobId}] An error occurred while processing stdout", context.JobId);
		}
	}

	public void ProcessStandardError(string rawMessage)
	{
		logger.LogWarning("[Data Validation Job {jobId} | stderr] {rawMessage}", context.JobId, rawMessage);
		errorLines.Add(rawMessage);
		context.ReportProgress(delegate(JobState<DataValidationStateData> prevState)
		{
			JobState<DataValidationStateData> jobState = prevState.Clone();
			jobState.Data.ErrorMessage = string.Join(Environment.NewLine, errorLines);
			return jobState;
		});
	}

	private void ProcessProgressMessage(DataValidationProgressMessage message)
	{
		context.ReportProgress(delegate(JobState<DataValidationStateData> prevState)
		{
			JobState<DataValidationStateData> jobState = prevState.Clone();
			jobState.Data.CurrentTable = message.Metadata.Table;
			jobState.Data.StartedTables++;
			int num = Math.Max(0, jobState.Data.StartedTables - 1);
			jobState.Percentage = (float)num / (float)jobState.Data.TotalTables;
			return jobState;
		});
	}
}
