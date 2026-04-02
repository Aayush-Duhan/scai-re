using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Cli.Console.Formatting;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure;
using Snowflake.SnowConvert.Jobs.Services.FileManagement;
using Snowflake.SnowConvert.Jobs.Services.FileManagement.Models;
using Snowflake.SnowConvert.Jobs.Services.Project;
using Snowflake.SnowConvert.Jobs.Services.Project.Models;
using Snowflake.SnowConvert.Results;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.Project;

public class ProjectInitCommand : SimpleCommandBase<ProjectInitSettings>
{
	private readonly IFileSystemService _fileSystemService;

	private readonly IGitService _gitService;

	protected override string CommandName => "ProjectInit";

	protected override bool SupportsOfflineMode => true;

	protected override bool RequiresProject => false;

	protected override object GetTelemetryPayloadForStartedEvent(ProjectInitSettings settings)
	{
		return new
		{
			SourceDialect = settings.SourceLanguage,
			StateManagement = settings.StateManagement,
			EnableGitFlow = settings.EnableGitFlow,
			HasInputCode = !string.IsNullOrWhiteSpace(settings.InputCodePath)
		};
	}

	protected override object GetTelemetryPayloadForCompletedEvent(ProjectInitSettings settings, Result result)
	{
		return new
		{
			SourceDialect = settings.SourceLanguage,
			StateManagement = settings.StateManagement,
			EnableGitFlow = settings.EnableGitFlow
		};
	}

	public ProjectInitCommand(CommandDependencies dependencies, IFileSystemService fileSystemService)
		: base(dependencies)
	{
		_fileSystemService = fileSystemService;
		_gitService = dependencies.GitService;
	}

	private bool TryParseSourceLanguage(string name, out SourceDialect sourceDialect)
	{
		return Enum.TryParse<SourceDialect>(name, ignoreCase: true, out sourceDialect);
	}

