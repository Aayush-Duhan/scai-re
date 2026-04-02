namespace Mobilize.Common.Contracts.AssessmentModel.Models;

public class RelationshipPropertyEntry
{
	public int RelationshipId { get; set; }

	public string Name { get; set; }

	public string Value { get; set; }

	public RelationshipPropertyEntry(int relationshipId, string name, string value)
	{
		RelationshipId = relationshipId;
		Name = name;
		Value = value;
	}
}
