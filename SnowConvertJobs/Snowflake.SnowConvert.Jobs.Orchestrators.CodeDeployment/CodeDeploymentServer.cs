using System.Diagnostics.CodeAnalysis;
using Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common;
using Snowflake.SnowConvert.Jobs.Orchestrators.CodeDeployment.Models;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.CodeDeployment;

[ExcludeFromCodeCoverage]
public class CodeDeploymentServer : JobServerBase<CodeDeploymentOptions, CodeDeploymentResult, CodeDeploymentStateData>
{
	public override string Prefix => "codeDeployment";

	public CodeDeploymentServer(ICodeDeploymentOrchestrator codeDeploymentOrchestrator)
		: base((IJobOrchestrator<CodeDeploymentOptions, CodeDeploymentResult, CodeDeploymentStateData>)codeDeploymentOrchestrator)
	{
	}
}
