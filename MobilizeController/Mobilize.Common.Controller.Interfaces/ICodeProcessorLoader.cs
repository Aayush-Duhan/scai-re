using Mobilize.Common.Contracts.CodeProcessor;

namespace Mobilize.Common.Controller.Interfaces;

public interface ICodeProcessorLoader
{
	ICodeProcessor LoadCodeProcessor();
}
