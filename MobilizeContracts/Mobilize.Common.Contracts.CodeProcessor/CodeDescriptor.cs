using System;
using System.Collections.Generic;
using System.Linq;

namespace Mobilize.Common.Contracts.CodeProcessor;

[Serializable]
public class CodeDescriptor
{
	public long Units => ProjectDescriptors.Sum((ProjectDescriptor x) => x.Units);

	public string UnitsType { get; }

	public long AllFileBytes => ProjectDescriptors.Sum((ProjectDescriptor x) => x.Bytes);

	public bool HasSomethingToProcess { get; }

	public ISet<string> FoundExtensions { get; }

	public IEnumerable<ProjectDescriptor> ProjectDescriptors { get; }

	public CodeDescriptor(string unitsType, bool hasSomethingToProcess, ISet<string> foundExtensions, IEnumerable<ProjectDescriptor> projectDescriptors = null)
	{
		UnitsType = unitsType;
		HasSomethingToProcess = hasSomethingToProcess;
		FoundExtensions = foundExtensions;
		ProjectDescriptors = projectDescriptors ?? new List<ProjectDescriptor>();
	}
}
