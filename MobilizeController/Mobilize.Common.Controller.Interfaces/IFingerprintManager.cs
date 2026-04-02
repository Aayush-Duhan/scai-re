using Mobilize.Common.Contracts.CodeProcessor;
using Mobilize.Fingerprint;

namespace Mobilize.Common.Controller.Interfaces;

public interface IFingerprintManager
{
	Mobilize.Fingerprint.Fingerprint CreateFingerprintFromCodeDescriptor(string inputPath, CodeDescriptor codeDescriptor);
}
