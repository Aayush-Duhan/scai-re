using System;

namespace Mobilize.Common.Contracts.CodeProcessor;

[Serializable]
public class FileDescriptor
{
	public string Name { get; }

	public string Path { get; }

	public long Units { get; }

	public long Bytes { get; }

	public FileDescriptor(string name, string path, long units, long bytes)
	{
		Name = name;
		Path = path;
		Units = units;
		Bytes = bytes;
	}
}