	private Result IsValidProjectName(string? name)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			return Result.Failure("PRJ0006");
		}
		return Result.Success();
	}

	private Result IsValidSourceLanguage(string name)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			return Result.Failure("PRJ0008");
		}
		if (!TryParseSourceLanguage(name, out var _))
		{
			return Result.Failure("PRJ0009");
		}
		return Result.Success();
	}

	private Result IsValidInputCodePath(string? inputCodePath)
	{
		if (string.IsNullOrWhiteSpace(inputCodePath))
		{
			return Result.Success();
		}
		string fullPath = Path.GetFullPath(inputCodePath);
		if (!Directory.Exists(fullPath) && !File.Exists(fullPath))
		{
			return Result.Failure("ADD0002", ("InputPath", fullPath));
		}
		return Result.Success();
	}

	private Result ValidateSettings(ProjectInitSettings settings)
	{
		Result<string> result = ProjectPathUtils.ResolveTargetDirectory(settings.Path);
		if (!result.Ok || string.IsNullOrWhiteSpace(result.Data))
		{
			return result;
		}
		settings.Path = result.Data;
		if (File.Exists(settings.Path))
		{
			return Result.Failure("PRJ0015", ("Path", settings.Path));
		}
		if (string.IsNullOrWhiteSpace(settings.Name))
		{
			settings.Name = ProjectPathUtils.TryInferProjectNameFromDirectory(settings.Path);
		}
		Result result2 = IsValidProjectName(settings.Name);
		if (!result2.Ok)
		{
			return result2;
		}
		Result result3 = IsValidSourceLanguage(settings.SourceLanguage);
		if (!result3.Ok)
		{
			return result3;
		}
		Result result4 = IsValidInputCodePath(settings.InputCodePath);
		if (!result4.Ok)
		{
			return result4;
		}
		if (!settings.EnableGitFlow && settings.BaselineBranch != "baseline")
		{
			return Result.Failure("GIT0011");
		}
		return Result.Success();
	}

	public ProjectMetadata BuildProjectMetadata(ProjectInitSettings settings)
	{
		string text = Guid.NewGuid().ToString();
		TryParseSourceLanguage(settings.SourceLanguage, out var sourceDialect);
		return new ProjectMetadata
		{
			Name = settings.Name,
			SourceDialect = sourceDialect,
			ProjectId = text,
			CreatedBy = Environment.UserName,
			CloudProjectId = text,
			CreatedAt = DateTime.UtcNow,
			StateManagement = settings.StateManagement,
			SnowflakeConnection = settings.Connection
		};
	}

	protected override async Task<Result> ExecuteCommandAsync(CommandContext context, ProjectInitSettings settings, CancellationToken cancellationToken)
	{
		Result result = ValidateSettings(settings);
		if (!result.Ok)
		{
			return result;
		}
		string projectDirectory = settings.Path;
		Directory.CreateDirectory(projectDirectory);
		ProjectMetadata projectMetadata = BuildProjectMetadata(settings);
		Result result2 = ProjectService.CreateProject(projectDirectory, projectMetadata);
		if (!result2.Ok)
		{
			return result2;
		}
		Console.Success("Project created successfully");
		Console.InfoLine("Project directory", projectDirectory);
		if (!string.IsNullOrEmpty(settings.Connection))
		{
			Console.InfoLine("Snowflake connection", "'" + settings.Connection + "' - This will be used as the default Snowflake connection, but can be overridden with -c/--connection.");
			Logger.LogInformation("Project Snowflake connection set to '{Connection}'", settings.Connection);
		}
		bool gitFlowFailed = false;
		if (settings.EnableGitFlow)
		{
			Result result3 = await _gitService.EnableGitFlowAsync(settings.BaselineBranch, projectDirectory);
			if (!result3.Ok)
			{
				TelemetryService.TrackException(new Exception(result3.Error.Message), result3.Error.Code);
				Logger.LogWarning("Git workflow enablement failed: {Error}", result3.Error.Message);
				Console.WarningPanel("Git workflow could not be enabled: " + result3.Error.Message, "Run 'scai git enable' to enable git workflow later.");
				gitFlowFailed = true;
			}
			else
			{
				Console.Success("Git repository initialized on branch '" + settings.BaselineBranch + "'");
			}
		}
		bool hasSourceCode = !string.IsNullOrWhiteSpace(settings.InputCodePath);
		if (hasSourceCode)
		{
			string sourcePath = Path.Combine(projectDirectory, "source");
			string fullPath = Path.GetFullPath(settings.InputCodePath);
			Console.Status("Adding source code from: " + fullPath);
			Result<int> result4 = await CopyCodeToSourceFolderAsync(fullPath, sourcePath);
			if (!result4.Ok)
			{
				return result4;
			}
			int data = result4.Data;
			string value = ((data == 1) ? "file" : "files");
			Console.Success($"Source code added successfully ({data} {value} copied)");
		}
		List<string> list = new List<string>();
		if (!string.Equals(Directory.GetCurrentDirectory(), projectDirectory, StringComparison.OrdinalIgnoreCase))
		{
			list.Add("cd \"" + projectDirectory + "\"");
		}
		if (gitFlowFailed)
		{
			list.Add("Run 'scai git enable' to enable git workflow.");
		}
		if (!hasSourceCode)
		{
			list.Add("Connect to a source database to extract code via `scai code extract`, or add the code if you already have it via `scai code add`.");
		}
		list.Add("Run 'scai code convert' to convert your code to Snowflake.");
		list.Add("Run 'scai ai-convert start' to improve the converted code with AI.");
		list.Add("Run 'scai code deploy' to deploy to your Snowflake environment.");
		Console.NextSteps(list.ToArray());
		TelemetryService.TrackEvent("Cli project {name} created successfully", projectMetadata.ProjectId);
		return Result.Success();
	}

	private async Task<Result<int>> CopyCodeToSourceFolderAsync(string inputPath, string sourcePath)
	{
		CopyOperationParams copyOperationParams = new CopyOperationParams
		{
			Source = inputPath,
			Destination = sourcePath
		};
		return await _fileSystemService.CopyDirectoryAsync(copyOperationParams);
	}
}
