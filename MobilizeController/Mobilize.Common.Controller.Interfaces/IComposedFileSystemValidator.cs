using Mobilize.Common.Contracts.Controller;

namespace Mobilize.Common.Controller.Interfaces;

public interface IComposedFileSystemValidator
{
	bool ValidatePaths(string input, string output, out IError error);
}
