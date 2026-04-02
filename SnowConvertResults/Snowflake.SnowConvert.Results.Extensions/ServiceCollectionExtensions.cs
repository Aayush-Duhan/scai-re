using Microsoft.Extensions.DependencyInjection;

namespace Snowflake.SnowConvert.Results.Extensions;

public static class ServiceCollectionExtensions
{
	public static IServiceCollection AddErrorsLocalization(this IServiceCollection services, string localizationPath = "Resources/Localization/Errors")
	{
		ErrorsLocalization.Configure(localizationPath);
		return services;
	}
}
