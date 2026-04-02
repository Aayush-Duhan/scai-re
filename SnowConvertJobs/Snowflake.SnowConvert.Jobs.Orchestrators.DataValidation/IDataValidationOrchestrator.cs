using Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;
using Snowflake.SnowConvert.Jobs.Orchestrators.DataValidation.Models;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.DataValidation;

public interface IDataValidationOrchestrator : IJobOrchestrator<DataValidationOptions, DataValidationResult, DataValidationStateData>
{
}
