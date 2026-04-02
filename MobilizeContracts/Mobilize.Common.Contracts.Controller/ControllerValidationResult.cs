using Mobilize.Common.Contracts.CodeProcessor;

namespace Mobilize.Common.Contracts.Controller;

public struct ControllerValidationResult
{
	public CodeDescriptor codeDescriptor;

	public Status status;
}
