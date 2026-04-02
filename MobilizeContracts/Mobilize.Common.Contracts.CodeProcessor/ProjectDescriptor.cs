using System;
using System.Collections.Generic;
using System.Linq;

namespace Mobilize.Common.Contracts.CodeProcessor;

[Serializable]
public class ProjectDescriptor
{
	public string Name { get; }

	public string Path { get; }

	public long Units => FileDescriptors.Sum((FileDescriptor x) => x.Units);

	public long Bytes => FileDescriptors.Sum((FileDescriptor x) => x.Bytes);

	public IEnumerable<FileDescriptor> FileDescriptors { get; }

	public ProjectDescriptor(string name, string path, IEnumerable<FileDescriptor> fileDescriptors = null)
	{
		Name = name;
		Path = path;
		FileDescriptors = fileDescriptors ?? new List<FileDescriptor>();
	}
}
