using Mobilize.Common.Contracts.CodeProcessor;
using Mobilize.Common.Contracts.Controller;
using Mobilize.Common.ElectronCGIAdapter;
using Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;
using Snowflake.SnowConvert.Jobs.Orchestrators.CodeConversion.Models;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.CodeConversion;

public interface ICodeConversionOrchestrator : IJobOrchestrator<CodeConversionOptions, ControllerExecutionResult, CodeConversionStateData>
{
	StatusDto ValidateAndGetCodeDescriptor(ProductExecutionParameters executionParameters);
}
