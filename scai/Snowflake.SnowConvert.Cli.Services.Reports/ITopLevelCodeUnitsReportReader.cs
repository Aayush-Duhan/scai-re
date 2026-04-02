using System.Collections.Generic;
using Snowflake.SnowConvert.Jobs.Orchestrators.CodeDeployment.Models;
using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Cli.Services.Reports;

public interface ITopLevelCodeUnitsReportReader
{
	Result<IReadOnlyList<CodeDeploymentOptions.CodeDeploymentObject>> GetDeployableObjects(string projectRoot);

	Result<TopLevelCodeUnitsReport> ReadReport(string projectRoot);
}
