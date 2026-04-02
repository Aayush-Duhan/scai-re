using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Cli.Console.Formatting;
using Snowflake.SnowConvert.Cli.Console.Writers;
using Snowflake.SnowConvert.Cli.Services.Connection;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Databases.Abstractions.Models;
using Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.CodeExtraction;
using Snowflake.SnowConvert.Jobs.Orchestrators.CodeExtraction.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.MetadataExtraction;
using Snowflake.SnowConvert.Jobs.Services.Git.Models;
using Snowflake.SnowConvert.Results;
using Spectre.Console;

namespace Snowflake.SnowConvert.Cli.Commands.Code;

public class CodeExtractionCommand : JobCommandBase<CodeExtractionOptions, CodeExtractionStateData, CodeExtractionResult, CodeExtractionSettings>
{
	private readonly IConnectionResolver connectionResolver;

	private readonly IMetadataExtractionOrchestrator metadataOrchestrator;

	private string? sourceCredentialsId;

	protected override GitStrategy GitStrategy => Snowflake.SnowConvert.Jobs.Services.Git.Models.GitStrategy.VendorBranch("Code Extraction");

	protected override SnowflakeConnectionRequirements SnowflakeRequirements => SnowflakeConnectionRequirements.None;

	public CodeExtractionCommand(CommandDependencies dependencies, ICodeExtractionOrchestrator orchestrator, IMetadataExtractionOrchestrator metadataOrchestrator, IResultWriter<CodeExtractionOptions, CodeExtractionResult> writer, IConnectionResolver connectionResolver)
		: base((IJobOrchestrator<CodeExtractionOptions, CodeExtractionResult, CodeExtractionStateData>)orchestrator, writer, dependencies)
	{
		this.metadataOrchestrator = metadataOrchestrator;
		this.connectionResolver = connectionResolver;
	}

	protected override async Task<Result> PrepareExecutionAsync(CodeExtractionSettings settings)
	{
		SourceDialect? sourceDialect = base.ProjectMetadata?.SourceDialect;
		DbType? dbType = sourceDialect?.ToDbType();
		if (!dbType.HasValue || !DatabaseCapabilities.IsSourceDatabase(dbType.Value))
		{
			return Result.Failure("EXT0003", ("Source Language", sourceDialect?.ToString() ?? "Unknown"), ("Supported Languages", DatabaseCapabilities.SourceDatabaseTypesDisplayString));
		}
		Result<string> result = await connectionResolver.ResolveAndTestConnectionAsync(settings.SourceConnection, dbType.Value);
		if (!result.Ok)
		{
			return Result.Failure(result.Error);
		}
		sourceCredentialsId = result.Data;
		return Result.Success();
	}

	protected override Result<CodeExtractionOptions> BuildOptions(CodeExtractionSettings settings)
	{
		DbType? dbType = base.ProjectMetadata?.SourceDialect.ToDbType();
		if (string.IsNullOrEmpty(sourceCredentialsId))
		{
			return Result<CodeExtractionOptions>.Failure("CNX0008");
		}
		CodeExtractionOptions codeExtractionOptions = new CodeExtractionOptions
		{
			DatabaseType = dbType.Value,
			CredentialsId = sourceCredentialsId,
			OutputPath = Path.Combine(base.ProjectRoot, "source"),
			SourceId = settings.SourceId
		};
		if (!string.IsNullOrEmpty(settings.Schema))
		{
			int num = 1;
			List<string> list = new List<string>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<string> span = CollectionsMarshal.AsSpan(list);
			int index = 0;
			span[index] = settings.Schema;
			codeExtractionOptions.SchemaFilters = list;
		}
		if (!string.IsNullOrEmpty(settings.ObjectType))
		{
			if (!TopLevelObjectTypeExtensions.TryParseObjectTypes(settings.ObjectType, out TopLevelObjectType[] parsedTypes, out string[] invalidTypes))
			{
				return Result<CodeExtractionOptions>.Failure("EXT0002", ("ObjectType", string.Join(", ", invalidTypes)));
			}
			if (parsedTypes.Length != 0)
			{
				IReadOnlySet<TopLevelObjectType> supportedTypes = DatabaseCapabilities.GetSupportedObjectTypes(dbType.Value);
				TopLevelObjectType[] array = parsedTypes.Where((TopLevelObjectType t) => !supportedTypes.Contains(t)).ToArray();
				if (array.Length != 0)
				{
					return Result<CodeExtractionOptions>.Failure("EXT0004", ("ObjectType", string.Join(", ", array)), ("Platform", dbType.Value.ToString()));
				}
				codeExtractionOptions.ObjectTypes = parsedTypes;
			}
		}
		return Result<CodeExtractionOptions>.Success(codeExtractionOptions);
	}

