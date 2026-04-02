using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Snowflake.SnowConvert.Cli.Console.Formatting;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Jobs.Services.Project.Models;
using Snowflake.SnowConvert.Results;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.Project;

public class ProjectInfoCommand : SimpleCommandBase<ProjectInfoSettings>
{
	protected override string CommandName => "ProjectInfo";

	protected override bool SupportsOfflineMode => true;

	public ProjectInfoCommand(CommandDependencies dependencies)
		: base(dependencies)
	{
	}

	protected override object GetTelemetryPayloadForCompletedEvent(ProjectInfoSettings settings, Result result)
	{
		return new
		{
			SourceDialect = base.ProjectMetadata?.SourceDialect.ToString(),
			HasStateManagement = (base.ProjectMetadata?.StateManagement ?? false)
		};
	}

	protected override Task<Result> ExecuteCommandAsync(CommandContext context, ProjectInfoSettings settings, CancellationToken cancellationToken)
	{
		ProjectMetadata projectMetadata = base.ProjectMetadata;
		Console.Header("Project " + projectMetadata.Name + " information:");
		Console.InfoLine("Project ID", projectMetadata.ProjectId);
		string value = ((projectMetadata.SourceDialect == SourceDialect.Unknown) ? "Not specified" : projectMetadata.SourceDialect.ToString());
		Console.InfoLine("Source Language", value);
		Console.InfoLine("Created At", projectMetadata.CreatedAt.ToString(CultureInfo.InvariantCulture));
		if (!string.IsNullOrEmpty(projectMetadata.CreatedBy))
		{
			Console.InfoLine("Created By", projectMetadata.CreatedBy);
		}
		if (!string.IsNullOrEmpty(projectMetadata.Description))
		{
			Console.InfoLine("Description", projectMetadata.Description);
		}
		if (!string.IsNullOrEmpty(projectMetadata.CloudProjectId))
		{
			Console.InfoLine("Cloud Project ID", projectMetadata.CloudProjectId);
		}
		return Task.FromResult(Result.Success());
	}
}
