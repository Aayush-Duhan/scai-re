using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Mobilize.Common.TelemetryMonitor.Interfaces;
using Snowflake.SnowConvert.Databases.Abstractions.Models;
using Snowflake.SnowConvert.Databases.Abstractions.Operations;
using Snowflake.SnowConvert.Databases.Factory;
using Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.CodeDeployment.Models;
using Snowflake.SnowConvert.Jobs.Services.Credentials;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.CodeDeployment;

public class CodeDeploymentOrchestrator : JobOrchestratorBase<CodeDeploymentOptions, CodeDeploymentResult, CodeDeploymentStateData>, ICodeDeploymentOrchestrator, IJobOrchestrator<CodeDeploymentOptions, CodeDeploymentResult, CodeDeploymentStateData>
{
	private readonly IDatabaseOperationsFactory dbOperationsFactory;

	public override string JobType => "Code Deployment";

	public CodeDeploymentOrchestrator(IJobManager<CodeDeploymentResult, CodeDeploymentStateData> jobManager, IDatabaseOperationsFactory dbOperationsFactory, ICredentialsManager credentialsManager, ITelemetryService telemetryService, ILogger<CodeDeploymentOrchestrator>? logger = null)
		: base(jobManager, credentialsManager, telemetryService, (ILogger<JobOrchestratorBase<CodeDeploymentOptions, CodeDeploymentResult, CodeDeploymentStateData>>?)logger)
	{
		this.dbOperationsFactory = dbOperationsFactory;
	}

	protected override void OnInitializeTelemetryServiceTags(string migrationProjectId, JobContext<CodeDeploymentStateData> jobContext, CodeDeploymentOptions options)
	{
		TelemetryService.CommonTags["databaseType"] = options.DatabaseType.ToString();
	}

	protected override object GetTelemetryJobInitialStatePayload(JobContext<CodeDeploymentStateData> jobContext)
	{
		return new
		{
			StartTime = DateTime.UtcNow.ToString("o"),
			TotalObjects = jobContext.State.Data.TotalObjects
		};
	}

	protected override object GetTelemetryJobCompletedStatePayload(CodeDeploymentResult result)
	{
		return new
		{
			StartTime = result.StartTime,
			EndTime = result.EndTime,
			Units = result.Units,
			Errors = result.Errors,
			ExecutionTimeInMilliseconds = result.ExecutionTimeInMilliseconds,
			Status = result.Status.ToString(),
			DeployObjects = result.ObjectDeploymentResult.Count
		};
	}

	protected override async Task<CodeDeploymentResult> StartJobAsync(CodeDeploymentOptions options, JobContext<CodeDeploymentStateData> jobContext)
	{
		_ = 1;
		try
		{
			string connectionString = await CredentialsManager.LoadConnectionStringAsync(new QualifiedCredentialsId
			{
				DbType = options.DatabaseType,
				Id = options.CredentialsId
			});
			ITargetDatabaseOperations dbOperations = dbOperationsFactory.CreateTargetOperations(connectionString, jobContext.CancellationToken);
			return await DeployObjects(options, dbOperations, jobContext);
		}
		catch (Exception ex)
		{
			jobContext.ReportFailure(ex.Message);
			throw;
		}
	}

	private async Task<CodeDeploymentResult> DeployObjects(CodeDeploymentOptions options, ITargetDatabaseOperations dbOperations, JobContext<CodeDeploymentStateData> jobContext)
	{
		CodeDeploymentResult result = InitializeDeploymentResult(options.Objects);
		List<string> list = (from o in options.Objects
			where !o.DeploymentOrder.HasValue
			select o.Name).ToList();
		if (list.Count > 0)
		{
			Logger.LogInformation("Objects without deploymentOrder will be placed last (int.MaxValue fallback). Count={Count}. Objects={Objects}", list.Count, string.Join(", ", list));
		}
		IOrderedEnumerable<CodeDeploymentOptions.CodeDeploymentObject> orderedEnumerable = options.Objects.OrderBy((CodeDeploymentOptions.CodeDeploymentObject o) => o.DeploymentOrder ?? int.MaxValue);
		foreach (CodeDeploymentOptions.CodeDeploymentObject item in orderedEnumerable)
		{
			SendProgressUpdate(jobContext, await ProcessSingleObject(item, options.SelectedDatabase, options.RetryAttempts, dbOperations, result));
		}
		FinalizeDeploymentResult(result);
		return result;
	}

