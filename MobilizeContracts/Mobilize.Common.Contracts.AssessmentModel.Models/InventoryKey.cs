using System.Linq;

namespace Mobilize.Common.Contracts.AssessmentModel.Models;

public class InventoryKey
{
	private string[] attributes;

	public string Element { get; }

	public string ProjectId { get; }

	public string FileId { get; }

	public string[] Attributes
	{
		get
		{
			return attributes;
		}
		private set
		{
			if (value != null)
			{
				attributes = value;
			}
			else
			{
				attributes = new string[1];
			}
		}
	}

	public InventoryKey(string element, string projectId, string fileId, params string[] attributes)
	{
		Element = element;
		ProjectId = projectId;
		FileId = fileId;
		Attributes = attributes;
	}

	public override bool Equals(object obj)
	{
		InventoryKey inventoryKey = obj as InventoryKey;
		if (obj == this)
		{
			return true;
		}
		if (inventoryKey.Element.Equals(Element) && inventoryKey.ProjectId.Equals(ProjectId) && inventoryKey.FileId.Equals(FileId) && inventoryKey.Attributes.Count() == Attributes.Count())
		{
			foreach (var item in inventoryKey.Attributes.Zip(Attributes, (string p, string q) => new
			{
				FirstAtt = p,
				SecondAtt = q
			}))
			{
				if (!item.FirstAtt.Equals(item.SecondAtt))
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	public override int GetHashCode()
	{
		int num = 13;
		num = num * 7 + Element.GetHashCode();
		num = num * 7 + ProjectId.GetHashCode();
		num = num * 7 + FileId.GetHashCode();
		num = num * 17 + Attributes.Length;
		string[] array = Attributes;
		foreach (string text in array)
		{
			if (text != null)
			{
				num = num * 7 + text.GetHashCode();
			}
		}
		return num;
	}
}
