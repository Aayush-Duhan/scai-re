using System.IO.Abstractions;
using Mobilize.Common.Controller.Interfaces;
using Mobilize.Common.Controller.Utilities;

namespace Mobilize.Common.Controller.Services;

public class FilePathProvider : IFilePathProvider
{
	private readonly IFileSystem fileSystem;

	public FilePathProvider(IFileSystem fileSystem)
	{
		this.fileSystem = fileSystem;
	}

	public string GetApplicationDataFolder()
	{
		return OperativeSystemPlatformUtil.GetApplicationDataFolder();
	}

	public string CombinePath(params string[] paths)
	{
		return fileSystem.Path.Combine(paths);
	}

	public void CreateDirectory(string path)
	{
		fileSystem.Directory.CreateDirectory(path);
	}
}
