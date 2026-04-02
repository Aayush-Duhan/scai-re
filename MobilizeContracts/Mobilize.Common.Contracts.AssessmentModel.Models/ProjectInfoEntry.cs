using Mobilize.Common.Contracts.AssessmentModel.Enums;

namespace Mobilize.Common.Contracts.AssessmentModel.Models;

public class ProjectInfoEntry
{
	public string Path { get; }

	public string Name { get; }

	public ProjectKind ProjectKind { get; }

	public SupportedStatus Supported { get; }

	public ProcessedStatus Processed { get; }

	public ProjectInfoEntry(string path, string name, ProjectKind projectKind, SupportedStatus supported, ProcessedStatus processed)
	{
		Path = path;
		Name = name;
		ProjectKind = projectKind;
		Supported = supported;
		Processed = processed;
	}
}