	private static CodeDeploymentResult InitializeDeploymentResult(IReadOnlyList<CodeDeploymentOptions.CodeDeploymentObject> objects)
	{
		return new CodeDeploymentResult
		{
			StartTime = DateTime.UtcNow,
			Units = objects.Count,
			Errors = 0,
			Status = JobStatus.InProgress
		};
	}

	private static void SendProgressUpdate(JobContext<CodeDeploymentStateData> jobContext, bool successfullyDeployed)
	{
		jobContext.ReportProgress(delegate(JobState<CodeDeploymentStateData> prevState)
		{
			JobState<CodeDeploymentStateData> jobState = prevState.Clone();
			if (successfullyDeployed)
			{
				jobState.Data.DeployedObjects++;
			}
			else
			{
				jobState.Data.FailedObjects++;
			}
			return jobState;
		});
	}

	private async Task<bool> ProcessSingleObject(CodeDeploymentOptions.CodeDeploymentObject obj, string? selectedDatabase, int? retryAttempts, ITargetDatabaseOperations dbOperations, CodeDeploymentResult result)
	{
		if (!File.Exists(obj.FilePath))
		{
			HandleObjectError(result, obj, "File not found");
			return false;
		}
		string objectDefinition = await File.ReadAllTextAsync(obj.FilePath);
		if (string.IsNullOrWhiteSpace(objectDefinition))
		{
			HandleObjectError(result, obj, "Empty object definition");
			return false;
		}
		string databaseContextForDeployment = ((obj.Type == TopLevelObjectType.Database) ? null : selectedDatabase);
		int maxAttempts = retryAttempts ?? 1;
		for (int attempt = 0; attempt < maxAttempts; attempt++)
		{
			try
			{
				await dbOperations.Deployment.DeployObjectAsync(objectDefinition, databaseContextForDeployment);
				HandleObjectSuccess(result, obj);
				return true;
			}
			catch (Exception ex)
			{
				if (attempt == maxAttempts - 1)
				{
					HandleObjectError(result, obj, ex.Message);
					return false;
				}
				Logger.LogWarning("Deployment attempt {CurrentAttempt} of {MaxAttempts} failed for object {ObjectPath}. Error: {ErrorMessage}. Retrying...", attempt + 1, maxAttempts, obj.Name, ex.Message);
			}
		}
		return false;
	}

	private void HandleObjectSuccess(CodeDeploymentResult result, CodeDeploymentOptions.CodeDeploymentObject obj)
	{
		result.ObjectDeploymentResult.Add(new ObjectDeploymentResult
		{
			ObjectName = obj.Name,
			Deployed = true,
			ErrorMessage = null,
			ObjectType = obj.Type
		});
	}

	private void HandleObjectError(CodeDeploymentResult result, CodeDeploymentOptions.CodeDeploymentObject obj, string error)
	{
		result.Errors++;
		result.ObjectDeploymentResult.Add(new ObjectDeploymentResult
		{
			ObjectName = obj.Name,
			Deployed = false,
			ErrorMessage = error,
			ObjectType = obj.Type
		});
	}

	private static void FinalizeDeploymentResult(CodeDeploymentResult result)
	{
		result.EndTime = DateTime.UtcNow;
		result.Status = JobStatus.Finished;
		result.ExecutionTimeInMilliseconds = (int)result.EndTime.Subtract(result.StartTime).TotalMilliseconds;
	}

	public override CodeDeploymentStateData CreateInitialState(CodeDeploymentOptions options)
	{
		return new CodeDeploymentStateData
		{
			FailedObjects = 0,
			DeployedObjects = 0,
			TotalObjects = options.Objects.Count
		};
	}
}