	protected override async Task<JobResult<CodeExtractionResult>> ExecuteWithProgressAsync(CodeExtractionOptions jobOptions)
	{
		string projectId = base.ProjectMetadata.ProjectId;
		ObjectSelector[] selectors;
		JobResult<CodeExtractionResult> jobResult = HandleMetadataResult(await RunMetadataExtractionAsync(projectId, jobOptions), out selectors);
		if (jobResult != null)
		{
			return jobResult;
		}
		Console.Success($"Catalog fetched: {selectors.Length} objects found");
		if (selectors.Length == 0)
		{
			Console.Warning("No objects found matching the specified filters. Nothing to extract.");
			return JobResult<CodeExtractionResult>.Success(CodeExtractionResult.Empty());
		}
		Console.Spacing();
		Console.Separator();
		jobOptions.ObjectDefinitionSelectors = selectors;
		return await RunCodeExtractionAsync(projectId, jobOptions, selectors.Length);
	}

	private async Task<JobResult<MetadataExtractionResult>> RunMetadataExtractionAsync(string projectId, CodeExtractionOptions jobOptions)
	{
		JobResult<MetadataExtractionResult> result = null;
		await Console.Progress().Columns(JobCommandBase<CodeExtractionOptions, CodeExtractionStateData, CodeExtractionResult, CodeExtractionSettings>.InfiniteProgressColumns).StartAsync(async delegate(ProgressContext ctx)
		{
			ProgressTask progressTask = ctx.AddTask("Fetching catalog...");
			progressTask.IsIndeterminate = true;
			result = await RunOrchestratorAsync(metadataOrchestrator, projectId, MetadataExtractionOptions.FromCodeExtraction(jobOptions), progressTask);
		});
		return result;
	}

	private async Task<JobResult<CodeExtractionResult>> RunCodeExtractionAsync(string projectId, CodeExtractionOptions jobOptions, int totalObjects)
	{
		JobResult<CodeExtractionResult> result = null;
		await Console.Progress().Columns(JobCommandBase<CodeExtractionOptions, CodeExtractionStateData, CodeExtractionResult, CodeExtractionSettings>.IncrementalProgressColumns).StartAsync(async delegate(ProgressContext ctx)
		{
			ProgressTask = ctx.AddTask($"Extracting code (0/{totalObjects})...");
			result = await RunJobAsync(projectId, jobOptions);
		});
		return result;
	}

	private JobResult<CodeExtractionResult>? HandleMetadataResult(JobResult<MetadataExtractionResult> metadataResult, out ObjectSelector[] selectors)
	{
		selectors = Array.Empty<ObjectSelector>();
		if (metadataResult == null || !metadataResult.Ok || metadataResult.Data == null)
		{
			string message = metadataResult?.Error?.Message ?? "Unknown error during catalog extraction";
			return JobResult<CodeExtractionResult>.Failure(metadataResult?.Error?.Kind ?? JobErrorKind.Unexpected, message);
		}
		JobResult<CodeExtractionResult> jobResult = DisplayMetadataExtractionErrors(metadataResult.Data);
		if (jobResult != null)
		{
			return jobResult;
		}
		selectors = metadataResult.Data.Results.Select(ObjectSelector.FromMetadata).ToArray();
		return null;
	}

	protected override void ProcessStateChanged(JobState<CodeExtractionStateData> state)
	{
		int num = state.Data.ExtractedElements + state.Data.FailedElements;
		int totalElements = state.Data.TotalElements;
		double percentage = ((totalElements > 0) ? ((double)num / (double)totalElements) : 0.0);
		UpdateProgress(percentage, $"Extracting code ({num}/{totalElements})...");
	}

	protected override int HandleJobResult(JobResult<CodeExtractionResult> result)
	{
		if (result.Ok && result.Data != null)
		{
			CodeExtractionResult data = result.Data;
			int num = data.ExtractedObjectFiles.Count((ObjectFileResult r) => r.Success);
			int num2 = data.ExtractedObjectFiles.Count - num;
			Logger.LogInformation("Code extraction completed. Extracted: {Extracted}, Failed: {Failed}", num, num2);
			Writer.WriteResults(data);
			return (num2 > 0) ? 1 : 0;
		}
		return base.HandleJobResult(result);
	}

	private JobResult<CodeExtractionResult>? DisplayMetadataExtractionErrors(MetadataExtractionResult metadataResult)
	{
		List<ObjectTypeExtractionResult> list = metadataResult.ObjectTypeExtractionResults.Where((ObjectTypeExtractionResult r) => !r.Extracted && !string.IsNullOrEmpty(r.ErrorMessage)).ToList();
		if (list.Count == 0)
		{
			return null;
		}
		Table table = ConsoleFormatters.CreateTable().AddColumn(AlignableExtensions.Centered(new TableColumn("Object Type"))).AddColumn(new TableColumn("Error").LeftAligned());
		foreach (ObjectTypeExtractionResult item in list)
		{
			table.AddRow(ConsoleFormatters.WarningColor(item.ObjectType.ToString()), ConsoleFormatters.ErrorColor(item.ErrorMessage));
			Logger.LogWarning("Failed to extract metadata for {ObjectType}: {Error}", item.ObjectType, item.ErrorMessage);
		}
		Console.Warning("Catalog extraction completed with errors:");
		Console.Write(table);
		Console.Spacing();
		if (metadataResult.Results.Count == 0)
		{
			string errorMessage = list.First().ErrorMessage;
			return JobResult<CodeExtractionResult>.Failure(JobErrorKind.Connection, "Catalog extraction failed: " + errorMessage);
		}
		return null;
	}
}
