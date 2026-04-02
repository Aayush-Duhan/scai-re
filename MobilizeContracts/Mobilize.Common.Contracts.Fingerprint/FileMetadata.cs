namespace Mobilize.Common.Contracts.Fingerprint;

public class FileMetadata
{
	public string Filename { get; set; }

	public string RelativePath { get; set; }

	public int ELOC { get; set; }

	public int Size { get; set; }
}
