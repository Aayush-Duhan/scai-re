using Mobilize.Common.Contracts.AssessmentModel.Enums;

namespace Mobilize.Common.Contracts.AssessmentModel.Models;

public class ElementEntry
{
	public EntityKind Kind { get; set; }

	public string ElementId { get; set; }

	public string FileId { get; set; }

	public string ProjectId { get; set; }

	public ElementEntry(string elementId, EntityKind kind, string fileId, string projectId)
	{
		Kind = kind;
		ElementId = elementId;
		FileId = fileId;
		ProjectId = projectId;
	}
}
