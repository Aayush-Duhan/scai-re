using Mobilize.Common.Contracts.AssessmentModel.Enums;

namespace Mobilize.Common.Contracts.AssessmentModel.Models;

public class FileInfoEntry
{
	public string Path { get; }

	public string Technology { get; }

	public FileKind FileKind { get; }

	public FileBinaryKind BinaryKind { get; }

	public int Bytes { get; }

	public SupportedStatus SupportedStatus { get; }

	public ProcessedStatus Processed { get; }

	public FileInfoEntry(string path, string technology, FileKind fileKind, FileBinaryKind binaryKind, int bytes, SupportedStatus supportedStatus, ProcessedStatus processed)
	{
		Path = path;
		Technology = technology;
		FileKind = fileKind;
		BinaryKind = binaryKind;
		Bytes = bytes;
		SupportedStatus = supportedStatus;
		Processed = processed;
	}
}
