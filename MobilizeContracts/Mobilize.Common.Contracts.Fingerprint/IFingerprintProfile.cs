namespace Mobilize.Common.Contracts.Fingerprint;

public interface IFingerprintProfile
{
	string Name { get; }

	long FileCount { get; }

	double GetTotalSize();
}
