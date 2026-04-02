using Mobilize.Common.ElectronCGIAdapter;
using Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;
using Snowflake.SnowConvert.Jobs.Orchestrators.SmaConversion.Models;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.SmaConversion;

public interface ISmaConversionOrchestrator : IJobOrchestrator<SmaConversionOptions, SmaConversionResult, SmaConversionStateData>
{
	StatusDto ValidateAndGetCodeDescriptor(SmaConversionOptions options);
}
