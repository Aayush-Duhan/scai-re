using System.Diagnostics.CodeAnalysis;
using Mobilize.Common.ElectronCGIAdapter;
using Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common;
using Snowflake.SnowConvert.Jobs.Orchestrators.SmaConversion.Models;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.SmaConversion;

[ExcludeFromCodeCoverage]
public class SmaConversionServer(ISmaConversionOrchestrator orchestrator) : JobServerBase<SmaConversionOptions, SmaConversionResult, SmaConversionStateData>((IJobOrchestrator<SmaConversionOptions, SmaConversionResult, SmaConversionStateData>)_003Corchestrator_003EP)
{
	private static class Messages
	{
		public const string ValidateAndGetCodeDescriptor = "validateAndGetCodeDescriptor";
	}

	public override string Prefix => "smaConversion";

	public override void SubscribeConnection(IExecutionConnection connection)
	{
		base.SubscribeConnection(connection);
		SubscribeValidateAndGetCodeDescriptor(connection);
	}

	private void SubscribeValidateAndGetCodeDescriptor(IExecutionConnection connection)
	{
		connection.On<SmaConversionOptions, StatusDto>("validateAndGetCodeDescriptor", orchestrator.ValidateAndGetCodeDescriptor);
	}
}
