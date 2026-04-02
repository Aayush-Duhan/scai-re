using System.Linq;

namespace Mobilize.Common.Contracts.AssessmentModel.Models;

public class InventoryEntry
{
	private string[] attributes;

	public string Element { get; }

	public string ProjectId { get; }

	public string FileId { get; }

	public int Count { get; }

	public string[] Attributes
	{
		get
		{
			return attributes;
		}
		private set
		{
			attributes = value.Select((string x) => (!string.IsNullOrEmpty(x)) ? x : string.Empty).ToArray();
		}
	}

	public InventoryEntry(InventoryKey key, int count)
	{
		Element = key.Element;
		ProjectId = key.ProjectId;
		FileId = key.FileId;
		Count = count;
		Attributes = key.Attributes;
	}
}
