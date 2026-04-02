using System.Collections.Generic;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;
using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Cli.Services.AiVerification;

public interface IAiVerificationSelectorResolver
{
	Result<List<AiVerificationCodeUnitStatus>> GetSuggestedFixes(AiVerificationStateData stateData, string projectRoot, string? selectorPath);
}
