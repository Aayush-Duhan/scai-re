using System;

namespace Mobilize.Common.Contracts.CodeProcessor;

[Serializable]
public struct CodeProcessorDescriptor
{
	public string Name { get; set; }

	public string Version { get; set; }

	public string AssemblyName { get; set; }
}
