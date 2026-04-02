using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Mobilize.Common.ElectronCGIAdapter;
using Serilog;
using Serilog.Events;
using Serilog.Extensions.Logging;
using Snowflake.AiVerification.Interfaces;
using Snowflake.AiVerification.Jobs;
using Snowflake.AiVerification.Jobs.Results;
using Snowflake.AiVerification.Models;
using Snowflake.AiVerification.Models.Job;
using Snowflake.AiVerification.Models.Status;
using Snowflake.AiVerification.Utils;
using Snowflake.DataMigrator.Core.Connectors.ConnectionStringBuilders;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;
using Snowflake.SnowConvert.Jobs.Services.Credentials;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;

namespace Snowflake.AiVerification;

[ExcludeFromCodeCoverage]
public class AiVerificationServerV2(ICredentialsManager credentialsManager) : ICgiServer
{
	private delegate Task<OrchestrationResult> JobInitializer(SnowflakeConnectionStringBuilder connectionStringBuilder, Snowflake.AiVerification.Models.CodePaths codePaths, ILoggerFactory loggerFactory);

	private const string AiVerificationLogName = "ai-verification-v2.log";

	private readonly Dictionary<string, CancellationTokenSource> listenersCancellationTokensByJobId = new Dictionary<string, CancellationTokenSource>();

	private readonly Lock lockObj = new Lock();

	private readonly VerificationOrchestratorV2 orchestrator = new VerificationOrchestratorV2();

	private readonly TimeSpan progressReportsFrequency = TimeSpan.FromSeconds(5L);

	public string Prefix => "ai-verification-v2";

	public void SubscribeConnection(IExecutionConnection connection)
	{
		SubscribeStartJob(connection);
		SubscribeLoadJob(connection);
		SubscribeGetJobStatus(connection);
		SubscribeStopListeningForJobStatus(connection);
		SubscribeCancelAgentJob(connection);
		SubscribeGetCapabilities(connection);
	}

	private void SubscribeStartJob(IExecutionConnection connection)
	{
		connection.OnAsync("startJob", async (JobStartingInfo jobInfo) => await LoadOrExecuteJob(connection, jobInfo, async (SnowflakeConnectionStringBuilder connectionStringBuilder, Snowflake.AiVerification.Models.CodePaths codePaths, ILoggerFactory logger) => await orchestrator.ExecuteVerificationJobAsync(connectionStringBuilder, jobInfo, codePaths, logger)));
	}

	private void SubscribeLoadJob(IExecutionConnection connection)
	{
		connection.OnAsync("loadJob", async (JobLoadingInfo jobInfo) => await LoadOrExecuteJob(connection, jobInfo, async (SnowflakeConnectionStringBuilder connectionStringBuilder, Snowflake.AiVerification.Models.CodePaths codePaths, ILoggerFactory loggerFactory) => await orchestrator.LoadVerificationJobAsync(jobInfo.JobId, connectionStringBuilder, jobInfo.ProjectGuid, codePaths, jobInfo.SelectedObjects, loggerFactory)));
	}

	private void SubscribeGetJobStatus(IExecutionConnection connection)
	{
		connection.OnAsync("getJobStatus", async (JobStatusInfo jobInfo) => await orchestrator.GetJobStatusAsync(jobInfo.JobId, jobInfo.ProjectGuid));
	}

	private void SubscribeStopListeningForJobStatus(IExecutionConnection connection)
	{
		connection.OnAsync("stopListeningForJobStatus", async delegate(string jobId)
		{
			try
			{
				if (listenersCancellationTokensByJobId.TryGetValue(jobId, out CancellationTokenSource value))
				{
					await value.CancelAsync();
					return true;
				}
				return false;
			}
			catch
			{
				return false;
			}
		});
	}

	private void SubscribeCancelAgentJob(IExecutionConnection connection)
	{
		connection.OnAsync("cancelAgentJob", async delegate(JobStatusInfo jobInfo)
		{
			_ = 1;
			try
			{
				if (!listenersCancellationTokensByJobId.TryGetValue(jobInfo.JobId, out CancellationTokenSource value))
				{
					return OrchestrationResult.FromPartial(null, new PartialOrchestrationResult(new UnexpectedError
					{
						InternalMessage = "The specified jobId " + jobInfo.JobId + " was not found."
					}));
				}
				await value.CancelAsync();
				listenersCancellationTokensByJobId.Remove(jobInfo.JobId);
				return await orchestrator.CancelJobAsync(jobInfo.JobId, jobInfo.ProjectGuid);
			}
			catch (Exception ex)
			{
				return OrchestrationResult.FromPartial(null, new PartialOrchestrationResult(new UnexpectedError
				{
					InternalMessage = ex.Message
				}));
			}
		});
	}

