namespace Mobilize.Common.Contracts.AssessmentModel.Models;

public class CustomProperty
{
	public string Name { get; set; }

	public string Value { get; set; }

	public CustomProperty(string name, string value)
	{
		Name = name;
		Value = value;
	}
}
