using Mobilize.Common.Contracts.AssessmentModel.Enums;

namespace Mobilize.Common.Contracts.AssessmentModel.Models;

public class ExternalLibraryEntry
{
	public string LibraryId { get; }

	public string Version { get; }

	public string FriendlyName { get; }

	public string BinaryName { get; }

	public LibraryKind Kind { get; }

	public ExternalLibraryEntry(string libraryId, string version, string friendlyName, string binaryName, LibraryKind kind)
	{
		LibraryId = libraryId;
		Version = version;
		FriendlyName = friendlyName;
		BinaryName = binaryName;
		Kind = kind;
	}
}
