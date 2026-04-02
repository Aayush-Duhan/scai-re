namespace Mobilize.Common.Contracts.AssessmentModel.Models;

public class FileInProjectEntry
{
	public string FileId { get; }

	public string ProjectId { get; }

	public FileInProjectEntry(string fileId, string projectId)
	{
		FileId = fileId;
		ProjectId = projectId;
	}
}
