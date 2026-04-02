using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.DataValidation.Models;

public class DataValidationResult : JobExecutionResultBase
{
	public required string OutputPath { get; set; }

	public string? UserFriendlyError { get; set; }
}
