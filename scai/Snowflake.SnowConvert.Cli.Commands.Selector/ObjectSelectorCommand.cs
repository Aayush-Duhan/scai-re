using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Cli.Console.Formatting;
using Snowflake.SnowConvert.Cli.Services.Reports;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Jobs.Services.Credentials;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;
using Snowflake.SnowConvert.Jobs.Services.Project;
using Snowflake.SnowConvert.Jobs.Services.Selectors.Models;
using Snowflake.SnowConvert.Jobs.Services.Writers;
using Snowflake.SnowConvert.Results;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.Selector;

public class ObjectSelectorCommand : SimpleCommandBase<ObjectSelectorSettings>
{
	private readonly ITopLevelCodeUnitsReportReader _reportReader;

	private readonly YamlWriterService _yamlWriter;

	private readonly ITomlCredentialsManager _credentialsManager;

	private string? _sourceConnectionDatabase;

	protected override string CommandName => "ObjectSelector";

	protected override bool RequiresSnowflakeAuthentication => false;

	public ObjectSelectorCommand(CommandDependencies dependencies, ITopLevelCodeUnitsReportReader reportReader, YamlWriterService yamlWriter, ITomlCredentialsManager credentialsManager)
		: base(dependencies)
	{
		_reportReader = reportReader;
		_yamlWriter = yamlWriter;
		_credentialsManager = credentialsManager;
	}

	protected override async Task<Result> ExecuteCommandAsync(CommandContext context, ObjectSelectorSettings settings, CancellationToken cancellationToken)
	{
		Result<TopLevelCodeUnitsReport> result = _reportReader.ReadReport(base.ProjectRoot);
		if (!result.Ok)
		{
			return result;
		}
		TopLevelCodeUnitsReport report = result.Data;
		Logger.LogInformation("Reading code units from report");
		await TryResolveSourceConnectionDatabaseAsync();
		HashSet<string> typeFilter = ParseTypeFilter(settings.Type);
		List<TopLevelCodeUnitRow> source = report.CodeUnits.Where((TopLevelCodeUnitRow row) => MatchesFilters(row, settings.Database, settings.Schema, typeFilter)).ToList();
		Logger.LogInformation("Filtering code units");
		List<SelectorObject> list = source.Select(ConvertToSelectorObject).ToList();
		if (list.Count == 0)
		{
			return Result.Failure("OBJ0001");
		}
		ObjectSelectorFile model = new ObjectSelectorFile
		{
			SchemaVersion = 1,
			GeneratedAtUtc = DateTime.UtcNow,
			SourceReport = report.ReportFileName,
			Objects = list
		};
		string selectorFilePath = GetSelectorFilePath(settings.Name);
		Directory.CreateDirectory(Path.Combine(base.ProjectRoot, ProjectPaths.Selectors));
		Result result2 = _yamlWriter.Write(model, selectorFilePath);
		if (!result2.Ok)
		{
			return result2;
		}
		Console.Spacing();
		Console.Success("Object selector created: " + Path.GetFileName(selectorFilePath));
		Console.Spacing();
		Console.InfoLine("Selector path", selectorFilePath);
		return Result.Success();
	}

	private SelectorObject ConvertToSelectorObject(TopLevelCodeUnitRow row)
	{
		string effectiveDatabase = GetEffectiveDatabase(row.SourceDatabase);
		string effectiveDatabase2 = GetEffectiveDatabase(row.SnowflakeDatabase);
		return new SelectorObject
		{
			CodeUnitId = row.CodeUnitId,
			Type = (row.Category?.ToUpperInvariant() ?? string.Empty),
			Source = new ObjectLocation
			{
				Database = effectiveDatabase,
				Schema = row.SourceSchema,
				Name = row.CodeUnitName
			},
			Target = new ObjectLocation
			{
				Database = effectiveDatabase2,
				Schema = row.SnowflakeSchema,
				Name = row.SnowflakeName
			}
		};
	}

