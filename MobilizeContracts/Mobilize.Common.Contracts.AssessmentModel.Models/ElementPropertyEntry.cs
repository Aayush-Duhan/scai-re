namespace Mobilize.Common.Contracts.AssessmentModel.Models;

public class ElementPropertyEntry
{
	public string ElementId { get; set; }

	public string Name { get; set; }

	public string Value { get; set; }

	public ElementPropertyEntry(string elementId, string name, string value)
	{
		ElementId = elementId;
		Name = name;
		Value = value;
	}
}
