using System.Diagnostics.CodeAnalysis;
using Mobilize.Common.ElectronCGIAdapter;

namespace Snowflake.SnowConvert.Jobs.Services.ConversionSettings;

[ExcludeFromCodeCoverage]
public class ConversionSettingsServer(ConversionSettingsService conversionSettingsService) : ICgiServer
{
	private static class Messages
	{
		public const string GetSettingsSchema = "getSettingsSchema";
	}

	public string Prefix => "conversionSettings";

	public void SubscribeConnection(IExecutionConnection connection)
	{
		SubscribeGetSettingsSchema(connection);
	}

	private void SubscribeGetSettingsSchema(IExecutionConnection connection)
	{
		connection.On("getSettingsSchema", (string sourceDialect) => conversionSettingsService.GetSettingsSchema(sourceDialect));
	}
}