	private string GetEffectiveDatabase(string? database)
	{
		if (string.IsNullOrWhiteSpace(database) || string.Equals(database, "N/A", StringComparison.OrdinalIgnoreCase))
		{
			return _sourceConnectionDatabase ?? database ?? string.Empty;
		}
		return database;
	}

	private async Task TryResolveSourceConnectionDatabaseAsync()
	{
		try
		{
			SourceDialect? sourceDialect = base.ProjectMetadata?.SourceDialect;
			DbType? sourceDbType = sourceDialect?.ToDbType();
			if (!sourceDbType.HasValue || !DatabaseCapabilities.IsSourceDatabase(sourceDbType.Value))
			{
				Logger.LogDebug("Source dialect {SourceDialect} does not support source connections, skipping database resolution", sourceDialect?.ToString() ?? "Unknown");
				return;
			}
			DbCredentials dbCredentials = await _credentialsManager.GetDefaultCredentials(sourceDbType.Value);
			if (dbCredentials == null)
			{
				Logger.LogDebug("No default source connection found for {DbType}", sourceDbType.Value);
				return;
			}
			_sourceConnectionDatabase = GetDatabaseFromCredentials(dbCredentials);
			if (!string.IsNullOrEmpty(_sourceConnectionDatabase))
			{
				Logger.LogInformation("Using database '{Database}' from source connection as fallback for N/A values", _sourceConnectionDatabase);
			}
		}
		catch (Exception exception)
		{
			Logger.LogWarning(exception, "Failed to resolve source connection database for fallback");
		}
	}

	private static string? GetDatabaseFromCredentials(DbCredentials credentials)
	{
		if (!(credentials is BaseRedshiftCredentials credentials2))
		{
			if (credentials is BaseSqlServerCredentials baseSqlServerCredentials)
			{
				return baseSqlServerCredentials.Database;
			}
			return null;
		}
		return GetRedshiftDatabase(credentials2);
	}

	private static string? GetRedshiftDatabase(BaseRedshiftCredentials credentials)
	{
		if (!(credentials is RedshiftStandardCredentials redshiftStandardCredentials))
		{
			if (!(credentials is RedshiftIamProvisionedClusterCredentials redshiftIamProvisionedClusterCredentials))
			{
				if (credentials is RedshiftIamServerlessCredentials redshiftIamServerlessCredentials)
				{
					return redshiftIamServerlessCredentials.Database;
				}
				return null;
			}
			return redshiftIamProvisionedClusterCredentials.Database;
		}
		return redshiftStandardCredentials.Database;
	}

	private HashSet<string>? ParseTypeFilter(string? typeFilter)
	{
		if (string.IsNullOrWhiteSpace(typeFilter))
		{
			return null;
		}
		return (from t in typeFilter.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
			select t.ToUpperInvariant()).ToHashSet();
	}

	private bool MatchesFilters(TopLevelCodeUnitRow row, string? databaseFilter, string? schemaFilter, HashSet<string>? typeFilter)
	{
		if (!string.IsNullOrWhiteSpace(databaseFilter) && !string.Equals(row.SourceDatabase, databaseFilter, StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (!string.IsNullOrWhiteSpace(schemaFilter) && !string.Equals(row.SourceSchema, schemaFilter, StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (typeFilter != null && typeFilter.Count > 0)
		{
			string item = row.Category?.ToUpperInvariant() ?? string.Empty;
			if (!typeFilter.Contains(item))
			{
				return false;
			}
		}
		return true;
	}

	private string GetSelectorFilePath(string? name)
	{
		string text = DateTime.UtcNow.ToString("yyyy-MM-dd.HHmmss", CultureInfo.InvariantCulture);
		string path = (string.IsNullOrWhiteSpace(name) ? ("object-selector." + text + ".yml") : (name + "." + text + ".yml"));
		return Path.Combine(base.ProjectRoot, ProjectPaths.Selectors, path);
	}
}
