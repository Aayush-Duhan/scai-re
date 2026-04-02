using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.DataMigrator.Core.Infrastructure.Dtos;
using Snowflake.DataMigrator.Core.Infrastructure.Progress;
using Snowflake.DataMigrator.Core.Infrastructure.Telemetry;

namespace Snowflake.DataMigrator.Core.PreMigration;

public class PreMigrationService : IPreMigrationService
{
	private readonly IEnumerable<IPreMigrationHandler> _handlers;

	private readonly ILogger<PreMigrationService> _logger;

	private readonly IProgressReporter<PreMigrationTaskProgressDto> _preMigrationProgressReporter;

	private readonly IDataMigrationTelemetryService _telemetryService;

	public PreMigrationService(IEnumerable<IPreMigrationHandler> handlers, ILogger<PreMigrationService> logger, IProgressReporter<PreMigrationTaskProgressDto> preMigrationProgressReporter, IDataMigrationTelemetryService telemetryService)
	{
		_handlers = handlers;
		_logger = logger;
		_preMigrationProgressReporter = preMigrationProgressReporter;
		_telemetryService = telemetryService;
	}

	public async Task<bool> RunHandlersAsync()
	{
		foreach (IPreMigrationHandler handler in _handlers)
		{
			_logger.LogInformation("Running pre-migration handler: " + handler.Name);
			await handler.RunAsync();
			if (handler.Status == PreMigrationHandlerStatus.Failed)
			{
				_logger.LogError("Handler " + handler.Name + " failed with error: " + handler.Error);
				_telemetryService.TrackPreMigrationValidation(handler.Name, isSuccessful: false, new Dictionary<string, string> { ["Error"] = handler.Error ?? "Unknown error" });
				_preMigrationProgressReporter.ReportProgress(new PreMigrationTaskProgressDto(handler.Name, handler.Status, handler.Error));
				return false;
			}
			_logger.LogInformation($"Handler {handler.Name} completed with status: {handler.Status}");
		}
		return true;
	}
}
