using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Mobilize.Common.Contracts.CodeProcessor;
using Mobilize.Common.Contracts.Controller;
using Mobilize.Common.Controller.Interfaces;
using Mobilize.Common.ElectronCGIAdapter;
using Mobilize.Common.Utils.Progress;
using Snowflake.SnowConvert.Cli.Console.Formatting;
using Snowflake.SnowConvert.Cli.Console.Writers;
using Snowflake.SnowConvert.Cli.Infrastructure.Help;
using Snowflake.SnowConvert.Cli.Services.DynamicSettings;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Jobs.Controller;
using Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.CodeConversion;
using Snowflake.SnowConvert.Jobs.Orchestrators.CodeConversion.Models;
using Snowflake.SnowConvert.Jobs.Services.ConversionSettings;
using Snowflake.SnowConvert.Jobs.Services.ConversionSettings.Models;
using Snowflake.SnowConvert.Jobs.Services.Git.Models;
using Snowflake.SnowConvert.Jobs.Services.Licensing;
using Snowflake.SnowConvert.Jobs.Services.Project;
using Snowflake.SnowConvert.Jobs.Services.Project.Models;
using Snowflake.SnowConvert.Jobs.Services.Writers;
using Snowflake.SnowConvert.Results;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.Code;

public class CodeConversionCommand : JobCommandBase<CodeConversionOptions, CodeConversionStateData, ControllerExecutionResult, CodeConversionCommandSettings>
{
	private readonly ICodeConversionOrchestrator codeConversionOrchestrator;

	private readonly IIsolationController controller;

	private readonly ConversionSettingsService conversionSettingsService;

	private readonly ILicensingService licensingService;

	private static readonly string FinishedDescription = ConsoleFormatters.Highlight("Finished", AnsiColor.Green);

	private const string ConvertingDescription = "Converting Code";

	private CommandContext? currentContext;

	private string? currentEtlSourcePath;

	protected override GitStrategy GitStrategy => Snowflake.SnowConvert.Jobs.Services.Git.Models.GitStrategy.VendorBranch("Code Conversion");

	protected override bool ShouldUseStrictParsing => false;

	protected override bool SupportsOfflineMode => true;

	protected override SnowflakeConnectionRequirements SnowflakeRequirements => SnowflakeConnectionRequirements.None;

	public CodeConversionCommand(CommandDependencies dependencies, ICodeConversionOrchestrator orchestrator, IIsolationController controller, IResultWriter<CodeConversionOptions, ControllerExecutionResult> writer, ConversionSettingsService conversionSettingsService)
		: base((IJobOrchestrator<CodeConversionOptions, ControllerExecutionResult, CodeConversionStateData>)orchestrator, writer, dependencies)
	{
		codeConversionOrchestrator = orchestrator;
		this.controller = controller;
		this.conversionSettingsService = conversionSettingsService;
	}

	public override async Task<int> ExecuteAsync(CommandContext context, CodeConversionCommandSettings settings, CancellationToken cancellationToken)
	{
		currentContext = context;
		if (settings.ShowHelp)
		{
			return HandleShowHelp();
		}
		return await base.ExecuteAsync(context, settings, cancellationToken);
	}

