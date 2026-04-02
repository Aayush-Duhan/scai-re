using Mobilize.Common.Contracts.AssessmentModel.Enums;

namespace Mobilize.Common.Contracts.AssessmentModel.Models;

public class RelationshipEntry
{
	public int RelationshipId { get; set; }

	public string ElementId1 { get; set; }

	public string ElementId2 { get; set; }

	public RelationshipKind RelationshipKind { get; set; }

	public RelationshipEntry(int relationshipId, string elementId1, string elementId2, RelationshipKind kind)
	{
		RelationshipId = relationshipId;
		ElementId1 = elementId1;
		ElementId2 = elementId2;
		RelationshipKind = kind;
	}
}
