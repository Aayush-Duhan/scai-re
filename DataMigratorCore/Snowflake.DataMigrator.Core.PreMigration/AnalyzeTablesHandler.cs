using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.DataMigrator.Core.Analyzers;
using Snowflake.DataMigrator.Core.Infrastructure;

namespace Snowflake.DataMigrator.Core.PreMigration;

public class AnalyzeTablesHandler : PreMigrationHandler
{
	private readonly ITableAnalyzer _tableAnalyzer;

	private readonly ILogger<AnalyzeTablesHandler> _logger;

	private readonly MigrationSettings _migrationSettings;

	public AnalyzeTablesHandler(MigrationSettings settings, ITableAnalyzer tableAnalyzer, ILogger<AnalyzeTablesHandler> logger)
		: base("Tables Analyzer")
	{
		_migrationSettings = settings;
		_tableAnalyzer = tableAnalyzer;
		_logger = logger;
	}

	public override async Task RunAsync()
	{
		try
		{
			await _tableAnalyzer.AnalyzeTablesAsync(_migrationSettings.Tables);
			UpdateStatus(PreMigrationHandlerStatus.Successful);
		}
		catch (Exception exception)
		{
			string text = "An error happened while analyzing tables";
			_logger.LogError(exception, text);
			UpdateStatus(PreMigrationHandlerStatus.Failed, text + ". Check the logs for more details.");
		}
	}
}