	private int HandleShowHelp()
	{
		string text = ProjectService.FindProjectRoot();
		if (string.IsNullOrEmpty(text))
		{
			DisplayAndLogError(Result.CreateError("PRJ0003"));
			return 1;
		}
		Result<ProjectMetadata> result = ProjectService.LoadProjectMetadata(text);
		if (!result.Ok || result.Data == null)
		{
			DisplayAndLogError(result.Error);
			return 1;
		}
		string text2 = result.Data.SourceDialect.ToString();
		SettingsSchema settingsSchema = conversionSettingsService.GetSettingsSchema(text2);
		if (settingsSchema == null)
		{
			DisplayAndLogError(Result.CreateError("CVT0014", ("dialect", text2)));
			return 1;
		}
		DynamicSettingsInterpreter dynamicSettingsInterpreter = new DynamicSettingsInterpreter(settingsSchema, text2);
		HelpRegistry.CommandHelpInfo command = HelpRegistry.GetCommand(HelpRegistry.BuildCommandPath("code", "convert"));
		Grid grid = ConsoleFormatters.CreateGrid();
		HelpPanelRenderer.AddOverviewPanel(grid, "scai " + command?.Usage, command?.Description ?? "");
		string text3 = HelpReflector.BuildOptionsFromSettings(typeof(CodeConversionCommandSettings), "ShowHelp");
		if (!string.IsNullOrEmpty(text3))
		{
			HelpPanelRenderer.AddOptionsPanel(grid, text3);
		}
		dynamicSettingsInterpreter.AddOptionsToGrid(grid);
		if (command != null)
		{
			HelpPanelRenderer.AddExamplesPanel(grid, HelpReflector.FormatExamples(command.Examples));
		}
		Console.Write(grid);
		return 0;
	}

	private Result ActivateCodeProcessor(SourceDialect sourceLanguage)
	{
		try
		{
			Logger.LogDebug("Activating code processor: {SourceLanguage}", sourceLanguage);
			controller.ChangeActiveCodeProcessor(sourceLanguage.ToString(), ExecutionMode.Conversion, isDemoMode: false);
			Logger.LogDebug("Code processor activated for {SourceLanguage}", sourceLanguage);
			return Result.Success();
		}
		catch (Exception exception)
		{
			Logger.LogError(exception, "Failed to activate code processor for {SourceLanguage}", sourceLanguage);
			return Result.Failure("CVT0006", ("sourceLanguage", sourceLanguage.ToString()));
		}
	}

	private Result ValidateExecutionParameters(ProductExecutionParameters executionParameters)
	{
		try
		{
			Logger.LogDebug("Validating execution parameters");
			StatusDto statusDto = codeConversionOrchestrator.ValidateAndGetCodeDescriptor(executionParameters);
			if (!statusDto.ValidationSucceeded)
			{
				string text = statusDto.Error?.Message ?? "Validation failed";
				Logger.LogError("Validation of execution parameters failed: {ErrorMessage}", text);
				return Result.Failure("CVT0007", ("error", text));
			}
			Logger.LogDebug("Execution parameters validated successfully");
			return Result.Success();
		}
		catch (Exception ex)
		{
			Logger.LogError(ex, "Validation of execution parameters failed");
			return Result.Failure("CVT0007", ("error", ex.Message));
		}
	}

