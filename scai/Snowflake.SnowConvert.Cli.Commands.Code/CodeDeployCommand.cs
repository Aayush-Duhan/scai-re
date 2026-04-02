using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Cli.Console.Formatting;
using Snowflake.SnowConvert.Cli.Console.Writers;
using Snowflake.SnowConvert.Cli.Services.Reports;
using Snowflake.SnowConvert.Cli.Services.Selectors;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.CodeDeployment;
using Snowflake.SnowConvert.Jobs.Orchestrators.CodeDeployment.Models;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;
using Snowflake.SnowConvert.Jobs.Services.Selectors.Models;
using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Cli.Commands.Code;

public class CodeDeployCommand : JobCommandBase<CodeDeploymentOptions, CodeDeploymentStateData, CodeDeploymentResult, CodeDeployCommandSettings>
{
	private readonly ITopLevelCodeUnitsReportReader reportReader;

	private readonly IObjectSelectorReader selectorReader;

	private static readonly string FinishedDescription = ConsoleFormatters.Highlight("Finished", AnsiColor.Green);

	private const string DeployingDescription = "Deploying Objects";

	protected override SnowflakeConnectionRequirements SnowflakeRequirements
	{
		get
		{
			SnowflakeConnectionRequirements snowflakeConnectionRequirements = new SnowflakeConnectionRequirements();
			snowflakeConnectionRequirements.IsRequired = true;
			snowflakeConnectionRequirements.RequiredFieldsByAuthMethod = SnowflakeConnectionRequirements.BuildRequiredFieldsByAuthMethod(new global::_003C_003Ez__ReadOnlyArray<SnowflakeAuthMethod>(new SnowflakeAuthMethod[4]
			{
				SnowflakeAuthMethod.Standard,
				SnowflakeAuthMethod.ProgrammaticAccessToken,
				SnowflakeAuthMethod.KeyPair,
				SnowflakeAuthMethod.SingleSignOn
			}), new global::_003C_003Ez__ReadOnlyArray<SnowflakeCredentialField>(new SnowflakeCredentialField[3]
			{
				SnowflakeCredentialField.Account,
				SnowflakeCredentialField.Username,
				SnowflakeCredentialField.Database
			}), SnowflakeConnectionRequirements.DefaultAuthMethodFields());
			return snowflakeConnectionRequirements;
		}
	}

	public CodeDeployCommand(CommandDependencies dependencies, ICodeDeploymentOrchestrator orchestrator, ITopLevelCodeUnitsReportReader reportReader, IObjectSelectorReader selectorReader, IResultWriter<CodeDeploymentOptions, CodeDeploymentResult> writer)
		: base((IJobOrchestrator<CodeDeploymentOptions, CodeDeploymentResult, CodeDeploymentStateData>)orchestrator, writer, dependencies)
	{
		this.reportReader = reportReader;
		this.selectorReader = selectorReader;
	}

	protected override Result<CodeDeploymentOptions> BuildOptions(CodeDeployCommandSettings settings)
	{
		Logger.LogDebug("Using source language: {SourceLanguage}", base.ProjectMetadata.SourceDialect);
		Result<IReadOnlyList<CodeDeploymentOptions.CodeDeploymentObject>> deployableObjects = reportReader.GetDeployableObjects(base.ProjectRoot);
		if (!deployableObjects.Ok)
		{
			return Result<CodeDeploymentOptions>.Failure(deployableObjects.Error);
		}
		IReadOnlyList<CodeDeploymentOptions.CodeDeploymentObject> data = deployableObjects.Data;
		Logger.LogInformation("Found {Count} deployable objects", data.Count);
		if (!string.IsNullOrWhiteSpace(settings.Selector))
		{
			Result<IReadOnlyList<CodeDeploymentOptions.CodeDeploymentObject>> result = FilterBySelector(data, settings.Selector);
			if (!result.Ok)
			{
				return Result<CodeDeploymentOptions>.Failure(result.Error);
			}
			data = result.Data;
			Logger.LogInformation("Filtered to {Count} objects using selector: {Selector}", data.Count, settings.Selector);
		}
		if (data.Count == 0)
		{
			return Result<CodeDeploymentOptions>.Failure("DEP0001");
		}
		return Result<CodeDeploymentOptions>.Success(new CodeDeploymentOptions
		{
			DatabaseType = DbType.Snowflake,
			CredentialsId = base.ResolvedSnowflakeConnectionId,
			Objects = data,
			SelectedDatabase = settings.TargetDatabase,
			RetryAttempts = settings.RetryAttempts
		});
	}

	private Result<IReadOnlyList<CodeDeploymentOptions.CodeDeploymentObject>> FilterBySelector(IReadOnlyList<CodeDeploymentOptions.CodeDeploymentObject> deployableObjects, string selectorName)
	{
		Result<IReadOnlyList<SelectorObject>> result = selectorReader.ReadSelector(base.ProjectRoot, selectorName);
		if (!result.Ok)
		{
			return Result<IReadOnlyList<CodeDeploymentOptions.CodeDeploymentObject>>.Failure(result.Error);
		}
		IReadOnlyList<SelectorObject> data = result.Data;
		HashSet<string> selectedCodeUnitIds = data.Select((SelectorObject s) => s.CodeUnitId).ToHashSet<string>(StringComparer.OrdinalIgnoreCase);
		return Result<IReadOnlyList<CodeDeploymentOptions.CodeDeploymentObject>>.Success(deployableObjects.Where((CodeDeploymentOptions.CodeDeploymentObject obj) => selectedCodeUnitIds.Contains(obj.Name)).ToList());
	}

	protected override void ProcessStateChanged(JobState<CodeDeploymentStateData> state)
	{
		if (state.Data != null)
		{
			int totalObjects = state.Data.TotalObjects;
			int num = state.Data.DeployedObjects + state.Data.FailedObjects;
			if (state.Status.IsTerminal())
			{
				UpdateProgress(100.0, FinishedDescription);
			}
			else if (totalObjects > 0)
			{
				double percentage = (double)num / (double)totalObjects * 100.0;
				string description = $"{"Deploying Objects"} ({num}/{totalObjects})";
				UpdateProgress(percentage, description);
			}
			else
			{
				UpdateProgress(0.0, "No objects to deploy");
			}
		}
		else if (!string.IsNullOrEmpty(state.Message))
		{
			Logger.LogDebug("Job state: {Message}", state.Message);
		}
	}

	protected override int HandleJobResult(JobResult<CodeDeploymentResult> result)
	{
		if (result.Ok && result.Data != null)
		{
			CodeDeploymentResult data = result.Data;
			int num = data.ObjectDeploymentResult.Count((ObjectDeploymentResult r) => r.Deployed);
			int num2 = data.ObjectDeploymentResult.Count - num;
			Logger.LogInformation("Code deployment completed. Deployed: {Deployed}, Failed: {Failed}", num, num2);
			Writer.WriteResults(data);
			return (num2 > 0) ? 1 : 0;
		}
		return base.HandleJobResult(result);
	}
}
