using System;

namespace Mobilize.Common.Contracts.CodeProcessor;

[Serializable]
public class ExtensionCategory
{
	public string Extension { get; }

	public string Category { get; }

	public ExtensionCategory(string extension, string category)
	{
		Extension = extension;
		Category = category;
	}
}
