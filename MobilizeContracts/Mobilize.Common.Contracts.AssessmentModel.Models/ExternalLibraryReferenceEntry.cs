namespace Mobilize.Common.Contracts.AssessmentModel.Models;

public class ExternalLibraryReferenceEntry
{
	public string ProjectId { get; }

	public string ExternalLibraryId { get; }

	public ExternalLibraryReferenceEntry(string projectId, string externalLibraryId)
	{
		ProjectId = projectId;
		ExternalLibraryId = externalLibraryId;
	}
}
