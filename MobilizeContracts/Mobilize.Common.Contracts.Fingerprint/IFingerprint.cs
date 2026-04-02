using System.Collections.Generic;

namespace Mobilize.Common.Contracts.Fingerprint;

public interface IFingerprint
{
	IEnumerable<IFingerprintProfile> Profiles { get; }

	long TotalSize { get; }

	int NProfiles { get; }

	void SerializeToFile(string filename);

	byte[] SerializeToBytes();
}
