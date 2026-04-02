namespace Mobilize.Common.Contracts.AssessmentModel.Models;

public class InternalProjectReference
{
	public string SourceProjectId { get; }

	public string TargetProjectId { get; }

	public InternalProjectReference(string sourceProjectId, string targetProjectId)
	{
		SourceProjectId = sourceProjectId;
		TargetProjectId = targetProjectId;
	}
}