	private Result<Dictionary<string, string>> CreateAdditionalParameters(ProjectMetadata metadata, CodeConversionCommandSettings settings)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string> { ["SourceLanguage"] = metadata.SourceDialect.ToString() };
		AddOptionalPathParameter(dictionary, "EtlReplatformSourcesPath", settings.EtlReplatformSourcesPath);
		AddOptionalPathParameter(dictionary, "InputRepointing", settings.InputRepointing);
		AddOptionalPathParameter(dictionary, "AiSkillsPath", settings.EnableEwiSkills);
		if (!string.IsNullOrEmpty(settings.EnableEwiSkills))
		{
			dictionary["OutputAISkills"] = "true";
			Logger.LogDebug("Set OutputAISkills: true");
		}
		string text = (dictionary["ProjectContextPath"] = Path.Combine(base.ProjectRoot, ProjectPaths.ConversionContext));
		Logger.LogDebug("Set ProjectContextPath (write): {Path}", text);
		string text3 = ((!string.IsNullOrEmpty(settings.ContextPath)) ? Path.GetFullPath(settings.ContextPath, base.ProjectRoot) : text);
		if (Directory.Exists(text3))
		{
			dictionary["UserProvidedSymbolsPath"] = text3;
			Logger.LogDebug("Set UserProvidedSymbolsPath (read): {Path}", text3);
		}
		string text4 = metadata.SourceDialect.ToString();
		SettingsSchema settingsSchema = conversionSettingsService.GetSettingsSchema(text4);
		if (settingsSchema == null)
		{
			return Result<Dictionary<string, string>>.Failure("CVT0014", ("dialect", text4));
		}
		DynamicSettingsInterpreter dynamicSettingsInterpreter = new DynamicSettingsInterpreter(settingsSchema, text4);
		if (currentContext?.Remaining?.Parsed != null && currentContext.Remaining.Parsed.Count > 0)
		{
			Logger.LogDebug("Processing {Count} remaining arguments", currentContext.Remaining.Parsed.Count);
			List<CliArgument> list = currentContext.Remaining.Parsed.Select((IGrouping<string, string> group) => new CliArgument
			{
				Name = group.Key,
				Values = group.Where((string value) => value != null).ToList()
			}).ToList();
			Logger.LogDebug("Converted {Count} CLI arguments", list.Count);
			if (!dynamicSettingsInterpreter.TranslateToAdditionalParameters(list, out Dictionary<string, string> additionalParameters, out string error))
			{
				Logger.LogError("Translate additional parameters failed: {ErrorMessage}", error);
				return Result<Dictionary<string, string>>.Failure("CVT0013", ("error", error));
			}
			foreach (KeyValuePair<string, string> item in additionalParameters)
			{
				dictionary[item.Key] = item.Value;
				Logger.LogDebug("Set dynamic parameter: {Key} = {Value}", item.Key, item.Value);
			}
		}
		if (!dynamicSettingsInterpreter.HasAllRequiredOptions(dictionary, out string error2))
		{
			Logger.LogError("Missing required options: {ErrorMessage}", error2);
			return Result<Dictionary<string, string>>.Failure("CVT0013", ("error", error2));
		}
		dynamicSettingsInterpreter.AddDefaultValues(dictionary);
		return Result<Dictionary<string, string>>.Success(dictionary);
	}

	private ProductExecutionParameters CreateProductExecutionParameters(CodeConversionOptions options, Dictionary<string, string> additionalParameters)
	{
		return new ProductExecutionParameters(options.InputPath, options.OutputPath, ExecutionMode.Conversion, additionalParameters);
	}

	private void AddOptionalPathParameter(Dictionary<string, string> parameters, string parameterName, string? path)
	{
		if (!string.IsNullOrEmpty(path))
		{
			parameters[parameterName] = path;
			Logger.LogDebug("Set {ParameterName}: {Path}", parameterName, path);
		}
	}

	protected override Result<CodeConversionOptions> BuildOptions(CodeConversionCommandSettings settings)
	{
		Logger.LogDebug("Using source language: {SourceLanguage}", base.ProjectMetadata.SourceDialect);
		Result result = ActivateCodeProcessor(base.ProjectMetadata.SourceDialect);
		if (!result.Ok)
		{
			return Result<CodeConversionOptions>.Failure(result.Error);
		}
		CodeConversionOptions codeConversionOptions = new CodeConversionOptions
		{
			InputPath = Path.Combine(base.ProjectRoot, "source"),
			OutputPath = Path.Combine(base.ProjectRoot, "converted"),
			SourceLanguage = base.ProjectMetadata.SourceDialect.ToString(),
			EtlReplatformSourcesPath = settings.EtlReplatformSourcesPath,
			InputRepointing = settings.InputRepointing,
			ShowDetailedEwis = settings.ShowDetailedEwis
		};
		currentEtlSourcePath = settings.EtlReplatformSourcesPath;
		Result<Dictionary<string, string>> result2 = CreateAdditionalParameters(base.ProjectMetadata, settings);
		if (!result2.Ok || result2.Data == null)
		{
			return Result<CodeConversionOptions>.Failure(result2.Error);
		}
		Dictionary<string, string> data = result2.Data;
		ProductExecutionParameters executionParameters = CreateProductExecutionParameters(codeConversionOptions, data);
		Result result3 = ValidateExecutionParameters(executionParameters);
		if (!result3.Ok)
		{
			return Result<CodeConversionOptions>.Failure(result3.Error);
		}
		return Result<CodeConversionOptions>.Success(codeConversionOptions);
	}

	protected override void ProcessStateChanged(JobState<CodeConversionStateData> state)
	{
		if (state.Data?.Descriptor != null)
		{
			IProgressDescriptor descriptor = state.Data.Descriptor;
			if (state.Data.Descriptor.Status == ProgressStatus.Completed)
			{
				UpdateProgress(descriptor.Percentage, FinishedDescription);
				return;
			}
			IsolatedProgressDescriptor isolatedProgressDescriptor = descriptor.SubProgressDescriptors.OfType<IsolatedProgressDescriptor>().FirstOrDefault();
			string description = ((isolatedProgressDescriptor != null) ? GetStageTitle(isolatedProgressDescriptor) : "Converting Code");
			UpdateProgress(descriptor.Percentage, description);
		}
		else if (!string.IsNullOrEmpty(state.Message))
		{
			Logger.LogDebug("Job state: {Message}", state.Message);
		}
	}

	private string? GetStageTitle(IsolatedProgressDescriptor descriptor)
	{
		List<IProgressDescriptor> list = descriptor.SubProgressDescriptors.ToList();
		int count = list.Count;
		if (count == 0)
		{
			return null;
		}
		int num = list.FindIndex((IProgressDescriptor s) => s.Status == ProgressStatus.InProgress);
		if (num < 0)
		{
			num = list.FindLastIndex((IProgressDescriptor s) => s.Status == ProgressStatus.Completed);
		}
		if (num < 0)
		{
			num = 0;
		}
		IProgressDescriptor progressDescriptor = list[num];
		return $"{progressDescriptor.Title} ({num + 1}/{count})";
	}

	private Result<ControllerExecutionResult> ValidateExecutionResult(ControllerExecutionResult executionResult)
	{
		if (executionResult.CodeProcessorExecutionsResult == null || executionResult.CodeProcessorExecutionsResult.Count() == 0)
		{
			Logger.LogWarning("No code processors executed during conversion");
			return Result<ControllerExecutionResult>.Failure("CVT0005");
		}
		if (executionResult.Files == 0)
		{
			Logger.LogWarning("No files were processed during conversion");
			return Result<ControllerExecutionResult>.Failure("CVT0012");
		}
		return Result<ControllerExecutionResult>.Success(executionResult);
	}

	protected override int HandleJobResult(JobResult<ControllerExecutionResult> result)
	{
		if (result.Ok && result.Data != null)
		{
			ControllerExecutionResult data = result.Data;
			Logger.LogInformation("Code conversion job completed. Result: {@Result}", data);
			Result<ControllerExecutionResult> result2 = ValidateExecutionResult(data);
			if (!result2.Ok)
			{
				DisplayAndLogError(result2.Error);
				return 1;
			}
			Writer.WriteResults(data);
			if (!string.IsNullOrEmpty(currentEtlSourcePath) && base.ProjectRoot != null)
			{
				Result result3 = SaveEtlSourcePathToProject(currentEtlSourcePath);
				if (!result3.Ok)
				{
					Logger.LogWarning("Failed to save ETL source path to project metadata: {Error}", result3.Error?.Message);
				}
			}
			return 0;
		}
		return base.HandleJobResult(result);
	}

	private Result SaveEtlSourcePathToProject(string etlSourcePath)
	{
		try
		{
			ProjectMetadata projectMetadata = base.ProjectMetadata;
			projectMetadata.EtlSourcePath = Path.GetFullPath(etlSourcePath);
			string fileFullPath = Path.Combine(base.ProjectRoot, ProjectPaths.ProjectYaml);
			new YamlWriterService(Logger).Write(projectMetadata, fileFullPath);
			Logger.LogInformation("Saved ETL source path to project metadata: {Path}", etlSourcePath);
			return Result.Success();
		}
		catch (Exception ex)
		{
			Logger.LogError(ex, "Failed to save ETL source path to project metadata");
			return Result.Failure(Result.CreateError("ETL_PATH_SAVE_FAILED", ex.Message));
		}
	}
}
