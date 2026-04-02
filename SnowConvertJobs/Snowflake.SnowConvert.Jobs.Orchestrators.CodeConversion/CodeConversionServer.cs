using System.Diagnostics.CodeAnalysis;
using Mobilize.Common.Contracts.CodeProcessor;
using Mobilize.Common.Contracts.Controller;
using Mobilize.Common.ElectronCGIAdapter;
using Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common;
using Snowflake.SnowConvert.Jobs.Orchestrators.CodeConversion.Models;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.CodeConversion;

[ExcludeFromCodeCoverage]
public class CodeConversionServer(ICodeConversionOrchestrator orchestrator) : JobServerBase<CodeConversionOptions, ControllerExecutionResult, CodeConversionStateData>((IJobOrchestrator<CodeConversionOptions, ControllerExecutionResult, CodeConversionStateData>)_003Corchestrator_003EP)
{
	private static class Messages
	{
		public const string ValidateAndGetCodeDescriptor = "validateAndGetCodeDescriptor";
	}

	public override string Prefix => "codeConversion";

	public override void SubscribeConnection(IExecutionConnection connection)
	{
		base.SubscribeConnection(connection);
		SubscribeValidateAndGetCodeDescriptor(connection);
	}

	private void SubscribeValidateAndGetCodeDescriptor(IExecutionConnection connection)
	{
		connection.On<ProductExecutionParameters, StatusDto>("validateAndGetCodeDescriptor", orchestrator.ValidateAndGetCodeDescriptor);
	}
}
