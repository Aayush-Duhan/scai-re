using System;
using Snowflake.SnowConvert.Jobs.Services.Project.Models;
using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Jobs.Services.Project;

public interface IProjectService
{
	string? FindProjectRoot(string? startDirectory = null);

	bool IsNewFormatProject(string? pathHint);

	bool IsStateManagementEnabled(string? pathHint);

	Result<string> ToRelativePosixPath(string projectRoot, string absolutePath);

	Result ProjectExists(string projectDirectory);

	Result CreateProject(string projectDirectory, ProjectMetadata metadata);

	Result<ProjectMetadata> LoadProjectMetadata(string projectDirectory);

	Result UpdateProjectMetadata(string projectDirectory, ProjectMetadata metadata);

	void ImportFiles(string sourcePath, string projectDirectory);

	void ScanProject(string projectDirectory);

	void AddEnvironment(string projectDirectory, string environmentName, bool isLocal);

	void CleanOldLogs(DateTime? cutoffDate = null);
}
