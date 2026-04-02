namespace Mobilize.Common.Controller.Interfaces;

public interface IFilePathProvider
{
	string GetApplicationDataFolder();

	string CombinePath(params string[] paths);

	void CreateDirectory(string path);
}
