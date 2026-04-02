using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Cli.Console.Formatting;
using Snowflake.SnowConvert.Cli.Services.Connection;
using Snowflake.SnowConvert.Results;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.Project;

public class ProjectSetDefaultConnectionCommand : SimpleCommandBase<ProjectSetDefaultConnectionSettings>
{
	protected override string CommandName => "set-default-connection";

	protected override bool RequiresProject => true;

	protected override bool RequiresSnowflakeAuthentication => false;

	public ProjectSetDefaultConnectionCommand(CommandDependencies dependencies)
		: base(dependencies)
	{
	}

	protected override object GetTelemetryPayloadForStartedEvent(ProjectSetDefaultConnectionSettings settings)
	{
		return new { settings.Connection };
	}

	protected override object GetTelemetryPayloadForCompletedEvent(ProjectSetDefaultConnectionSettings settings, Result result)
	{
		return new { settings.Connection };
	}

	protected override async Task<Result> ExecuteCommandAsync(CommandContext context, ProjectSetDefaultConnectionSettings settings, CancellationToken cancellationToken)
	{
		if (string.IsNullOrEmpty(settings.Connection))
		{
			return Result.Failure("CNX0001");
		}
		Result<SnowflakeConnectionInfo> result = await ConnectionResolver.ResolveAndTestSnowflakeConnectionAsync(settings.Connection);
		if (!result.Ok)
		{
			return result;
		}
		SetSnowflakeAccountTelemetry(result.Data.AccountId, result.Data.Username);
		base.ProjectMetadata.SnowflakeConnection = settings.Connection;
		Result result2 = ProjectService.UpdateProjectMetadata(base.ProjectRoot, base.ProjectMetadata);
		if (!result2.Ok)
		{
			return result2;
		}
		Console.Success("Project Snowflake connection set to '" + settings.Connection + "'");
		Console.InfoLine("Connection precedence", "-c option > project connection > default TOML connection");
		Logger.LogInformation("Project Snowflake connection set to '{Connection}'", settings.Connection);
		return Result.Success();
	}
}
