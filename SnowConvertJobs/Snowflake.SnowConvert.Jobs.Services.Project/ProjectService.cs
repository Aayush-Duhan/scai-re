using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Jobs.Controller.Configuration;
using Snowflake.SnowConvert.Jobs.Services.FileManagement;
using Snowflake.SnowConvert.Jobs.Services.Project.Models;
using Snowflake.SnowConvert.Jobs.Services.Writers;
using Snowflake.SnowConvert.Jobs.Services.YamlReader;
using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Jobs.Services.Project;

public class ProjectService : IProjectService
{
	private readonly ILogger<ProjectService> _logger;

	private readonly YamlWriterService _writerService;

	private readonly YamlReaderService _readerService;

	private readonly StartupOptions _options;

	private readonly IFileSystemService _fileSystemService;

	private readonly Dictionary<string, string> _projectRoots = new Dictionary<string, string>();

	private static readonly HashSet<string> IgnoredNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "snow-convert-ai-jobs.log", ".DS_Store", "Thumbs.db", "desktop.ini" };

	public ProjectService(ILogger<ProjectService> logger, YamlWriterService writerService, YamlReaderService readerService, StartupOptions options, IFileSystemService fileSystemService)
	{
		_logger = logger;
		_options = options;
		_writerService = writerService;
		_readerService = readerService;
		_fileSystemService = fileSystemService;
	}

	public string? FindProjectRoot(string? startDirectory = null)
	{
		string text = startDirectory ?? Directory.GetCurrentDirectory();
		if (_projectRoots.TryGetValue(text, out string value))
		{
			return value;
		}
		string text2 = text;
		while (!string.IsNullOrEmpty(text2))
		{
			try
			{
				if (File.Exists(Path.Combine(text2, ProjectPaths.ProjectYaml)))
				{
					_projectRoots[text] = text2;
					return text2;
				}
			}
			catch (Exception exception)
			{
				_logger.LogDebug(exception, "Error checking directory {Directory}", text2);
			}
			string text3 = Directory.GetParent(text2)?.FullName;
			if (text3 == text2)
			{
				break;
			}
			text2 = text3;
		}
		return null;
	}

	public Result<string> ToRelativePosixPath(string projectRoot, string absolutePath)
	{
		return ProjectPathUtils.ToRelativePosixPath(projectRoot, absolutePath);
	}

	public Result ProjectExists(string projectDirectory)
	{
		if (string.IsNullOrEmpty(FindProjectRoot(projectDirectory)))
		{
			return Result.Failure("PRJ0013");
		}
		return Result.Success();
	}

	public bool IsNewFormatProject(string? pathHint)
	{
		return FindProjectRoot(pathHint) != null;
	}

	public bool IsStateManagementEnabled(string? pathHint)
	{
		string text = FindProjectRoot(pathHint);
		if (text == null)
		{
			return false;
		}
		Result<ProjectMetadata> result = LoadProjectMetadata(text);
		if (result.Ok)
		{
			return result.Data.StateManagement;
		}
		return false;
	}

	public Result CreateProject(string projectDirectory, ProjectMetadata metadata)
	{
		try
		{
			_logger.LogInformation("Creating project {Name} at {Dir}", metadata.Name, projectDirectory);
			if (!Directory.Exists(projectDirectory))
			{
				return Result.Failure("PRJ0010");
			}
			if (Directory.GetFileSystemEntries(projectDirectory).Any((string entryName) => !IgnoredNames.Contains(Path.GetFileName(entryName))))
			{
				return Result.Failure("PRJ0001", ("Path", projectDirectory));
			}
			CreateDirectories(projectDirectory);
			CreateConfigFiles(projectDirectory, metadata);
			_logger.LogInformation("Project created successfully");
			return Result.Success();
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Failed to create project");
			return Result.Failure("PRJ0002", ("Path", projectDirectory), ("Exception", ex.Message));
		}
	}

	public Result<ProjectMetadata> LoadProjectMetadata(string projectDirectory)
	{
		string fullPath = Path.GetFullPath(ProjectPaths.ProjectYaml, projectDirectory);
		Result<ProjectMetadata> result = _readerService.Read<ProjectMetadata>(fullPath);
		_logger.LogInformation("ProjectMetadata load result.Data.SourceDialect: {Result}", result.Data?.SourceDialect);
		if (result.Ok)
		{
			ProjectMetadata? data = result.Data;
			if (data != null && data.SourceDialect == SourceDialect.Unknown)
			{
				_logger.LogError("Project metadata is missing source_language field");
				return Result<ProjectMetadata>.Failure("PRJ0008", ("Path", fullPath));
			}
		}
		return result;
	}

	public Result UpdateProjectMetadata(string projectDirectory, ProjectMetadata metadata)
	{
		try
		{
			string fullPath = Path.GetFullPath(ProjectPaths.ProjectYaml, projectDirectory);
			if (!File.Exists(fullPath))
			{
				return Result.Failure("PRJ0003");
			}
			Result result = _writerService.Write(metadata, fullPath);
			if (result.Ok)
			{
				_logger.LogInformation("Updated project metadata at {Path}", fullPath);
			}
			else
			{
				_logger.LogError("Failed to update project metadata at {Path}: {Error}", fullPath, result.Error.Message);
			}
			return result;
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Failed to update project metadata");
			return Result.Failure("PRJ0012", ("Path", projectDirectory), ("Exception", ex.Message));
		}
	}

	public void CleanOldLogs(DateTime? cutoffDate = null)
	{
		string text = ProjectPathUtils.ResolveLogFilePath(_options);
		string directoryName = _fileSystemService.GetDirectoryName(text);
		if (directoryName == null)
		{
			_logger.LogError("Failed to get log directory from log file path: {Path}", text);
			return;
		}
		string[] files = _fileSystemService.GetFiles(directoryName, "scai_run_*.log");
		if (!cutoffDate.HasValue)
		{
			cutoffDate = DateTime.UtcNow.AddDays(-30.0);
		}
		string[] array = files;
		foreach (string text2 in array)
		{
			DateTime creationTimeUtc = _fileSystemService.GetCreationTimeUtc(text2);
			DateTime? dateTime = cutoffDate;
			if (creationTimeUtc < dateTime)
			{
				_logger.LogInformation("Deleting log file older than 30 days: {Path}", text2);
				_fileSystemService.DeleteFile(text2);
			}
		}
	}

	private void CreateDirectories(string projectDir)
	{
		string[] initialDirectories = ProjectPaths.InitialDirectories;
		foreach (string path in initialDirectories)
		{
			Directory.CreateDirectory(Path.Combine(projectDir, path));
		}
	}

	private void CreateConfigFiles(string projectDir, ProjectMetadata metadata)
	{
		File.WriteAllText(Path.Combine(projectDir, ".gitignore"), ProjectTemplates.GitIgnore);
		string fileFullPath = Path.Combine(projectDir, ProjectPaths.ProjectYaml);
		Result result = _writerService.Write(metadata, fileFullPath);
		if (!result.Ok)
		{
			throw new Exception(result.Error.Message);
		}
		File.WriteAllText(Path.Combine(projectDir, ProjectPaths.ExtractionSettings), ProjectTemplates.ExtractionSettings);
		File.WriteAllText(Path.Combine(projectDir, ProjectPaths.DeploymentSettings), ProjectTemplates.DeploymentSettings);
		File.WriteAllText(Path.Combine(projectDir, ProjectPaths.AiVerificationSettings), ProjectTemplates.AiVerificationSettings);
	}

	public void ImportFiles(string sourcePath, string projectDirectory)
	{
		throw new NotImplementedException("Coming in future release");
	}

	public void ScanProject(string projectDirectory)
	{
		throw new NotImplementedException("Coming in future release");
	}

	public void AddEnvironment(string projectDirectory, string environmentName, bool isLocal)
	{
		throw new NotImplementedException("Coming in future release");
	}
}