	private void SubscribeGetCapabilities(IExecutionConnection connection)
	{
		connection.OnAsync("getCapabilities", async delegate(CapabilitiesInfo capabilitiesInfo)
		{
			_ = 1;
			try
			{
				SnowflakeConnectionStringBuilder connectionStringBuilder = new SnowflakeConnectionStringBuilder(await LoadConnectionStringAsync(capabilitiesInfo.CredentialsId));
				ILoggerFactory loggerFactory = CreateLoggerFactory(Path.GetTempPath());
				return await orchestrator.GetCapabilitiesAsync(connectionStringBuilder, loggerFactory);
			}
			catch (Exception exception)
			{
				CreateLoggerFactory(Path.GetTempPath()).CreateLogger<AiVerificationServerV2>().LogError(exception, "An error occurred while getting capabilities.");
				return (Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models.AiVerificationCapabilitiesResult?)null;
			}
		});
	}

	private async Task<string> LoadConnectionStringAsync(string credentialsId)
	{
		string obj = await credentialsManager.LoadConnectionStringAsync(new QualifiedCredentialsId(DbType.Snowflake, credentialsId));
		if (string.IsNullOrEmpty(obj))
		{
			throw new InvalidOperationException("Failed to load connection string for credentials ID: " + credentialsId);
		}
		return obj;
	}

	private async Task<OrchestrationResult> LoadOrExecuteJob(IExecutionConnection connection, JobInfo jobInfo, JobInitializer jobInitializer)
	{
		Microsoft.Extensions.Logging.ILogger logger = null;
		IVerificationJob job = null;
		try
		{
			string aiVerificationOutputPath = jobInfo.TargetCodeDirectoryPath;
			Directory.CreateDirectory(aiVerificationOutputPath);
			ILoggerFactory loggerFactory = CreateLoggerFactory(aiVerificationOutputPath);
			logger = loggerFactory.CreateLogger<AiVerificationServerV2>();
			string obj = await LoadConnectionStringAsync(jobInfo.CredentialsId);
			Snowflake.AiVerification.Models.CodePaths codePaths = new Snowflake.AiVerification.Models.CodePaths
			{
				SourceDirectoryPath = jobInfo.SourceCodeDirectoryPath,
				ConvertedDirectoryPath = jobInfo.ConvertedCodeDirectoryPath,
				AiVerificationOutputPath = aiVerificationOutputPath
			};
			string connectionString = obj + "database=;schema=;";
			OrchestrationResult orchestrationResult = await jobInitializer(new SnowflakeConnectionStringBuilder(connectionString), codePaths, loggerFactory);
			if (!orchestrationResult.Ok || orchestrationResult.Job == null)
			{
				logger.LogError("Failed to initialize the AI verification job.");
				WriteErrorsToLog(orchestrationResult.Errors);
				return orchestrationResult;
			}
			job = orchestrationResult.Job;
			job.StatusUpdated += delegate(object _, JobStatus update)
			{
				using (logger.BeginScope($"Processing Job Status [Job ID = {update.Id}, Timestamp = {update.Timestamp:O}]"))
				{
				}
				using (lockObj.EnterScope())
				{
					connection.Send("reportProgress", update);
				}
			};
			CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
			job.StartListeningForProgressUpdates(progressReportsFrequency, cancellationTokenSource.Token);
			listenersCancellationTokensByJobId[job.JobId] = cancellationTokenSource;
			return orchestrationResult;
		}
		catch (Exception ex)
		{
			logger?.LogError(ex, "An error occured while starting the AI verification job.");
			Exception innermostException = ExceptionUtils.GetInnermostException(ex);
			UnexpectedError unexpectedError = new UnexpectedError
			{
				InternalMessage = innermostException.Message
			};
			return new OrchestrationResult(job, unexpectedError);
		}
	}

	private static SerilogLoggerFactory CreateLoggerFactory(string aiVerificationOutputPath)
	{
		string path = Path.Combine(aiVerificationOutputPath, "ai-verification-v2.log");
		return new SerilogLoggerFactory(new LoggerConfiguration().WriteTo.File(path, LogEventLevel.Verbose, "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}", null, 1073741824L, null, buffered: false, shared: false, null, RollingInterval.Day, rollOnFileSizeLimit: false, 31).CreateLogger());
	}

	private static void WriteErrorsToLog(BaseOrchestrationError[] errors)
	{
		foreach (BaseOrchestrationError baseOrchestrationError in errors)
		{
			Log.Error("\tError: {Message}", baseOrchestrationError.GenerateMessageForLog());
			if (!string.IsNullOrEmpty(baseOrchestrationError.InternalMessage))
			{
				Log.Error("\t\tInternal Message: {InternalMessage}", baseOrchestrationError.InternalMessage);
			}
		}
	}
}
