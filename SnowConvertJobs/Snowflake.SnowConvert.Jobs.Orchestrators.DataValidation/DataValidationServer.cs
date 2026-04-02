using System.Diagnostics.CodeAnalysis;
using Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common;
using Snowflake.SnowConvert.Jobs.Orchestrators.DataValidation.Models;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.DataValidation;

[ExcludeFromCodeCoverage]
public class DataValidationServer : JobServerBase<DataValidationOptions, DataValidationResult, DataValidationStateData>
{
	public override string Prefix => "dataValidation";

	public DataValidationServer(IDataValidationOrchestrator orchestrator)
		: base((IJobOrchestrator<DataValidationOptions, DataValidationResult, DataValidationStateData>)orchestrator)
	{
	}
}
