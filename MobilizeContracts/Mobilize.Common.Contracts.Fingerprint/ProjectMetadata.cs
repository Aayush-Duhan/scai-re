using System.Collections.Generic;

namespace Mobilize.Common.Contracts.Fingerprint;

public class ProjectMetadata
{
	public string Name { get; }

	public string RelativePath { get; }

	public IEnumerable<FileMetadata> ProjectFilesMetadata { get; }

	public ProjectMetadata(string name, string relativePath, IEnumerable<FileMetadata> projectFilesMetadata = null)
	{
		Name = name;
		RelativePath = relativePath;
		ProjectFilesMetadata = projectFilesMetadata ?? new List<FileMetadata>();
	}
}
