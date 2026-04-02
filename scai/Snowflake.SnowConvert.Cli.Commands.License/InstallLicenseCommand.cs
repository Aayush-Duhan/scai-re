using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Mobilize.Common.Contracts.Licensing;
using Snowflake.SnowConvert.Cli.Console.Formatting;
using Snowflake.SnowConvert.Jobs.Services.FileManagement;
using Snowflake.SnowConvert.Jobs.Services.Licensing;
using Snowflake.SnowConvert.Results;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.License;

public class InstallLicenseCommand : SimpleCommandBase<InstallLicenseSettings>
{
	private readonly ILicensingService licensingService;

	private readonly IFileSystemService fileSystemService;

	private const string LicenseFileExtension = ".lic";

	protected override bool RequiresSnowflakeAuthentication => false;

	protected override string CommandName => "install";

	public InstallLicenseCommand(CommandDependencies dependencies, ILicensingService licensingService, IFileSystemService fileSystemService)
		: base(dependencies)
	{
		this.licensingService = licensingService;
		this.fileSystemService = fileSystemService;
	}

	protected override Task<Result> ExecuteCommandAsync(CommandContext context, InstallLicenseSettings settings, CancellationToken cancellationToken)
	{
		if (string.IsNullOrWhiteSpace(settings.LicensePath))
		{
			return Task.FromResult(Result.Failure("LGN0005"));
		}
		if (!fileSystemService.FileExists(settings.LicensePath))
		{
			return Task.FromResult(Result.Failure("LGN0003", ("LicensePath", settings.LicensePath)));
		}
		string extension = Path.GetExtension(settings.LicensePath);
		if (extension != ".lic")
		{
			return Task.FromResult(Result.Failure("LGN0004", ("Extension", extension)));
		}
		Result<ILicenseModel> result = licensingService.ActivateOfflineLicense(settings.LicensePath);
		if (!result.Ok)
		{
			return Task.FromResult(Result.Failure(result.Error));
		}
		ILicenseModel data = result.Data;
		Console.Success("License installed successfully " + data.GUID);
		Console.Spacing();
		Console.DisplayLicenseInformation(data);
		return Task.FromResult(Result.Success());
	}
}
