using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Snowflake.SnowConvert.Cli.Console.Formatting;
using Snowflake.SnowConvert.Jobs.Infrastructure;
using Snowflake.SnowConvert.Jobs.Services.FileManagement;
using Snowflake.SnowConvert.Jobs.Services.FileManagement.Models;
using Snowflake.SnowConvert.Jobs.Services.Git.Models;
using Snowflake.SnowConvert.Results;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.Code;

public class AddCommand : SimpleCommandBase<AddSettings>
{
	private readonly IFileSystemService _fileSystemService;

	private readonly IGitService _gitService;

	protected override string CommandName => "Add";

	protected override bool SupportsOfflineMode => true;

	private static GitStrategy GitStrategy => Snowflake.SnowConvert.Jobs.Services.Git.Models.GitStrategy.VendorBranch("Add source code");

	protected override object GetTelemetryPayloadForStartedEvent(AddSettings settings)
	{
		return new
		{
			IsDirectory = (!string.IsNullOrWhiteSpace(settings.InputPath) && Directory.Exists(Path.GetFullPath(settings.InputPath)))
		};
	}

	public AddCommand(CommandDependencies dependencies, IFileSystemService fileSystemService)
		: base(dependencies)
	{
		_fileSystemService = fileSystemService;
		_gitService = dependencies.GitService;
	}

	protected override async Task<Result> ExecuteCommandAsync(CommandContext context, AddSettings settings, CancellationToken cancellationToken)
	{
		if (string.IsNullOrWhiteSpace(settings.InputPath))
		{
			return Result.Failure("ADD0001");
		}
		Result result = ValidateInputPath(settings.InputPath);
		if (!result.Ok)
		{
			return result;
		}
		string sourcePath = Path.Combine(base.ProjectRoot, "source");
		string absoluteInputPath = Path.GetFullPath(settings.InputPath);
		Result<IGitScope> result2 = await _gitService.BeginScopeAsync(GitStrategy);
		if (!result2.Ok)
		{
			return result2;
		}
		IGitScope scope = result2.Data;
		Result result3;
		try
		{
			Console.Status("Adding files from: " + absoluteInputPath);
			Console.Status("Destination: " + sourcePath);
			Result<int> copyResult = await CopyToSourceFolderAsync(absoluteInputPath, sourcePath);
			if (!copyResult.Ok)
			{
				result3 = copyResult;
			}
			else
			{
				await scope.CompleteAsync(GitStrategy.CommitMessage);
				int data = copyResult.Data;
				string value = ((data == 1) ? "file" : "files");
				Console.Success($"Code added successfully ({data} {value} copied)");
				Console.NextSteps("Run 'scai code convert' to convert your code to Snowflake.");
				result3 = Result.Success();
			}
		}
		finally
		{
			await scope.DisposeAsync();
			Console.DisplayGitScopeStatus(scope, GitStrategy);
		}
		return result3;
	}

	private Result ValidateInputPath(string inputPath)
	{
		string fullPath = Path.GetFullPath(inputPath);
		if (!Directory.Exists(fullPath) && !File.Exists(fullPath))
		{
			return Result.Failure("ADD0002", ("InputPath", fullPath));
		}
		return Result.Success();
	}

	private async Task<Result<int>> CopyToSourceFolderAsync(string inputPath, string sourcePath)
	{
		CopyOperationParams copyOperationParams = new CopyOperationParams
		{
			Source = inputPath,
			Destination = sourcePath
		};
		return await _fileSystemService.CopyDirectoryAsync(copyOperationParams);
	}
}
